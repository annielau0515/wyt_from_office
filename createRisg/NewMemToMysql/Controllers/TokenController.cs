using NewMemToMysql.Data;
using NewMemToMysql.Model;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Data.Odbc;
using System.Diagnostics;

namespace NewMemToMysql.Controllers
{
    [Route("[controller]")]
    [ApiController]
    public class TokenController : ControllerBase
    {
        private readonly HttpClient _httpClient;
        // readonly ILogger<DatabaseController> _logger;
        private readonly IConfiguration _configuration;
        private readonly ITokenRepo _tokenRepo;

        public TokenController(
            IHttpClientFactory httpClientFactory,
            //ILogger<DatabaseController> logger,
            IConfiguration configuration,
            ITokenRepo tokenRepo)
        {
            _httpClient = httpClientFactory.CreateClient();
            //_logger = logger;
            _configuration = configuration;
            _tokenRepo = tokenRepo;
        }

        [HttpPost("get-token")]
        public async Task<IActionResult> GetToken()
        {
            try
            {
                var res = await _tokenRepo.GetToken();
                return Ok(res);
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex.ToString());
                return BadRequest();
            }
        }
    }
}
