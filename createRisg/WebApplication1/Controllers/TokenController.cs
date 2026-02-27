using createRisg.Data;
using createRisg.Dtos;
using createRisg.Model;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Data.Odbc;
using System.Diagnostics;

namespace createRisg.Controllers
{
    [Route("[controller]")]
    [ApiController]
    public class TokenController : ControllerBase
    {
        private readonly HttpClient _httpClient;
        // readonly ILogger<DatabaseController> _logger;
        private readonly IConfiguration _configuration;

        public TokenController(
            IHttpClientFactory httpClientFactory,
            //ILogger<DatabaseController> logger,
            IConfiguration configuration)
        {
            _httpClient = httpClientFactory.CreateClient();
            //_logger = logger;
            _configuration = configuration;
        }

        [HttpPost("get-token")]
        public async Task<IActionResult> GetToken()
        {
            // Get values from appsettings.json
            var baseUrl = _configuration["ApiSetting:BaseUrl"];
            var tokenEndpoint = _configuration["ApiSetting:TokenEndpoint"];
            var tokenUrl = $"{baseUrl}{tokenEndpoint}";

            var requestData = new Dictionary<string, string>
            {
                { "client_id", "integration-client" },
                { "client_secret", "secret" },
                { "grant_type", "password" },
                { "username", "admin" },
                //{ "password", "nimda" },
                { "password", "Loyalty!@#234" },
                { "scope", "message.read" }
            };

            var response = await _httpClient.PostAsync(tokenUrl, new FormUrlEncodedContent(requestData));

            if (response.IsSuccessStatusCode)
            {
                var tokenResponse = await response.Content.ReadFromJsonAsync<TokenResponse>();
                return Ok(new { access_token = tokenResponse.AccessToken });
            }
            else
            {
                var errorMessage = await response.Content.ReadAsStringAsync();
                return StatusCode((int)response.StatusCode, $"Error: {errorMessage}");
            }
        }
    }
}
