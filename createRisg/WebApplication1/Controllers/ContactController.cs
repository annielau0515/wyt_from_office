using createRisg.Data;
using createRisg.Model;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json.Converters;
using System.Data.Odbc;
using System.Diagnostics;
using System.Net.Http.Headers;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Transactions;
using createRisg.Dtos;
using System.Drawing;
using Microsoft.AspNetCore.Authorization;

namespace createRisg.Controllers
{
    [Route("[controller]")]
    [ApiController]
    [Authorize(Policy = "AllowedUserPolicy")]
    public class ContactController : ControllerBase
    {
        private readonly ITokenRepo _TokenRepo;
        private readonly IContactRepo _ContactRepo;
        private readonly IMemberRepo _MemberRepo;
        private readonly ILogger<ContactController> _logger;
        public ContactController(ITokenRepo tokenRepo, IContactRepo contactRepo, IMemberRepo memberRepo, ILogger<ContactController> logger)
        {
            _TokenRepo = tokenRepo;
            _ContactRepo = contactRepo;
            _MemberRepo = memberRepo;
            _logger = logger;
        }

        [HttpPatch("upsert")]
        public async Task<ActionResult> UpsertContact([FromBody] Contact contact)
        {           
            try
            {
                // TODO: validation
                if (string.IsNullOrEmpty(contact.phone)) return BadRequest("請輸入聯絡電話。");
                if (await _ContactRepo.PhoneExistsAsync(contact.phone))
                {
                    return BadRequest($"此電話號碼已是會員: {contact.phone}");
                }
                if (string.IsNullOrEmpty(contact.memberTypeDesc)) return BadRequest("請選擇會員類別。");
                if (contact.memBodYear == null && contact.ageRangeId == null) return BadRequest("請輸入出生年份或年齡組別!");
                if (string.IsNullOrEmpty(contact.chineseName)) return BadRequest("請輸入姓名。");
                if (contact.memBodMonth == null) return BadRequest("請輸入正確的出生月份。");
                if (!string.IsNullOrEmpty(contact.memBodYear) && int.TryParse(contact.memBodYear, out int birthYear))
                {
                    if (birthYear < 1900 || birthYear > DateTime.Now.Year - 18) return BadRequest("請輸入正確的出生年份。");
                }

                var token = await _TokenRepo.GetToken();
                var result = await _ContactRepo.UpsertContactAsync(contact, token);

                string message = $"已成功登記會員！會員號碼是您的電話號碼: {contact.phone}";

                // Call UpdateMemberFlat if memberNo is not null
                if (!string.IsNullOrEmpty(contact.memberNo))
                {
                    // Assuming you have access to MemberRepo instance as _memberRepo
                    _MemberRepo.UpdateMemberFlat(contact.memberNo);
                }

                //return Ok(new { Success = result, Message = $"已成功登記會員！會員號碼是您的電話號碼: {contact.phone}" });
                return Ok(message);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error upserting contact");
                return StatusCode(500, new { Error = ex.Message });
            }
        }
        [HttpGet("search")]
        public async Task<ActionResult<IEnumerable<dynamic>>> SearchContacts([FromQuery] ContactSearchParamDto contact)
        {
            try
            {
                if (string.IsNullOrEmpty(contact.phone) && string.IsNullOrEmpty(contact.memberNo) && string.IsNullOrEmpty(contact.chineseName))
                {
                    return BadRequest("請提供至少一個搜索條件 (電話、會員編號或中文姓名)");
                } 
                if (!string.IsNullOrEmpty(contact.phone))
                {
                    if (contact.phone.Length < 8)
                    {
                        return BadRequest("電話號碼需要有8位數字或以上。");
                    }
                }
                var contacts = await _ContactRepo.GetContactsInfo(contact.phone, contact.memberNo, contact.chineseName);

                //if (contacts == null || !contacts.Any())
                //{
                //    //return NotFound("沒有找到資料，請開設會員。");
                //    return Ok("沒有找到資料，請開設會員。");
                //}
                return Ok(contacts);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "搜索會員時發生錯誤");
                return StatusCode(500, new { Error = ex.Message });
            }
        }
        [HttpPost("searchIPOS")]
        public async Task<ActionResult<IEnumerable<dynamic>>> SearchContactsIPOS([FromBody] ContactSearchParamDto contact)
        {
            try
            {
                if (string.IsNullOrEmpty(contact.phone) && string.IsNullOrEmpty(contact.memberNo) && string.IsNullOrEmpty(contact.chineseName) && string.IsNullOrEmpty(contact.englishName))
                {
                    return BadRequest("請提供至少一個搜索條件 (電話、會員編號、中文姓名或英文姓名)");
                }
                if (!string.IsNullOrEmpty(contact.phone))
                {
                    if (contact.phone.Length < 8)
                    {
                        return BadRequest("電話號碼需要有8位數字或以上。");
                    }
                }
                var contacts = await _ContactRepo.GetContactsIPOSInfo(contact.phone, contact.memberNo, contact.chineseName, contact.englishName);

                //if (contacts == null || !contacts.Any())
                //{
                //    //return NotFound("沒有找到資料，請開設會員。");
                //    return Ok("沒有找到資料，請開設會員。");
                //}
                return Ok(contacts);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "搜索會員時發生錯誤");
                return StatusCode(500, new { Error = ex.Message });
            }
        }
        [HttpPatch("update")]
        public async Task<ActionResult> UpdateContact([FromBody] Contact contact)
        {
            try
            {
                // TODO: validation
                if (string.IsNullOrEmpty(contact.phone)) return BadRequest("請輸入聯絡電話。");
                if (string.IsNullOrEmpty(contact.memberTypeDesc)) return BadRequest("請選擇會員類別。");
                if (contact.memBodYear == null && contact.ageRangeId == null) return BadRequest("請輸入出生年份或年齡組別!");
                if (string.IsNullOrEmpty(contact.chineseName)) return BadRequest("請輸入姓名。");
                if (contact.memBodMonth == null) return BadRequest("請輸入正確的出生月份。");
                if (!string.IsNullOrEmpty(contact.memBodYear) && int.TryParse(contact.memBodYear, out int birthYear))
                {
                    if (birthYear < 1900 || birthYear > DateTime.Now.Year - 18) return BadRequest("請輸入正確的出生年份。");
                }
                if (await _ContactRepo.PhoneExistsAsync(contact.phone))
                {
                    var token = await _TokenRepo.GetToken();
                    var result = await _ContactRepo.UpsertContactAsync(contact, token);

                } else return BadRequest($"此電話號碼不是會員: {contact.phone}！請登記會員。");

                string message = $"已成功修改會員資料！";

                return Ok(message);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error upserting contact");
                return StatusCode(500, new { Error = ex.Message });
            }
        }
        [HttpGet("TcmSearch")]
        public async Task<ActionResult<IEnumerable<dynamic>>> SearchTcm([FromQuery] TcmSearchParamDto tcmPatient)
        {
            try
            {
                if (string.IsNullOrEmpty(tcmPatient.ContactTel) && string.IsNullOrEmpty(tcmPatient.CustomerID) && string.IsNullOrEmpty(tcmPatient.ChineseName) && string.IsNullOrEmpty(tcmPatient.IDNo))
                {
                    return BadRequest("請提供至少一個搜索條件 (電話、會員編號、中文姓名或身份證號碼)");
                }
                if (!string.IsNullOrEmpty(tcmPatient.ContactTel))
                {
                    if (tcmPatient.ContactTel.Length < 8)
                    {
                        return BadRequest("電話號碼需要有8位數字或以上。");
                    }
                }
                if (!string.IsNullOrEmpty(tcmPatient.IDNo))
                {
                    if (tcmPatient.IDNo.Length < 6)
                    {
                        return BadRequest("請輸入身份證號碼頭6位數字。");
                    }
                }
                var contacts = await _ContactRepo.GetTcmInfo(tcmPatient.ContactTel, tcmPatient.CustomerID, tcmPatient.ChineseName, tcmPatient.IDNo);

                //if (contacts == null || !contacts.Any())
                //{
                //    //return NotFound("沒有找到資料，請開設會員。");
                //    return Ok("沒有找到資料，請開設會員。");
                //}
                return Ok(contacts);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "搜索會員時發生錯誤");
                return StatusCode(500, new { Error = ex.Message });
            }
        }
    }
}
