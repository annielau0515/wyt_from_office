using System;
using System.Data;
using System.Data.Common;
using System.Data.Odbc;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Diagnostics.Metrics;
using System.Dynamic;
using System.Text.RegularExpressions;
using AdoNetCore.AseClient;
using createRisg.Data;
using createRisg.Model;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.FileSystemGlobbing.Internal;

namespace createRisg.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class InsertInfoController : ControllerBase
    {
        private static string _connectionString;
        private readonly IMemberRepo _memberRepo;

        public InsertInfoController(IConfiguration configuration, IMemberRepo memberRepo)
        {
            _connectionString = configuration.GetConnectionString("Sybase");
            _memberRepo = memberRepo;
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
                               "WHERE prefix = '" + prefix + "' ";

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
            else lastSixDigits = mem_no.Substring(length - 6);

            if (int.TryParse(lastSixDigits, out int result))
            {
                return result + 1;
            }
            else return 0;
        }

        public static void updateCNT(string prefix, string tel_mobile)
        //{
        {
            //using (OdbcConnection connection = new OdbcConnection(Model.Content.connectionString))
            using (OdbcConnection connection = new OdbcConnection(_connectionString))
            {
                connection.Open();

                string query = "IF NOT EXISTS (SELECT tel_mobile FROM mt_member WHERE tel_mobile = '" + tel_mobile + "')" +
                               "\nBEGIN" +
                               "\nUPDATE sys_member_type " +
                               "SET mt_cnt = mt_cnt + 1 " +
                               "where prefix = '" + prefix + "'" +
                               "\nEND";

                OdbcCommand command = new OdbcCommand(query, connection);
                command.ExecuteNonQuery();
            }
        }

        public static async Task<bool> insertMemCard(mt_member member)
        {
            member.mem_no_card = member.mem_no + "01";

            //using (OdbcConnection connection = new OdbcConnection(Model.Content.connectionString))
            using (OdbcConnection connection = new OdbcConnection(_connectionString))
            {
                try
                {
                    connection.Open();

                    //string query = "IF NOT EXISTS (SELECT tel_mobile FROM mt_member WHERE tel_mobile = '" + member.tel_mobile + "')" +
                    //               "\nBEGIN" +
                    //               "\nINSERT INTO dba.mt_member_card " +
                    //               "(mem_card_no, mem_no, issue_no, enabled, enable_date, pick_shopid, pick_date, picked, crt_usr, crt_datetime, " +
                    //               "upd_usr, upd_datetime, card_status_id, pick_optrid, exp_pick_shopid) " +
                    //               "VALUES (?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?) " +
                    //               "\nEND";            
                    string query = "INSERT INTO dba.mt_member_card " +
                                   "(mem_card_no, mem_no, issue_no, enabled, enable_date, pick_shopid, pick_date, picked, crt_usr, crt_datetime, " +
                                   "upd_usr, upd_datetime, card_status_id, pick_optrid, exp_pick_shopid) " +
                                   "VALUES (?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?) ";

                    OdbcCommand command = new OdbcCommand(query, connection);
                    command.Parameters.AddWithValue("@mem_card_no", member.mem_no_card);
                    command.Parameters.AddWithValue("@mem_no", member.mem_no);
                    command.Parameters.AddWithValue("@issue_no", 1);
                    command.Parameters.AddWithValue("@enabled", 1);
                    command.Parameters.AddWithValue("@enable_date", DateTime.Now);
                    command.Parameters.AddWithValue("@pick_shopid", member.crt_shopid);
                    command.Parameters.AddWithValue("@pick_date", DateTime.Now);
                    command.Parameters.AddWithValue("@picked", 1);
                    command.Parameters.AddWithValue("@crt_usr", member.staff_name);
                    command.Parameters.AddWithValue("@crt_datetime", DateTime.Now);
                    command.Parameters.AddWithValue("@upd_usr", member.staff_name);
                    command.Parameters.AddWithValue("@upd_datetime", DateTime.Now);
                    command.Parameters.AddWithValue("@card_status_id", 2);  // active
                    command.Parameters.AddWithValue("@pick_optrid", member.staff_name);
                    command.Parameters.AddWithValue("@exp_pick_shopid", member.crt_shopid);
                    await command.ExecuteNonQueryAsync();
                    return true;
                } catch (Exception ex)
                {

                    Debug.WriteLine("insertMemCard error:");
                    Debug.WriteLine(ex.ToString());
                    return false;
                }
            }
        }

        [HttpPost, Route("CreateMember")]
        public async Task<IActionResult> CreateMember(mt_member member)
        {
            //string user = "VIPWEB";
            string memNo = null;
            //int rowsAffected = 0;

            try
            {
                if (string.IsNullOrEmpty(member.prefix)) return BadRequest("請選擇會員類別。");
                string Message = "會員號碼: " + member.mem_no;
                var data = new List<dynamic>();

                if (member.birth_year == 0 && member.age_range_id == 0)
                {
                    //Message = "需要填寫其中一個!";
                    Message = "請輸入出生年份或年齡組別!";
                    return BadRequest(Message);
                }
                if (string.IsNullOrEmpty(member.cname))
                    return BadRequest("請輸入姓名。");

                if (member.birth_month < 1 || member.birth_month > 12)
                    return BadRequest("請輸入正確的出生月份。");

                if (member.birth_year != 0 && (member.birth_year < 1900 || member.birth_year > DateTime.Now.Year - 18))
                    return BadRequest("請輸入正確的出生年份。");

                memNo = GetMemNo(member.prefix).ToString("D6");
                updateCNT(member.prefix, member.tel_mobile);
                member.mem_no = member.prefix + memNo;

                using (OdbcConnection connection = new OdbcConnection(_connectionString))
                {
                    connection.Open();

                    // check if mobile exists
                    string check_query = "SELECT top 1 tel_mobile, mem_no FROM mt_member WHERE tel_mobile = ? order by last_modified desc";
                    OdbcCommand check_command = new OdbcCommand(check_query, connection);
                    check_command.Parameters.AddWithValue("@tel_mobile", member.tel_mobile);
                    using (var reader = await check_command.ExecuteReaderAsync())
                    {
                        if (reader.HasRows)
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
                            var memNos = ((dynamic)data[0]).mem_no;
                            return BadRequest("已使用過這個電話號碼登記! 會員號碼: " + memNos);
                        }
                    }

                    string query = "INSERT INTO dba.mt_member " +
                        "(mem_type_id, mem_no, cname, ename, birth_year, birth_month, tel_mobile, Email, staff_name, join_date, " +
                        "crt_datetime, upd_datetime, address, crt_shopid, upd_shopid, sex_id, age_range_id, region_id, prefix_mobile, last_modified, " +
                        "crt_usr, upd_usr, mem_id, promotion_message, status_record, staff_related, mem_status_id, company_member_card_code, company_member_card_no, shopline_process_code, " +
                        "card_issue_cnt) " +
                        "VALUES (?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?)";
                    OdbcCommand command = new OdbcCommand(query, connection);
                    command.Parameters.AddWithValue("@mem_type_id", member.mem_type_id);
                    command.Parameters.AddWithValue("@mem_no", member.mem_no);
                    command.Parameters.AddWithValue("@cname", member.cname);
                    command.Parameters.AddWithValue("@ename", member.ename);
                    command.Parameters.AddWithValue("@birth_year", member.birth_year);
                    command.Parameters.AddWithValue("@birth_month", member.birth_month);
                    command.Parameters.AddWithValue("@tel_mobile", member.tel_mobile);
                    command.Parameters.AddWithValue("@Email", member.Email);
                    command.Parameters.AddWithValue("@staff_name", null);
                    command.Parameters.AddWithValue("@join_date", DateTime.Now);
                    command.Parameters.AddWithValue("@crt_datetime", DateTime.Now);
                    command.Parameters.AddWithValue("@upd_datetime", DateTime.Now);
                    command.Parameters.AddWithValue("@address", member.address);
                    command.Parameters.AddWithValue("@crt_shopid", member.crt_shopid);
                    command.Parameters.AddWithValue("@upd_shopid", member.crt_shopid);
                    command.Parameters.AddWithValue("@sex_id", member.sex_id);
                    command.Parameters.AddWithValue("@age_range_id", member.age_range_id);
                    command.Parameters.AddWithValue("@region_id", member.region_id);
                    command.Parameters.AddWithValue("@prefix_mobile", member.prefix_mobile);
                    command.Parameters.AddWithValue("@last_modified", DateTime.Now);
                    command.Parameters.AddWithValue("@crt_usr", member.staff_name);
                    command.Parameters.AddWithValue("@upd_usr", member.staff_name);
                    command.Parameters.AddWithValue("@mem_id", memNo);
                    command.Parameters.AddWithValue("@promotion_message", member.promotion_message); //
                    command.Parameters.AddWithValue("@status_record", 1); //
                    command.Parameters.AddWithValue("@staff_related", 0); //
                    command.Parameters.AddWithValue("@mem_status_id", 1); // member status
                    command.Parameters.AddWithValue("@company_member_card_code", 0); // 
                    command.Parameters.AddWithValue("@company_member_card_no", ""); // 
                    command.Parameters.AddWithValue("@shopline_process_code", "ADD_PENDING"); // 
                    command.Parameters.AddWithValue("@card_issue_cnt", 1); // 
                    await command.ExecuteNonQueryAsync();

                    await insertMemCard(member);
                    await _memberRepo.UpdateMemberProperty(member.mem_no, member.staff_name, "NEW_MEMBER");
                    Message = "成功登記會員！會員號碼是 " + member.mem_no + "。";
                    return Ok(Message);
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex.Message);
                return StatusCode(500, "無法登記會員，請稍後再試或聯絡系統管理員。\n錯誤訊息：" + ex.Message);
            }
        }

        [HttpPost, Route("UpdateMember")]
        public async Task<IActionResult> UpdateMember(mt_member member)
        {
            string Message = "Update Success";

            try
            {
                using (OdbcConnection connection = new OdbcConnection(_connectionString))
                {
                    if (member.mem_no == null)
                    {
                        return BadRequest("找不到會員號碼。");
                    }

                    connection.Open();

                    string query = "UPDATE dba.mt_member " +
                        "SET cname = ?, sex_id = ?, birth_month = ?, birth_year = ?, age_range_id = ?, " +
                        "Email = ?, prefix_mobile = ?, tel_mobile = ?, region_id = ?, address = ?, " +
                        "upd_usr = ?, upd_shopid = ?, upd_datetime = ?, last_modified = ?, shopline_process_code = ?, " +
                        "promotion_message = ?" +
                        "WHERE mem_no = ?;";
                    OdbcCommand command = new OdbcCommand(query, connection);
                    command.Parameters.AddWithValue("@cname", member.cname);
                    command.Parameters.AddWithValue("@sex_id", member.sex_id);
                    command.Parameters.AddWithValue("@birth_month", member.birth_month);
                    command.Parameters.AddWithValue("@birth_year", member.birth_year);
                    command.Parameters.AddWithValue("@age_range_id", member.age_range_id);
                    command.Parameters.AddWithValue("@Email", member.Email);
                    command.Parameters.AddWithValue("@prefix_mobile", member.prefix_mobile);
                    command.Parameters.AddWithValue("@tel_mobile", member.tel_mobile);
                    command.Parameters.AddWithValue("@region_id", member.region_id);
                    command.Parameters.AddWithValue("@address", member.address);
                    command.Parameters.AddWithValue("@upd_usr", member.staff_name);
                    command.Parameters.AddWithValue("@upd_shopid", member.upd_shopid);
                    command.Parameters.AddWithValue("@upd_datetime", DateTime.Now);
                    command.Parameters.AddWithValue("@last_modified", DateTime.Now);
                    command.Parameters.AddWithValue("@shopline_process_code", "UPDATE_PENDING");
                    command.Parameters.AddWithValue("@promotion_message", member.promotion_message);
                    command.Parameters.AddWithValue("@mem_no", member.mem_no);

                    await command.ExecuteNonQueryAsync();
                    await _memberRepo.UpdateMemberProperty(member.mem_no, member.staff_name, "UPDATE_MEMBER");
                }
                return Ok(Message);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }

        }
    }

}