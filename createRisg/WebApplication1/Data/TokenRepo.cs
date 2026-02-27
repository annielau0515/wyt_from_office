namespace createRisg.Data
{
    public class TokenRepo : ITokenRepo
    {
        private readonly HttpClient _httpClient;
        private readonly IConfiguration _configuration;

        public TokenRepo(HttpClient httpClient, IConfiguration configuration)
        {
            _httpClient = httpClient;
            _configuration = configuration;
        }

        public async Task<string> GetToken()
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
                var tokenResponse = await response.Content.ReadFromJsonAsync<Model.TokenResponse>();
                return tokenResponse.AccessToken;
            }
            else
            {
                var errorContent = await response.Content.ReadAsStringAsync();
                throw new Exception($"Failed to retrieve token. Status: {response.StatusCode}, Error: {errorContent}");
            }
        }
    }
}
