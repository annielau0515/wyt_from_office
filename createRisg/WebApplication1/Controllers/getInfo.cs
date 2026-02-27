using System;
using System.Data.Common;
using System.Data.Odbc;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Dynamic;
using AdoNetCore.AseClient;
using createRisg.Data;
using createRisg.Dtos;
using createRisg.Model;
using Microsoft.AspNetCore.Mvc;

namespace createRisg.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class InforController : ControllerBase
    {
        //private readonly AseConnection _connection;

        //public RegionController(AseConnection connection)
        //{
        //    _connection = connection;
        //}
        private static string _connectionString;
        private readonly IMemberRepo _memberRepo;
        public InforController(IConfiguration configuration, IMemberRepo memberRepo)
        {
            _connectionString = configuration.GetConnectionString("Sybase");
            _memberRepo = memberRepo;
        }

        [HttpGet, Route("Location")]
        public async Task<IActionResult> GetLocation()
        {
            try
            {
                //var regions = new List<Model.DBRegion>();
                var data = new List<dynamic>();

                //string query = "SELECT region_id, region, region_level, parent_region_id FROM sys_member_region where region_level = 1 and region_id != 5 and region_id != 6";
                string query = "SELECT region_id, region, region_level, parent_region_id FROM sys_member_region where region_level = 1 ";
                //using (OdbcConnection _connection = new OdbcConnection(Model.Content.connectionString))
                using (OdbcConnection _connection = new OdbcConnection(_connectionString))
                using (OdbcCommand command = new OdbcCommand(query, _connection))
                {
                    await _connection.OpenAsync();
                    using (var reader = await command.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            var row = new ExpandoObject() as IDictionary<string, object>;
                            for (int i = 0; i < reader.FieldCount; i++)
                            {
                                row.Add(reader.GetName(i), reader[i]);
                            }
                            data.Add(row);
                            //regions.Add(new Model.DBRegion
                            //{
                            //    region_id = reader.GetInt32(0),
                            //    region = reader.GetString(1),
                            //    region_level = reader.GetInt32(2),
                            //    parent_region_id = reader.GetInt32(3),
                            //    seq_no = reader.GetInt32(4),

                            //});
                        }
                    }
                    await _connection.CloseAsync();
                }

                return Ok(data);

            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }

        }

        [HttpGet, Route("Site")]
        public async Task<IActionResult> GetSite(int parent_region_id)
        {
            try
            {
                //var regions = new List<Model.DBRegion>();
                var data = new List<dynamic>();

                string query = "SELECT region_id, region, region_level, parent_region_id FROM sys_member_region where parent_region_id = ?";
                //using (OdbcConnection _connection = new OdbcConnection(Model.Content.connectionString))
                using (OdbcConnection _connection = new OdbcConnection(_connectionString))
                using (OdbcCommand command = new OdbcCommand(query, _connection))
                {
                    await _connection.OpenAsync();
                    command.Parameters.AddWithValue("@parent_region_id", parent_region_id);

                    using (var reader = await command.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            var row = new ExpandoObject() as IDictionary<string, object>;
                            for (int i = 0; i < reader.FieldCount; i++)
                            {
                                row.Add(reader.GetName(i), reader[i]);
                            }
                            data.Add(row);
                        }
                    }
                    await _connection.CloseAsync();
                }

                return Ok(data);

            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }

        }

        [HttpGet, Route("Region")]
        public async Task<IActionResult> GetRegion()
        {
            try
            {
                //var regions = new List<Model.DBRegion>();
                var data = new List<dynamic>();

                string query = "SELECT region_id, region, region_level, parent_region_id FROM sys_member_region where region_level = 9";
                //using (OdbcConnection _connection = new OdbcConnection(Model.Content.connectionString))
                using (OdbcConnection _connection = new OdbcConnection(_connectionString))
                using (OdbcCommand command = new OdbcCommand(query, _connection))
                {
                    await _connection.OpenAsync();
                    using (var reader = await command.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            var row = new ExpandoObject() as IDictionary<string, object>;
                            for (int i = 0; i < reader.FieldCount; i++)
                            {
                                row.Add(reader.GetName(i), reader[i]);
                            }
                            data.Add(row);
                        }
                    }
                    await _connection.CloseAsync();
                }

                return Ok(data);

            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }

        }

        [HttpGet, Route("Sex")]
        public async Task<IActionResult> GetSex()
        {
            try
            {
                //var regions = new List<Model.DBRegion>();
                var data = new List<dynamic>();

                string query = "SELECT sex_id, sex FROM sys_member_sex where enabled = 1";
                //using (OdbcConnection _connection = new OdbcConnection(Model.Content.connectionString))
                using (OdbcConnection _connection = new OdbcConnection(_connectionString))
                using (OdbcCommand command = new OdbcCommand(query, _connection))
                {
                    await _connection.OpenAsync();
                    using (var reader = await command.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            var row = new ExpandoObject() as IDictionary<string, object>;
                            for (int i = 0; i < reader.FieldCount; i++)
                            {
                                row.Add(reader.GetName(i), reader[i]);
                            }
                            data.Add(row);
                        }
                    }
                    await _connection.CloseAsync();
                }

                return Ok(data);

            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }

        }

        [HttpGet, Route("Country")]
        public async Task<IActionResult> GetCountry()
        {
            try
            {
                //var regions = new List<Model.DBRegion>();
                var data = new List<dynamic>();

                string query = "SELECT country_cname, country_prefix FROM sys_country_code where order_sequence > 0 and order_sequence < 4";
                //using (OdbcConnection _connection = new OdbcConnection(Model.Content.connectionString))
                using (OdbcConnection _connection = new OdbcConnection(_connectionString))
                using (OdbcCommand command = new OdbcCommand(query, _connection))
                {
                    await _connection.OpenAsync();
                    using (var reader = await command.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            var row = new ExpandoObject() as IDictionary<string, object>;
                            for (int i = 0; i < reader.FieldCount; i++)
                            {
                                row.Add(reader.GetName(i), reader[i]);
                            }
                            data.Add(row);
                        }
                    }
                    await _connection.CloseAsync();
                }

                return Ok(data);

            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }

        }

        [HttpGet, Route("Shop")]
        public async Task<IActionResult> GetShop()
        {
            try
            {
                //var regions = new List<Model.DBRegion>();
                var data = new List<dynamic>();

                string query = "SELECT Shopid, Sname FROM v_shop_alive_shop where Reg_code NOT LIKE '%澳門%' AND Shopid != 'SHOP902' AND Shopid != 'SHOP226' AND Shopid !='SHOP925' ORDER BY Shopid";
                //using (OdbcConnection _connection = new OdbcConnection(Model.Content.connectionString))
                using (OdbcConnection _connection = new OdbcConnection(_connectionString))
                using (OdbcCommand command = new OdbcCommand(query, _connection))
                {
                    await _connection.OpenAsync();
                    using (var reader = await command.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            var row = new ExpandoObject() as IDictionary<string, object>;
                            for (int i = 0; i < reader.FieldCount; i++)
                            {
                                row.Add(reader.GetName(i), reader[i]);
                            }
                            data.Add(row);
                        }
                    }
                    await _connection.CloseAsync();
                }

                return Ok(data);

            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }

        }

        [HttpGet, Route("CountryPrefix")]
        public async Task<IActionResult> GetCountryPrefix(string country_prefix)
        {
            try
            {
                //var regions = new List<Model.DBRegion>();
                var data = new List<dynamic>();

                string query = "SELECT country_cname, country_prefix FROM sys_country_code where country_prefix = ?";
                //using (OdbcConnection _connection = new OdbcConnection(Model.Content.connectionString))
                using (OdbcConnection _connection = new OdbcConnection(_connectionString))
                using (OdbcCommand command = new OdbcCommand(query, _connection))
                {
                    await _connection.OpenAsync();
                    command.Parameters.AddWithValue("@country_prefix", country_prefix);
                    using (var reader = await command.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            var row = new ExpandoObject() as IDictionary<string, object>;
                            for (int i = 0; i < reader.FieldCount; i++)
                            {
                                row.Add(reader.GetName(i), reader[i]);
                            }
                            data.Add(row);
                        }
                    }
                    await _connection.CloseAsync();
                }

                return Ok(data);

            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }

        }

        [HttpGet, Route("AgeRange")]
        public async Task<IActionResult> GetAgeRange()
        {
            try
            {
                //var regions = new List<Model.DBRegion>();
                var data = new List<dynamic>();

                string query = "SELECT age_range_id, age_range FROM sys_age_range where age_range_id != 0";
                //using (OdbcConnection _connection = new OdbcConnection(Model.Content.connectionString))
                using (OdbcConnection _connection = new OdbcConnection(_connectionString))
                using (OdbcCommand command = new OdbcCommand(query, _connection))
                {
                    await _connection.OpenAsync();
                    using (var reader = await command.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            var row = new ExpandoObject() as IDictionary<string, object>;
                            for (int i = 0; i < reader.FieldCount; i++)
                            {
                                row.Add(reader.GetName(i), reader[i]);
                            }
                            data.Add(row);
                        }
                    }
                    await _connection.CloseAsync();
                }

                return Ok(data);

            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }

        }

        [HttpGet, Route("Type")]
        public async Task<IActionResult> GetType()
        {
            try
            {
                //var regions = new List<Model.DBRegion>();
                var data = new List<dynamic>();

                string query = "SELECT mt_id, cname, prefix FROM sys_member_type WHERE prefix = 'V' or prefix = 'T'";
                //using (OdbcConnection _connection = new OdbcConnection(Model.Content.connectionString))
                using (OdbcConnection _connection = new OdbcConnection(_connectionString))
                using (OdbcCommand command = new OdbcCommand(query, _connection))
                {
                    await _connection.OpenAsync();
                    using (var reader = await command.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            var row = new ExpandoObject() as IDictionary<string, object>;
                            for (int i = 0; i < reader.FieldCount; i++)
                            {
                                row.Add(reader.GetName(i), reader[i]);
                            }
                            data.Add(row);
                        }
                    }
                    await _connection.CloseAsync();
                }

                return Ok(data);

            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }

        }

        [HttpGet, Route("TypeById")]
        public async Task<IActionResult> GetTypeById(int mt_id)
        {
            try
            {
                //var regions = new List<Model.DBRegion>();
                var data = new List<dynamic>();

                string query = "SELECT mt_id, cname, prefix FROM sys_member_type where mt_id = ?";
                //using (OdbcConnection _connection = new OdbcConnection(Model.Content.connectionString))
                using (OdbcConnection _connection = new OdbcConnection(_connectionString))
                using (OdbcCommand command = new OdbcCommand(query, _connection))
                {
                    await _connection.OpenAsync();
                    command.Parameters.AddWithValue("@mt_id", mt_id);
                    using (var reader = await command.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            var row = new ExpandoObject() as IDictionary<string, object>;
                            for (int i = 0; i < reader.FieldCount; i++)
                            {
                                row.Add(reader.GetName(i), reader[i]);
                            }
                            data.Add(row);
                        }
                    }
                    await _connection.CloseAsync();
                }

                return Ok(data);

            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }

        }

        [HttpGet, Route("CustInfo")]
        public async Task<IActionResult> GetCustInfor(string tel_mobile)
        {
            try
            {
                //List<mt_member> people = new List<Model.mt_member>();
                var data = new List<dynamic>();

                //using (OdbcConnection connection = new OdbcConnection(Model.Content.connectionString))
                using (OdbcConnection connection = new OdbcConnection(_connectionString))
                {
                    connection.Open();

                    string query = "SELECT TOP 1 * FROM mt_member WHERE tel_mobile = ? order by last_modified desc";
                    OdbcCommand command = new OdbcCommand(query, connection);
                    command.Parameters.AddWithValue("@tel_mobile", tel_mobile);

                    using (OdbcDataReader reader = command.ExecuteReader())
                    {
                        while (await reader.ReadAsync())
                        {
                            var row = new ExpandoObject() as IDictionary<string, object>;
                            for (int i = 0; i < reader.FieldCount; i++)
                            {
                                row.Add(reader.GetName(i), reader[i]);
                            }
                            data.Add(row);
                        }
                    }
                }

                return Ok(data);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }

        }

        [HttpGet, Route("CustInfoID")]
        public async Task<IActionResult> GetCustInforID(string tel_mobile)
        {
            try
            {
                //List<mt_member> people = new List<Model.mt_member>();
                var data = new List<dynamic>();

                //using (OdbcConnection connection = new OdbcConnection(Model.Content.connectionString))
                using (OdbcConnection connection = new OdbcConnection(_connectionString))
                {
                    connection.Open();

                    //string query = "SELECT TOP 1 mem_no from mt_member WHERE tel_mobile = '" + tel_mobile + "' order by last_modified desc";
                    string query = "SELECT TOP 1 mem_no from mt_member WHERE tel_mobile = ? order by last_modified desc";
                    OdbcCommand command = new OdbcCommand(query, connection);
                    command.Parameters.AddWithValue("@tel_mobile", tel_mobile);

                    using (OdbcDataReader reader = command.ExecuteReader())
                    {
                        if (!reader.HasRows)
                        {
                            return Ok();
                        }
                        while (await reader.ReadAsync())
                        {
                            var row = new ExpandoObject() as IDictionary<string, object>;
                            for (int i = 0; i < reader.FieldCount; i++)
                            {
                                row.Add(reader.GetName(i), reader[i]);
                            }
                            data.Add(row);
                        }
                    }
                }
                var memNos = ((dynamic)data[0]).mem_no;

                return Ok("會員卡號碼是 " + memNos + "。");
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }

        }

        [HttpGet, Route("CustInfoByMemNo")]
        public async Task<IActionResult> GetCustInfoByMemNo(string mem_no)
        {
            try
            {
                if (string.IsNullOrEmpty(mem_no))
                {
                    return BadRequest("請提供會員號碼。");
                }

                var list = _memberRepo.GetMemberInfo(mem_no);
                if (list.Count == 0)
                {
                    return NotFound();
                }
                var data = list[0];
                return Ok(data);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }


        public static int GetMemNo(string prefix)
        {
            // Implement the logic to fetch the name from the database
            string mem_no = string.Empty;

            //using (OdbcConnection connection = new OdbcConnection(Model.Content.connectionString))
            using (OdbcConnection connection = new OdbcConnection(_connectionString))
            {
                connection.Open();

                string query = "SELECT mt_cnt " +
                               "FROM sys_member_type " +
                               "WHERE prefix = '" + prefix + "' \n" +
                               "UPDATE sys_member_type " +
                               "SET mt_cnt = mt_cnt + 1 " +
                               "where prefix = '" + prefix + "'";

                using (OdbcCommand command = new OdbcCommand(query, connection))
                {
                    using (OdbcDataReader reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            mem_no = reader.GetString(0);
                        }
                    }
                }
            }
            int length = mem_no.Length;
            string lastSixDigits;
            if (length <= 6)
            {
                lastSixDigits = mem_no;
            }
            else
            {
                lastSixDigits = mem_no.Substring(length - 6);
            }

            if (int.TryParse(lastSixDigits, out int result))
            {
                return result + 1;
            }
            else
            {
                return 0;
            }
        }
        public static void updateCNT(string prefix)
        {
            //using (OdbcConnection connection = new OdbcConnection(Model.Content.connectionString))
            using (OdbcConnection connection = new OdbcConnection(_connectionString))
            {
                connection.Open();

                string query = "UPDATE sys_member_type " +
                               "SET mt_cnt = mt_cnt + 1 " +
                               "where prefix = '" + prefix + "'";

                OdbcCommand command = new OdbcCommand(query, connection);
                command.ExecuteNonQuery();
            }
        }
        [HttpGet, Route("test")]
        public async Task<IActionResult> test(string prefix)
        {
            string memNo = GetMemNo(prefix).ToString("D6");
            //updateCNT(prefix);
            return Ok(memNo);

        }

        [HttpPost, Route("MemberSearch")]
        public ActionResult GetMemberSearch(MemberSearchParamDto memberSearch)
        {
            try
            {
                var res = _memberRepo.GetMemberSearch(memberSearch);
                return Ok(res);
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex.ToString());
                return BadRequest();
            }
        }
        //[HttpPost]
        //public async Task<IActionResult> CreateCustomer(Customer customer)
        //{
        //    using (var connection = new AseConnection("Data Source=YourServerName;User ID=YourUsername;Password=YourPassword;"))
        //    using (var command = new AseCommand("INSERT INTO Customers (Name, Email) VALUES (@Name, @Email)", _connection))
        //    {
        //        command.Parameters.AddWithValue("@Name", customer.Name);
        //        command.Parameters.AddWithValue("@Email", customer.Email);

        //        await _connection.OpenAsync();
        //        int rowsAffected = await command.ExecuteNonQueryAsync();
        //        await _connection.CloseAsync();

        //        if (rowsAffected > 0)
        //        {
        //            return CreatedAtAction(nameof(GetCustomers), new { id = customer.Id }, customer);
        //        }
        //        else
        //        {
        //            return BadRequest("Failed to create customer.");
        //        }
        //    }
        //}
    }

    //public class Customer
    //{
    //    public int Id { get; set; }
    //    public string Name { get; set; }
    //    public string Email { get; set; }
    //}
}