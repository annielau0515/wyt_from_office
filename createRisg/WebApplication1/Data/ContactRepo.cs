using createRisg.Dtos;
using createRisg.Model;
using Microsoft.AspNetCore.Identity;
using MySqlConnector;
using Newtonsoft.Json;
using System.Data.Odbc;
using System.Data;
using System.Reflection.Metadata.Ecma335;
using System.Text;
using System.Text.Json;
using System.Dynamic;
using Microsoft.Data.SqlClient;

namespace createRisg.Data
{
    public class ContactRepo : IContactRepo
    {
        private readonly HttpClient _httpClient;
        private readonly IConfiguration _configuration;
        //private readonly string _mysqlConnectionString;

        public ContactRepo(HttpClient httpClient, IConfiguration configuration/*, string mysqlConnectionString*/)
        {
            _httpClient = httpClient;
            _configuration = configuration;
            //_mysqlConnectionString = mysqlConnectionString;
        }
        private string MySqlConnectionString => _configuration.GetConnectionString("MySQL");
        private string MySqlCrmConnectionString => _configuration.GetConnectionString("MySQLCrm");
        private string SqlServerConnectionString => _configuration.GetConnectionString("SqlServer");
        public async Task<bool> UpsertContactAsync(Contact contact, string token)
        {
            var baseUrl = _configuration["ApiSetting:BaseUrl"];
            var contactsEndpoint = _configuration["ApiSetting:ContactsEndpoint"];
            var apiUrl = $"{baseUrl}{contactsEndpoint}";


            var contactsList = new List<Contact> { contact };
            var jsonContent = System.Text.Json.JsonSerializer.Serialize(contactsList);

            var content = new StringContent(jsonContent, Encoding.UTF8, "application/json");

            _httpClient.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);

            var response = await _httpClient.PatchAsync(apiUrl, content);
            await InsertIntoProperty(contact);

            if (!response.IsSuccessStatusCode)
            {
                var errorContent = await response.Content.ReadAsStringAsync();
                throw new Exception($"Failed to upsert contact. Status: {response.StatusCode}. Error: {errorContent}");
            }

            return response.IsSuccessStatusCode;
        }
        public async Task InsertIntoProperty(Contact contact)
        {
            using (var connection = new MySqlConnection(MySqlCrmConnectionString))
            {
                await connection.OpenAsync();

                const string sql = "Insert into contact_property (phone, lastModified, memberNo, INSERT_SOURCE, INSERT_INV_TYPE, UPDATE_SOURCE, upd_shopid, crt_staffId, upd_staffId) " +
                                   "Values (@phone, @lastModified, @memberNo, @INSERT_SOURCE, @INSERT_INV_TYPE, @UPDATE_SOURCE, @upd_shopid, @crt_staffId, @upd_staffId)";

                var command = new MySqlCommand(sql, connection);
                command.Parameters.AddWithValue("phone", contact.phone);
                command.Parameters.AddWithValue("lastModified", DateTime.Now.Date);
                command.Parameters.AddWithValue("memberNo", contact.memberNo);
                command.Parameters.AddWithValue("INSERT_SOURCE", contact.insertSource);
                command.Parameters.AddWithValue("INSERT_INV_TYPE", contact.insertInvType);
                command.Parameters.AddWithValue("UPDATE_SOURCE", contact.updateSource);
                command.Parameters.AddWithValue("upd_shopid", contact.updShopId);
                command.Parameters.AddWithValue("crt_staffId", contact.crtStaffId);
                command.Parameters.AddWithValue("upd_staffId", contact.updStaffId);

                await command.ExecuteNonQueryAsync();
            }
        }
        public async Task<bool> PhoneExistsAsync(string phone)
        {
            using (var connection = new MySqlConnection(MySqlConnectionString))
            {
                await connection.OpenAsync();

                const string sql = "select count(1) from contact " +
                                   "where phone = @phone " +
                                   "and (memberTypeDesc is not null " +
                                   "and memberTypeDesc != '')";
                using (var command = new MySqlCommand(sql, connection))
                {
                    command.Parameters.AddWithValue("@phone", phone);
                    
                    var result = await command.ExecuteScalarAsync();
                    return Convert.ToInt32(result) > 0;
                }
            }
        }
        public async Task<IEnumerable<dynamic>> GetContactsInfo(string? phone = null, string? memberNo = null, string? chineseName = null)
        {
            using (var connection = new MySqlConnection(MySqlConnectionString))
            {
                await connection.OpenAsync();

                var results = new List<dynamic>();

                // If phone is provided, try the specific phone query first
                if (!string.IsNullOrEmpty(phone))
                {
                    const string phoneSql = @"select * from contact 
                                    where (phone = concat('+852', @phone) 
                                       or phone = concat('+853', @phone) 
                                       or phone = concat('+86', @phone))
                                     and (memberTypeDesc is not null and memberTypeDesc != '')";

                    using (var command = new MySqlCommand(phoneSql, connection))
                    {
                        command.Parameters.AddWithValue("@phone", phone);

                        using (var reader = await command.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                var record = new ExpandoObject() as IDictionary<string, object>;
                                for (int i = 0; i < reader.FieldCount; i++)
                                {
                                    record[reader.GetName(i)] = reader.IsDBNull(i) ? null : reader.GetValue(i);
                                }
                                results.Add(record);
                            }
                        }
                    }

                    // If we found results with the specific phone query, return them
                    if (results.Any())
                    {
                        return results;
                    }
                }

                // If no phone provided, or no results from specific phone query, use the general query
                results.Clear(); // Clear previous results if any

                const string generalSql = @"select ageRangeId, address, chineseName, dateOfBirth, district, email, englishName, gender, memBodDay, memBodMonth, memBodYear, memStatusId,
                                     memberNo, memberTypeDesc, phone, phoneCallFlag, region, Optin, mobileSmsOptIn, memJoinDate, memCreatedShopId, previousPhone, delete_flag,
                                     memberTierExpiryDate
                                     from contact 
                                     where (@phone is null or phone like concat('%', @phone, '%'))
                                     and (@memberNo is null or memberNo = @memberNo)
                                     and (@chineseName is null or chineseName = @chineseName) 
                                     and (memberTypeDesc is not null and memberTypeDesc != '')";

                using (var command = new MySqlCommand(generalSql, connection))
                {
                    command.Parameters.AddWithValue("@phone", phone ?? (object)DBNull.Value);
                    command.Parameters.AddWithValue("@memberNo", memberNo ?? (object)DBNull.Value);
                    command.Parameters.AddWithValue("@chineseName", chineseName ?? (object)DBNull.Value);

                    using (var reader = await command.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            var record = new ExpandoObject() as IDictionary<string, object>;
                            for (int i = 0; i < reader.FieldCount; i++)
                            {
                                record[reader.GetName(i)] = reader.IsDBNull(i) ? null : reader.GetValue(i);
                            }
                            results.Add(record);
                        }
                    }
                }

                return results;
            }
        }


        public async Task<IEnumerable<dynamic>> GetContactsIPOSInfo(string? phone = null, string? memberNo = null, string? chineseName = null, string? englishName = null)
        {
            using (var connection = new MySqlConnection(MySqlConnectionString))
            {
                await connection.OpenAsync();

                var results = new List<dynamic>();

                // If phone is provided, try the specific phone query first
                if (!string.IsNullOrEmpty(phone))
                {
                    const string phoneSql = @"select * from contact 
                                    where (phone = concat('+852', @phone) 
                                       or phone = concat('+853', @phone) 
                                       or phone = concat('+86', @phone))
                                     and (memberTypeDesc is not null and memberTypeDesc != '')";

                    using (var command = new MySqlCommand(phoneSql, connection))
                    {
                        command.Parameters.AddWithValue("@phone", phone);

                        using (var reader = await command.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                var record = new ExpandoObject() as IDictionary<string, object>;
                                for (int i = 0; i < reader.FieldCount; i++)
                                {
                                    record[reader.GetName(i)] = reader.IsDBNull(i) ? null : reader.GetValue(i);
                                }
                                results.Add(record);
                            }
                        }
                    }

                    // If we found results with the specific phone query, return them
                    if (results.Any())
                    {
                        return results;
                    }
                }

                // If no phone provided, or no results from specific phone query, use the general query
                results.Clear(); // Clear previous results if any

                const string generalSql = @"select * from contact 
                                   where (@phone is null or phone like concat('%', @phone, '%'))
                                   and (@memberNo is null or memberNo = @memberNo)
                                   and (@chineseName is null or chineseName = @chineseName) 
                                   and (@englishName is null or englishName = @englishName) 
                                   and (memberTypeDesc is not null and memberTypeDesc != '')";

                using (var command = new MySqlCommand(generalSql, connection))
                {
                    command.Parameters.AddWithValue("@phone", phone ?? (object)DBNull.Value);
                    command.Parameters.AddWithValue("@memberNo", memberNo ?? (object)DBNull.Value);
                    command.Parameters.AddWithValue("@chineseName", chineseName ?? (object)DBNull.Value);
                    command.Parameters.AddWithValue("@englishName", englishName ?? (object)DBNull.Value);

                    using (var reader = await command.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            var record = new ExpandoObject() as IDictionary<string, object>;
                            for (int i = 0; i < reader.FieldCount; i++)
                            {
                                record[reader.GetName(i)] = reader.IsDBNull(i) ? null : reader.GetValue(i);
                            }
                            results.Add(record);
                        }
                    }
                }

                return results;
            }
        }
        public async Task<IEnumerable<dynamic>> GetTcmInfo(string? ContactTel = null, string? CustomerID = null, string? ChineseName = null, string? IDNo = null)
        {
            using (var connection = new SqlConnection(SqlServerConnectionString))
            {
                await connection.OpenAsync();

                const string sql = @"select * from PatientMaster 
                                     where (@ContactTel is null or ContactTel like concat('%', @ContactTel, '%'))
                                     and (@CustomerID is null or CustomerID = @CustomerID)
                                     and (@ChineseName is null or ChineseName = @ChineseName) 
                                     and (@IDNo is null or IDNo like concat('%', @IDNo, '%'))";

                var results = new List<dynamic>();
                using (var command = new SqlCommand(sql, connection))
                {
                    command.Parameters.AddWithValue("@ContactTel", ContactTel ?? (object)DBNull.Value);
                    command.Parameters.AddWithValue("@CustomerID", CustomerID ?? (object)DBNull.Value);
                    command.Parameters.AddWithValue("@ChineseName", ChineseName ?? (object)DBNull.Value);
                    command.Parameters.AddWithValue("@IDNo", IDNo ?? (object)DBNull.Value);

                    using (var reader = await command.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            var record = new ExpandoObject() as IDictionary<string, object>;
                            for (int i = 0; i < reader.FieldCount; i++)
                            {
                                record[reader.GetName(i)] = reader.IsDBNull(i) ? null : reader.GetValue(i);
                            }
                            results.Add(record);
                        }
                    }
                }
                return results;
            }
        }
    }
}
