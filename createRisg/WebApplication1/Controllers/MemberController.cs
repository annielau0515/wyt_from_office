using createRisg.Data;
using createRisg.Dtos;
using createRisg.Model;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Data.Odbc;
using System.Diagnostics;

namespace createRisg.Controllers
{
    [Route("[controller]")]
    [ApiController]
    //[Authorize(Policy = "AllowedUserPolicy")]
    public class MemberController : ControllerBase
    {
        private static string _connectionString;
        private readonly IMemberRepo _memberRepo;
        public MemberController(IConfiguration configuration, IMemberRepo memberRepo)
        {
            _connectionString = configuration.GetConnectionString("Sybase");
            _memberRepo = memberRepo;
        }

        [HttpPost, Route("Search")]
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

        [HttpPost]
        public async Task<ActionResult> CreateMember(mt_member member)
        {
            // TODO: validation
            if (string.IsNullOrEmpty(member.prefix)) return BadRequest("請選擇會員類別。");
            if (member.birth_year == 0 && member.age_range_id == 0) return BadRequest("請輸入出生年份或年齡組別!");
            if (string.IsNullOrEmpty(member.cname)) return BadRequest("請輸入姓名。");
            if (member.birth_month < 1 || member.birth_month > 12) return BadRequest("請輸入正確的出生月份。");
            if (member.birth_year != 0 && (member.birth_year < 1900 || member.birth_year > DateTime.Now.Year - 18)) return BadRequest("請輸入正確的出生年份。");
            if (string.IsNullOrEmpty(member.tel_mobile)) return BadRequest("請輸入聯絡電話。");

            if (string.IsNullOrEmpty(member.insert_inv_type))
            {
                return BadRequest("請選擇合資格之發票類型。如果找不到選項，請重新整理頁面。");
            }

            using (OdbcConnection connection = new OdbcConnection(_connectionString))
            {
                connection.Open();
                using (OdbcTransaction transaction = connection.BeginTransaction())
                {
                    try
                    {
                        // check if mobile exists
                        string searchMemNo = await IsMemberExistByMobile(connection, transaction, member.tel_mobile);
                        if (searchMemNo != null) return BadRequest("已使用過這個電話號碼登記! 會員號碼: " + searchMemNo);

                        int mem_id = await UpdateAndGetMemID(connection, transaction, member.prefix);
                        member.mem_id = mem_id;
                        member.mem_no = member.prefix + mem_id.ToString("D6");

                        await InsertMtMember(connection, transaction, member);
                        await InsertMemberCard(connection, transaction, member);
                        await InsertUpdateMemberProperty(connection, transaction, member.mem_no, member.staff_name, "NEW_MEMBER");
                        // 發票類型
                        await InsertInvType(connection, transaction, member.mem_no, member.staff_name, member.insert_inv_type);

                        transaction.Commit();
                        string message = "成功登記會員！會員號碼是 " + member.mem_no + "。";
                        return Ok(message);
                    }
                    catch (Exception ex)
                    {
                        transaction.Rollback();
                        Debug.WriteLine(ex.ToString());
                        return BadRequest(ex.ToString());
                    }
                }
            }
        }

        [HttpPost, Route("CreateMemberByMemNo")]
        public async Task<ActionResult> CreateMemberByMemNo(mt_member member)
        {
            // TODO: validation
            if (string.IsNullOrEmpty(member.prefix)) return BadRequest("請選擇會員類別。");
            if (member.birth_year == 0 && member.age_range_id == 0) return BadRequest("請輸入出生年份或年齡組別!");
            if (string.IsNullOrEmpty(member.cname)) return BadRequest("請輸入姓名。");
            if (member.birth_month < 1 || member.birth_month > 12) return BadRequest("請輸入正確的出生月份。");
            if (member.birth_year != 0 && (member.birth_year < 1900 || member.birth_year > DateTime.Now.Year - 18)) return BadRequest("請輸入正確的出生年份。");
            if (string.IsNullOrEmpty(member.tel_mobile)) return BadRequest("請輸入聯絡電話。");

            if (member.mem_id == null) return BadRequest("請提供會員編號。");
            member.mem_no = member.prefix + member.mem_id.Value.ToString("D6");
            string mem_card_no = member.mem_no + "01";
            member.mem_no_card = mem_card_no;

            using (OdbcConnection connection = new OdbcConnection(_connectionString))
            {
                connection.Open();
                using (OdbcTransaction transaction = connection.BeginTransaction())
                {
                    try
                    {
                        var res1 = await IsMemberNotActivated(connection, transaction, member.mem_no);
                        var res2 = await IsMemberCardNotActivated(connection, transaction, mem_card_no);
                        if (!res1 || !res2) return BadRequest("會員編號不正確或已登記。");

                        // create member by update
                        await UpdateMtMemberAsCreate(connection, transaction, member);
                        await InsertUpdateMemberProperty(connection, transaction, member.mem_no, member.staff_name, "NEW_MEMBER");
                        transaction.Commit();
                        string message = "成功登記會員！會員號碼是 " + member.mem_no + "。";
                        return Ok(message);
                    }
                    catch (Exception ex)
                    {
                        transaction.Rollback();
                        Debug.WriteLine(ex.ToString());
                        return BadRequest(ex.ToString());
                    }

                }
            }
        }

        [HttpPut]
        public async Task<ActionResult> UpdateMember(mt_member member)
        {
            using (OdbcConnection connection = new OdbcConnection(_connectionString))
            {
                connection.Open();

                // check if member already exists
                using (OdbcTransaction transaction = connection.BeginTransaction())
                {
                    try
                    {
                        bool check_mem_no = await IsMemberExistByMemNo(connection, transaction, member.mem_no ?? "");
                        if (!check_mem_no)
                        {
                            return BadRequest("找不到會員紀錄。");
                        }
                    }
                    catch (Exception ex)
                    {
                        transaction.Rollback();
                        Debug.WriteLine(ex.ToString());
                        return BadRequest(ex.ToString());
                    }
                }

                // TODO: validation?

                // update member 
                using (OdbcTransaction transaction = connection.BeginTransaction())
                {
                    try
                    {
                        await UpdateMtMember(connection, transaction, member);
                        transaction.Commit();
                    }
                    catch (Exception ex)
                    {
                        transaction.Rollback();
                        Debug.WriteLine(ex.ToString());
                        return BadRequest(ex.ToString());
                    }
                }
                return Ok();
            }
        }

        private static async Task<bool> IsMemberExistByMemNo(OdbcConnection connection, OdbcTransaction transaction, string mem_no)
        {
            Debug.WriteLine("***IsMemberExistByMemNo***");
            string check_query = "select top 1 mem_no from mt_member " +
                           "where mem_no = ?";
            using (OdbcCommand command = new OdbcCommand(check_query, connection, transaction))
            {
                command.Parameters.AddWithValue("@mem_no", mem_no);
                object result = await command.ExecuteScalarAsync();
                return result != null;
            }
        }

        private static async Task<string?> IsMemberExistByMobile(OdbcConnection connection, OdbcTransaction transaction, string tel_mobile)
        {
            Debug.WriteLine("***IsMemberExistByMobile***");
            string check_query = "select top 1 mem_no from mt_member " +
                           "where tel_mobile = ?" +
                           "order by crt_datetime desc";
            using (OdbcCommand command = new OdbcCommand(check_query, connection, transaction))
            {
                command.Parameters.AddWithValue("@tel_mobile", tel_mobile);
                object result = await command.ExecuteScalarAsync();
                string mem_no = result != null ? result.ToString() : null;
                return mem_no;
            }
        }

        private static async Task UpdateMtMember(OdbcConnection connection, OdbcTransaction transaction, mt_member member)
        {
            string query = "UPDATE dba.mt_member " +
                        "SET cname = ?, sex_id = ?, birth_month = ?, birth_year = ?, age_range_id = ?, " +
                        "Email = ?, prefix_mobile = ?, tel_mobile = ?, region_id = ?, address = ?, " +
                        "upd_usr = ?, upd_shopid = ?, upd_datetime = ?, last_modified = ?, shopline_process_code = ?, " +
                        "promotion_message = ? " +
                        "WHERE mem_no = ?;";
            using (OdbcCommand command = new OdbcCommand(query, connection, transaction))
            {
                command.Parameters.AddWithValue("@cname", member.cname);
                command.Parameters.AddWithValue("@sex_id", member.sex_id);
                command.Parameters.AddWithValue("@birth_month", member.birth_month);
                command.Parameters.AddWithValue("@birth_year", member.birth_year ?? 0);
                command.Parameters.AddWithValue("@age_range_id", member.age_range_id ?? 0);
                command.Parameters.AddWithValue("@Email", member.Email ?? "");
                command.Parameters.AddWithValue("@prefix_mobile", member.prefix_mobile);
                command.Parameters.AddWithValue("@tel_mobile", member.tel_mobile ?? "");
                command.Parameters.AddWithValue("@region_id", member.region_id);
                command.Parameters.AddWithValue("@address", member.address ?? "");
                command.Parameters.AddWithValue("@upd_usr", member.staff_name ?? "");
                command.Parameters.AddWithValue("@upd_shopid", member.upd_shopid ?? "");
                command.Parameters.AddWithValue("@upd_datetime", DateTime.Now);
                command.Parameters.AddWithValue("@last_modified", DateTime.Now);
                command.Parameters.AddWithValue("@shopline_process_code", "UPDATE_PENDING");
                command.Parameters.AddWithValue("@promotion_message", member.promotion_message);
                command.Parameters.AddWithValue("@mem_no", member.mem_no);

                await command.ExecuteNonQueryAsync();
            }
            Debug.WriteLine("InsertUpdateMemberProperty");
            await InsertUpdateMemberProperty(connection, transaction, member.mem_no, member.staff_name, "UPDATE_MEMBER");
        }

        // insert or update mt_member_property for insert/update source
        public static async Task InsertUpdateMemberProperty(OdbcConnection connection, OdbcTransaction transaction, string mem_no, string staff_name, string action)
        {
            string value_string = action == "NEW_MEMBER" ? "WEB_FORM_NEW_MEMBER" : "WEB_FORM_UPDATE_MEMBER";
            string property_name = action == "NEW_MEMBER" ? "INSERT_SOURCE" : "UPDATE_SOURCE";
            DateTime current_datetime = DateTime.Now;

            string check_query = @"select * from mt_member_property
                                    where mem_no = ? and property_name = ?";
            using (OdbcCommand check_command = new OdbcCommand(check_query, connection, transaction))
            {
                check_command.Parameters.AddWithValue("@mem_no", mem_no);
                check_command.Parameters.AddWithValue("@property_name", property_name);
                var reader = await check_command.ExecuteReaderAsync();

                // update mt_member_property record
                if (reader.HasRows)
                {
                    await UpdateMemberProperty(connection, transaction, mem_no, staff_name, current_datetime, value_string, property_name);
                }
                else
                {
                    await InsertMemberProperty(connection, transaction, mem_no, staff_name, current_datetime, value_string, property_name);
                }
            }
        }

        public static async Task UpdateMemberProperty(OdbcConnection connection, OdbcTransaction transaction, string mem_no, string staff_name, DateTime current_datetime, string value_string, string property_name)
        {
            string query = @"update mt_member_property
                            set amended_user = ?, amended_datetime = ?, last_modified = ?, value_datetime = ?, value_string = ?
                            where mem_no = ? 
                            and property_name = ?";
            string amended_user = staff_name;
            DateTime amended_datetime = current_datetime;
            DateTime last_modified = current_datetime;
            DateTime value_datetime = current_datetime;
            using (OdbcCommand command = new OdbcCommand(query, connection, transaction))
            {
                command.Parameters.AddWithValue("@amended_user", amended_user);
                command.Parameters.AddWithValue("@amended_datetime", amended_datetime);
                command.Parameters.AddWithValue("@last_modified", last_modified);
                command.Parameters.AddWithValue("@value_datetime", value_datetime);
                command.Parameters.AddWithValue("@value_string", value_string);
                command.Parameters.AddWithValue("@mem_no", mem_no);
                command.Parameters.AddWithValue("@property_name", property_name);
                await command.ExecuteNonQueryAsync();
            }
        }

        public static async Task InsertMemberProperty(OdbcConnection connection, OdbcTransaction transaction, string mem_no, string staff_name, DateTime current_datetime, string value_string, string property_name)
        {
            string query = @"insert into mt_member_property 
                            (mem_no, created_user, created_datetime, amended_user, amended_datetime,
                            deleted, last_modified, property_name, value_numeric, value_datetime, 
                            value_boolean, value_string) values 
                            (?, ?, ?, ?, ?,  
                            ?, ?, ?, ?, ?,  
                            ?, ? )";
            string created_user = staff_name;
            DateTime created_datetime = current_datetime;
            DateTime last_modified = current_datetime;
            DateTime value_datetime = current_datetime;
            using (OdbcCommand command = new OdbcCommand(query, connection, transaction))
            {
                command.Parameters.AddWithValue("@mem_no", mem_no);
                command.Parameters.AddWithValue("@created_user", created_user);
                command.Parameters.AddWithValue("@created_datetime", created_datetime);
                command.Parameters.AddWithValue("@amended_user", null);
                command.Parameters.AddWithValue("@amended_datetime", null);
                command.Parameters.AddWithValue("@deleted", "N");
                command.Parameters.AddWithValue("@last_modified", last_modified);
                command.Parameters.AddWithValue("@property_name", property_name);
                command.Parameters.AddWithValue("@value_numeric", null);
                command.Parameters.AddWithValue("@value_datetime", value_datetime);
                command.Parameters.AddWithValue("@value_boolean", null);
                command.Parameters.AddWithValue("@value_string", value_string);
                await command.ExecuteNonQueryAsync();
            }
        }

        // insert mt_member_property for insert_inv_type
        public static async Task InsertInvType(OdbcConnection connection, OdbcTransaction transaction, string mem_no, string staff_name, string insert_inv_type)
        {
            await InsertMemberProperty(connection, transaction, mem_no, staff_name, DateTime.Now, insert_inv_type, "INSERT_INV_TYPE");
        }

        private static async Task<int> UpdateAndGetMemID(OdbcConnection connection, OdbcTransaction transaction, string prefix = "V")
        {
            Debug.WriteLine("***UpdateAndGetMemID***");
            int mem_id = 0;
            string update_query = "UPDATE sys_member_type " +
                                  "SET mt_cnt = mt_cnt + 1 " +
                                  "WHERE prefix = ?";
            using (OdbcCommand command = new OdbcCommand(update_query, connection, transaction))
            {
                command.Parameters.AddWithValue("@prefix", prefix);
                await command.ExecuteNonQueryAsync();
            }

            string get_query = "SELECT mt_cnt FROM sys_member_type WHERE prefix = ?";
            using (OdbcCommand command = new OdbcCommand(get_query, connection, transaction))
            {
                command.Parameters.AddWithValue("@prefix", prefix);
                using (OdbcDataReader reader = command.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        int.TryParse(reader.GetString(0), out mem_id);
                    }
                }
            }

            return mem_id;
        }
        private static async Task InsertMtMember(OdbcConnection connection, OdbcTransaction transaction, mt_member member)
        {
            Debug.WriteLine("***InsertMtMember***");

            string query = "INSERT INTO dba.mt_member " +
                        "(mem_type_id, mem_id, mem_no, cname, ename, " +
                        "birth_year, birth_month, tel_mobile, Email, staff_name, " +
                        "join_date, crt_datetime, address, crt_shopid, sex_id, " +
                        "age_range_id, region_id, prefix_mobile, last_modified, crt_usr, " +
                        "promotion_message, status_record, staff_related, mem_status_id, company_member_card_code, " +
                        "company_member_card_no, shopline_process_code, card_issue_cnt) " +
                        "VALUES " +
                        "(?, ?, ?, ?, ?, ?, ?, ?, ?, ?, " +
                        "?, ?, ?, ?, ?, ?, ?, ?, ?, ?, " +
                        "?, ?, ?, ?, ?, ?, ?, ?)";
            using (OdbcCommand command = new OdbcCommand(query, connection, transaction))
            {
                command.Parameters.AddWithValue("@mem_type_id", member.mem_type_id);
                command.Parameters.AddWithValue("@mem_id", member.mem_id);
                command.Parameters.AddWithValue("@mem_no", member.mem_no);
                command.Parameters.AddWithValue("@cname", member.cname ?? "");
                command.Parameters.AddWithValue("@ename", member.ename ?? "");
                command.Parameters.AddWithValue("@birth_year", member.birth_year ?? 0);
                command.Parameters.AddWithValue("@birth_month", member.birth_month);
                command.Parameters.AddWithValue("@tel_mobile", member.tel_mobile ?? "");
                command.Parameters.AddWithValue("@Email", member.Email ?? "");
                command.Parameters.AddWithValue("@staff_name", null ?? "");
                command.Parameters.AddWithValue("@join_date", DateTime.Now);
                command.Parameters.AddWithValue("@crt_datetime", DateTime.Now);
                command.Parameters.AddWithValue("@address", member.address ?? "");
                command.Parameters.AddWithValue("@crt_shopid", member.crt_shopid ?? "");
                command.Parameters.AddWithValue("@sex_id", member.sex_id);
                command.Parameters.AddWithValue("@age_range_id", member.age_range_id ?? 0);
                command.Parameters.AddWithValue("@region_id", member.region_id);
                command.Parameters.AddWithValue("@prefix_mobile", member.prefix_mobile);
                command.Parameters.AddWithValue("@last_modified", DateTime.Now);
                command.Parameters.AddWithValue("@crt_usr", member.staff_name ?? "");
                command.Parameters.AddWithValue("@promotion_message", member.promotion_message); //
                command.Parameters.AddWithValue("@status_record", 1); //
                command.Parameters.AddWithValue("@staff_related", 0); //
                command.Parameters.AddWithValue("@mem_status_id", 1); // member status
                command.Parameters.AddWithValue("@company_member_card_code", 0); // 
                command.Parameters.AddWithValue("@company_member_card_no", ""); // 
                command.Parameters.AddWithValue("@shopline_process_code", "ADD_PENDING"); // 
                command.Parameters.AddWithValue("@card_issue_cnt", 1); // 
                await command.ExecuteNonQueryAsync();
            }
        }
        private static async Task InsertMemberCard(OdbcConnection connection, OdbcTransaction transaction, mt_member member)
        {
            Debug.WriteLine("***InsertMemberCard***");
            string mem_card_no = member.mem_no + "01";
            string query = "INSERT INTO dba.mt_member_card " +
                           "(mem_card_no, mem_no, issue_no, enabled, enable_date, " +
                           "pick_shopid, pick_date, picked, crt_usr, crt_datetime, " +
                           "card_status_id, pick_optrid, exp_pick_shopid) " +
                           "VALUES (?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?) ";
            using (OdbcCommand command = new OdbcCommand(query, connection, transaction))
            {
                command.Parameters.AddWithValue("@mem_card_no", mem_card_no);
                command.Parameters.AddWithValue("@mem_no", member.mem_no);
                command.Parameters.AddWithValue("@issue_no", 1);
                command.Parameters.AddWithValue("@enabled", 1);
                command.Parameters.AddWithValue("@enable_date", DateTime.Now);
                command.Parameters.AddWithValue("@pick_shopid", member.crt_shopid ?? "");
                command.Parameters.AddWithValue("@pick_date", DateTime.Now);
                command.Parameters.AddWithValue("@picked", 1);
                command.Parameters.AddWithValue("@crt_usr", member.staff_name ?? "");
                command.Parameters.AddWithValue("@crt_datetime", DateTime.Now);
                command.Parameters.AddWithValue("@card_status_id", 2);
                command.Parameters.AddWithValue("@pick_optrid", member.staff_name ?? "");
                command.Parameters.AddWithValue("@exp_pick_shopid", member.crt_shopid ?? "");

                await command.ExecuteNonQueryAsync();
            }
        }

        private static async Task<bool> IsMemberNotActivated(OdbcConnection connection, OdbcTransaction transaction, string mem_no)
        {
            Debug.WriteLine("***IsMemberNotActivated***");
            string check_query = "select top 1 mem_no from mt_member " +
                           "where mem_no = ? and join_date is null and mem_status_id = 4";
            using (OdbcCommand command = new OdbcCommand(check_query, connection, transaction))
            {
                command.Parameters.AddWithValue("@mem_no", mem_no);
                object result = await command.ExecuteScalarAsync();
                return result != null;
            }
        }

        private static async Task<bool> IsMemberCardNotActivated(OdbcConnection connection, OdbcTransaction transaction, string mem_card_no)
        {
            Debug.WriteLine("***IsMemberCardNotActivated***");
            string check_query = "select top 1 mem_no from mt_member_card " +
                                "where mem_card_no = ? and pick_date is null and picked = 0 and card_status_id = 1";
            using (OdbcCommand command = new OdbcCommand(check_query, connection, transaction))
            {
                command.Parameters.AddWithValue("@mem_card_no", mem_card_no);
                object result = await command.ExecuteScalarAsync();
                return result != null;
            }
        }

        private static async Task UpdateMtMemberAsCreate(OdbcConnection connection, OdbcTransaction transaction, mt_member member)
        {
            Debug.WriteLine("***UpdateMtMemberAsCreate***");
            string query = "UPDATE dba.mt_member " +
                     "SET cname = ?, sex_id = ?, birth_month = ?, birth_year = ?, age_range_id = ?, " +
                     "Email = ?, prefix_mobile = ?, tel_mobile = ?, region_id = ?, address = ?, " +
                     "upd_usr = ?, upd_shopid = ?, upd_datetime = ?, last_modified = ?, shopline_process_code = ?, " +
                     "promotion_message = ?, join_date = ?, mem_status_id = ?, status_record = ?" +
                     "WHERE mem_no = ?;";
            using (OdbcCommand command = new OdbcCommand(query, connection, transaction))
            {
                command.Parameters.AddWithValue("@cname", member.cname);
                command.Parameters.AddWithValue("@sex_id", member.sex_id);
                command.Parameters.AddWithValue("@birth_month", member.birth_month);
                command.Parameters.AddWithValue("@birth_year", member.birth_year ?? 0);
                command.Parameters.AddWithValue("@age_range_id", member.age_range_id ?? 0);
                command.Parameters.AddWithValue("@Email", member.Email ?? "");
                command.Parameters.AddWithValue("@prefix_mobile", member.prefix_mobile);
                command.Parameters.AddWithValue("@tel_mobile", member.tel_mobile ?? "");
                command.Parameters.AddWithValue("@region_id", member.region_id);
                command.Parameters.AddWithValue("@address", member.address ?? "");
                command.Parameters.AddWithValue("@upd_usr", member.staff_name ?? "");
                command.Parameters.AddWithValue("@upd_shopid", member.crt_shopid ?? "");
                command.Parameters.AddWithValue("@upd_datetime", DateTime.Now);
                command.Parameters.AddWithValue("@last_modified", DateTime.Now);
                command.Parameters.AddWithValue("@shopline_process_code", "UPDATE_PENDING");
                command.Parameters.AddWithValue("@promotion_message", member.promotion_message);
                command.Parameters.AddWithValue("@join_date", DateTime.Now);
                command.Parameters.AddWithValue("@mem_status_id", 1);
                command.Parameters.AddWithValue("@status_record", 1);
                command.Parameters.AddWithValue("@mem_no", member.mem_no);
                await command.ExecuteNonQueryAsync();
            }
            string card_query = "UPDATE dba.mt_member_card " +
                     "SET pick_shopid = ?, pick_date = ?, picked = ?, upd_usr = ?, upd_datetime = ?, " +
                     "card_status_id = ?, pick_optrid = ? " +
                     "WHERE mem_card_no = ?;";
            using (OdbcCommand command = new OdbcCommand(card_query, connection, transaction))
            {
                command.Parameters.AddWithValue("@pick_shopid", member.crt_shopid ?? "");
                command.Parameters.AddWithValue("@pick_date", DateTime.Now);
                command.Parameters.AddWithValue("@picked", 1);
                command.Parameters.AddWithValue("@upd_usr", member.staff_name ?? "");
                command.Parameters.AddWithValue("@upd_datetime", DateTime.Now);
                command.Parameters.AddWithValue("@card_status_id", 2);
                command.Parameters.AddWithValue("@pick_optrid", member.staff_name ?? "");
                command.Parameters.AddWithValue("@mem_card_no", member.mem_no_card);

                await command.ExecuteNonQueryAsync();
            }
        }
    }
}
