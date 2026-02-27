using NewMemToMysql.Data;
using NewMemToMysql.Model;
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

namespace NewMemToMysql.Controllers
{
    [Route("[controller]")]
    [ApiController]
    public class ContactController : ControllerBase
    {
        private readonly ITokenRepo _TokenRepo;
        private readonly IContactRepo _ContactRepo;
        private readonly ILogger<ContactController> _logger;
        public ContactController(ITokenRepo tokenRepo, IContactRepo contactRepo, ILogger<ContactController> logger)
        {
            _TokenRepo = tokenRepo;
            _ContactRepo = contactRepo;
            _logger = logger;
        }

        [HttpPost("upsert-contact")]
        public async Task<ActionResult> UpsertContact([FromBody] Contact contact)
        {           
            try
            {
                // TODO: validation
                if (string.IsNullOrEmpty(contact.memberTypeDesc)) return BadRequest("請選擇會員類別。");
                if (contact.memBodYear == null && contact.ageRangeId == null) return BadRequest("請輸入出生年份或年齡組別!");
                if (string.IsNullOrEmpty(contact.chineseName)) return BadRequest("請輸入姓名。");
                if (contact.memBodMonth == null) return BadRequest("請輸入正確的出生月份。");
                if (!string.IsNullOrEmpty(contact.memBodYear) && int.TryParse(contact.memBodYear, out int birthYear))
                {
                    if (birthYear < 1900 || birthYear > DateTime.Now.Year - 18) return BadRequest("請輸入正確的出生年份。");
                }
                if (string.IsNullOrEmpty(contact.phone)) return BadRequest("請輸入聯絡電話。");

                var token = await _TokenRepo.GetToken();
                var result = await _ContactRepo.UpsertContactAsync(contact, token);

                return Ok(new { Success = result, Message = "Contact upserted successfully" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error upserting contact");
                return StatusCode(500, new { Error = ex.Message });
            }
        }
    }
}
