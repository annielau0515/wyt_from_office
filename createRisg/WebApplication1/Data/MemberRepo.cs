using createRisg.Dtos;
using createRisg.Model;
using Newtonsoft.Json;
using System.Data;
using System.Data.Odbc;
using System.Diagnostics;
using System.Diagnostics.Metrics;

namespace createRisg.Data
{
    public class MemberRepo : IMemberRepo
    {
        private string _connectionString;
        public MemberRepo(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("Sybase");
        }

        public List<MemberSearchResultDto> GetMemberSearch(MemberSearchParamDto memberSearch)
        {
            using (OdbcConnection connection = new OdbcConnection(_connectionString))
            {
                connection.Open();

                string query = @"select m.mem_no, m.crt_shopid, m.cname, m.ename, m.tel_mobile, m.tel_home, m.email, m.join_date, m.point_bal, member_status_desc as 'status'
                                from v_member_info as m
                                where emarsys_uploaded is null 
                                and mem_status_id != '2'";
                OdbcCommand command;

                if (!string.IsNullOrEmpty(memberSearch.Mem_no))
                {
                    query += "AND mem_no = ? ";
                    query += "order by upd_datetime desc";
                    command = new OdbcCommand(query, connection);
                    command.Parameters.AddWithValue("@mem_no", memberSearch.Mem_no);
                }
                else if (!string.IsNullOrEmpty(memberSearch.Cname))
                {
                    query += "AND m.cname = ? ";
                    query += "order by upd_datetime desc";
                    command = new OdbcCommand(query, connection);
                    command.Parameters.AddWithValue("@cname", memberSearch.Cname);
                }
                else if (!string.IsNullOrEmpty(memberSearch.Ename))
                {
                    query += "AND ename = ? ";
                    query += "order by upd_datetime desc";
                    command = new OdbcCommand(query, connection);
                    command.Parameters.AddWithValue("@ename", memberSearch.Ename);
                }
                else if (!string.IsNullOrEmpty(memberSearch.Tel_mobile))
                {
                    query += "AND tel_mobile = ? ";
                    query += "order by upd_datetime desc";
                    command = new OdbcCommand(query, connection);
                    command.Parameters.AddWithValue("@tel_mobile", memberSearch.Tel_mobile);
                }
                else if (!string.IsNullOrEmpty(memberSearch.Tel_home))
                {
                    query += "AND tel_home = ? ";
                    query += "order by upd_datetime desc";
                    command = new OdbcCommand(query, connection);
                    command.Parameters.AddWithValue("@tel_home", memberSearch.Tel_home);
                }
                else if (!string.IsNullOrEmpty(memberSearch.Email))
                {
                    query += "AND email = ? ";
                    query += "order by upd_datetime desc";
                    command = new OdbcCommand(query, connection);
                    command.Parameters.AddWithValue("@email", memberSearch.Email);
                }
                else
                {
                    connection.Close();
                    return Enumerable.Empty<MemberSearchResultDto>().ToList();
                }

                Debug.WriteLine("command.CommandText");
                Debug.WriteLine(command.CommandText);
                using (OdbcDataReader reader = command.ExecuteReader())
                {
                    if (reader.HasRows)
                    {
                        var dataTable = new DataTable();
                        dataTable.Load(reader);
                        string JSONString = JsonConvert.SerializeObject(dataTable);
                        var result = JsonConvert.DeserializeObject<IEnumerable<MemberSearchResultDto>>(JSONString).ToList();
                        return result;
                    }
                    else
                    {
                        connection.Close();
                        return Enumerable.Empty<MemberSearchResultDto>().ToList();
                    }
                }
            }
        }

        public List<MemberReadDto> GetMemberInfo(string mem_no)
        {
            using (OdbcConnection connection = new OdbcConnection(_connectionString))
            {
                connection.Open();

                string query = @"select mem_type_id, member_type_desc, mem_no, cname, birth_month, birth_year, prefix_mobile, tel_mobile, gender_id as sex_id, age_range_id, email,  
                                region_id, address, join_date, promotion_flag as promotion_message, crt_shopid, membership_expired_date, amount_total, point_bal, mem_status_id
                                from v_member_info
                                where mem_no = ?";
                OdbcCommand command = new OdbcCommand(query, connection);
                command.Parameters.AddWithValue("@mem_no", mem_no);

                using (OdbcDataReader reader = command.ExecuteReader())
                {
                    if (reader.HasRows)
                    {
                        var dataTable = new DataTable();
                        dataTable.Load(reader);
                        string JSONString = JsonConvert.SerializeObject(dataTable);
                        var result = JsonConvert.DeserializeObject<IEnumerable<MemberReadDto>>(JSONString).ToList();
                        return result;
                    }
                    else
                    {
                        connection.Close();
                        return Enumerable.Empty<MemberReadDto>().ToList();
                    }
                }
            }
        }
        public void UpdateMemberFlat(string mem_no)
        {
            using (OdbcConnection connection = new OdbcConnection(_connectionString))
            {
                connection.Open();
                string query = @"update mt_member set emarsys_uploaded = 1 where mem_no = ?";
                OdbcCommand command = new OdbcCommand(query, connection);
                command.Parameters.AddWithValue("@mem_no", mem_no);

                command.ExecuteNonQuery();
            }
        }
        public async Task<bool> UpdateMemberProperty(string mem_no, string staff_name, string action)
        {
            string value_string = action == "NEW_MEMBER" ? "WEB_FORM_NEW_MEMBER" : "WEB_FORM_UPDATE_MEMBER";
            string property_name = action == "NEW_MEMBER" ? "INSERT_SOURCE" : "UPDATE_SOURCE";
            DateTime current_datetime = DateTime.Now;
            DateTime last_modified = current_datetime;
            DateTime value_datetime = current_datetime;

            using (OdbcConnection connection = new OdbcConnection(_connectionString))
            {
                try
                {
                    connection.Open();

                    // check if mt_member_property record exists
                    //string check_query = @"select * from mt_member_property
                    //                where mem_no = ? and property_name = 'UPDATE_SOURCE'";
                    string check_query = @"select * from mt_member_property
                                    where mem_no = ? and property_name = ?";
                    OdbcCommand check_command = new OdbcCommand(check_query, connection);
                    check_command.Parameters.AddWithValue("@mem_no", mem_no);
                    check_command.Parameters.AddWithValue("@property_name", property_name);

                    OdbcDataReader reader = check_command.ExecuteReader();

                    // update mt_member_property record
                    if (reader.HasRows)
                    {
                        string amended_user = staff_name;
                        DateTime amended_datetime = current_datetime;


                        //string query = @"update mt_member_property
                        //        set amended_user = ?, amended_datetime = ?, last_modified = ?, value_datetime = ?, value_string = ?
                        //        where mem_no = ? 
                        //        and property_name = 'UPDATE_SOURCE'";
                        string query = @"update mt_member_property
                                set amended_user = ?, amended_datetime = ?, last_modified = ?, value_datetime = ?, value_string = ?
                                where mem_no = ? 
                                and property_name = ?";
                        OdbcCommand command = new OdbcCommand(query, connection);
                        command.Parameters.AddWithValue("@amended_user", amended_user);
                        command.Parameters.AddWithValue("@amended_datetime", amended_datetime);
                        command.Parameters.AddWithValue("@last_modified", last_modified);
                        command.Parameters.AddWithValue("@value_datetime", value_datetime);
                        command.Parameters.AddWithValue("@value_string", value_string);
                        command.Parameters.AddWithValue("@mem_no", mem_no);
                        command.Parameters.AddWithValue("@property_name", property_name);
                        await command.ExecuteNonQueryAsync();
                        return true;
                    }
                    // insert mt_member_property record
                    else
                    {
                        string created_user = staff_name;
                        DateTime created_datetime = current_datetime;
                        string query = @"insert into mt_member_property 
                                    (mem_no, created_user, created_datetime, amended_user, amended_datetime,
                                    deleted, last_modified, property_name, value_numeric, value_datetime, 
                                    value_boolean, value_string) values 
                                    (?, ?, ?, ?, ?,  
                                     ?, ?, ?, ?, ?,  
                                     ?, ? )";
                        OdbcCommand command = new OdbcCommand(query, connection);
                        command.Parameters.AddWithValue("@mem_no", mem_no);
                        command.Parameters.AddWithValue("@created_user", created_user);
                        command.Parameters.AddWithValue("@created_datetime", created_datetime);
                        command.Parameters.AddWithValue("@amended_user", null);
                        command.Parameters.AddWithValue("@amended_datetime", null);
                        command.Parameters.AddWithValue("@deleted", "N");
                        command.Parameters.AddWithValue("@last_modified", last_modified);
                        //command.Parameters.AddWithValue("@property_name", "UPDATE_SOURCE");
                        command.Parameters.AddWithValue("@property_name", property_name);
                        command.Parameters.AddWithValue("@value_numeric", null);
                        command.Parameters.AddWithValue("@value_datetime", value_datetime);
                        command.Parameters.AddWithValue("@value_boolean", null);
                        command.Parameters.AddWithValue("@value_string", value_string);

                        await command.ExecuteNonQueryAsync();
                        return true;
                    }
                }
                catch (Exception ex)
                {
                    Debug.WriteLine(ex.ToString());
                    return false;
                }
            }
        }
    }
}
