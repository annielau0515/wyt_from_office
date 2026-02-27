using NewMemToMysql.Helper;
using System.Text.Json.Serialization;

namespace NewMemToMysql.Model
{
    public class TokenResponse
    {

        [JsonPropertyName("access_token")]
        public string AccessToken { get; set; }

        [JsonPropertyName("refresh_token")]
        public string RefreshToken { get; set; }

        [JsonPropertyName("token_type")]
        public string TokenType { get; set; }

        [JsonPropertyName("expires_in")]
        public int ExpiresIn { get; set; }

        [JsonPropertyName("sub")]
        public string Subject { get; set; }

        [JsonPropertyName("auth")]
        public List<string> Authorities { get; set; }

        [JsonPropertyName("iss")]
        public string Issuer { get; set; }

        [JsonPropertyName("dl")]
        public string Language { get; set; }

        [JsonPropertyName("co")]
        public string Company { get; set; }

        [JsonPropertyName("aud")]
        [JsonConverter(typeof(FlexibleAudienceConverter))]
        public object Audience { get; set; }

        [JsonPropertyName("nbf")]
        [JsonConverter(typeof(UnixTimestampConverter))]
        public DateTimeOffset NotBefore { get; set; }

        [JsonPropertyName("scope")]
        public List<string> Scope { get; set; }

        [JsonPropertyName("name")]
        public string Name { get; set; }

        [JsonPropertyName("exp")]
        [JsonConverter(typeof(UnixTimestampConverter))]
        public DateTimeOffset Expiration { get; set; }

        [JsonPropertyName("tp")]
        public string Type { get; set; }

        [JsonPropertyName("iat")]
        [JsonConverter(typeof(UnixTimestampConverter))]
        public DateTimeOffset IssuedAt { get; set; }

        [JsonPropertyName("jti")]
        public string JwtId { get; set; }
    }
}
