using NewMemToMysql.Model;
using System.Text;
using System.Text.Json;

namespace NewMemToMysql.Data
{
    public class ContactRepo : IContactRepo
    {
        private readonly HttpClient _httpClient;
        private readonly IConfiguration _configuration;

        public ContactRepo(HttpClient httpClient, IConfiguration configuration)
        {
            _httpClient = httpClient;
            _configuration = configuration;
        }
        public async Task<bool> UpsertContactAsync(Contact contact, string token)
        {
            var baseUrl = _configuration["ApiSetting:BaseUrl"];
            var contactsEndpoint = _configuration["ApiSetting:ContactsEndpoint"];
            var apiUrl = $"{baseUrl}{contactsEndpoint}";

            var contactsList = new List<Contact> { contact };
            var jsonContent = JsonSerializer.Serialize(contactsList);

            var content = new StringContent(jsonContent, Encoding.UTF8, "application/json");

            _httpClient.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);

            var response = await _httpClient.PostAsync(apiUrl, content);

            if (!response.IsSuccessStatusCode)
            {
                var errorContent = await response.Content.ReadAsStringAsync();
                throw new Exception($"Failed to upsert contact. Status: {response.StatusCode}. Error: {errorContent}");
            }

            return response.IsSuccessStatusCode;
        }
    }
}
