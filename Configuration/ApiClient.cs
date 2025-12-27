using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading.Tasks;
using web_api_automation.Model;

namespace web_api_automation.Configuration
{
    public static class ApiClient
    {
        private static readonly HttpClient _httpClient = new HttpClient();
        private static string _accessToken;

        //static ApiClient()
        //{
        //}

        public static async Task<string> GetAccessToken()
        {
            var tokenEndpoint = ConfigHelp.GetAuthConfig("TokenEndpoint");

            var requestContent = new FormUrlEncodedContent(new[]
            {
                new KeyValuePair<string, string>("client_id", ConfigHelp.GetAuthConfig("ClientId")),
                new KeyValuePair<string, string>("client_secret", ConfigHelp.GetAuthConfig("ClientSecret")),
                new KeyValuePair<string, string>("scope", ConfigHelp.GetAuthConfig("Scope")),
                new KeyValuePair<string, string>("grant_type", ConfigHelp.GetAuthConfig("GrantType"))
            });


            var request = new HttpRequestMessage(HttpMethod.Post, tokenEndpoint)
            {
                Content = requestContent
            };

            request.Headers.Add("Accept", "application/json");

            //var response = await _httpClient.PostAsync(tokenEndpoint, requestContent);
            var response = await _httpClient.SendAsync(request);

            var responseContent = await response.Content.ReadAsStringAsync();

            response.EnsureSuccessStatusCode();

            var tokenResponse = JsonSerializer.Deserialize<TokenResponse>(responseContent);

            if (tokenResponse != null && !string.IsNullOrEmpty(tokenResponse.AccessToken))
            {
                _accessToken = tokenResponse.AccessToken;
                return _accessToken;
            }

            throw new Exception("Failed to retrieve access token.");
        }


        public static async Task<HttpResponseMessage> GetAsync(string url)
        {
            EnsureAccessToken();
            _httpClient.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", _accessToken);
            return await _httpClient.GetAsync(url);
        }

        public static async Task<HttpResponseMessage> PostAsync<T>(string url, T data)
        {
            EnsureAccessToken();
            var content = new StringContent(JsonSerializer.Serialize(data), Encoding.UTF8, "application/json");
            _httpClient.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", _accessToken);
            return await _httpClient.PostAsync(url, content);
        }

        public static async Task<HttpResponseMessage> PutAsync<T>(string url, T data)
        {
            EnsureAccessToken();
            var content = new StringContent(JsonSerializer.Serialize(data), Encoding.UTF8, "application/json");
            _httpClient.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", _accessToken);
            return await _httpClient.PutAsync(url, content);
        }

        public static async Task<HttpResponseMessage> DeleteAsync(string url)
        {
            EnsureAccessToken();
            _httpClient.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", _accessToken);
            return await _httpClient.DeleteAsync(url);
        }

        private static void EnsureAccessToken()
        {
            if (string.IsNullOrEmpty(_accessToken))
            {
                throw new InvalidOperationException("Access token is not initialized. Call GetAccessToken first.");
            }
        }

        public static async Task<(BookResponse, HttpResponseMessage)> CreateBook(dynamic book)
        {
            var endpoint = ConfigHelp.GetEndpoint("CreateBook");
            var fullUrl = $"{ConfigHelp.GetBaseUrl()}{endpoint}";

            var response = await PostAsync(fullUrl, book);
            response.EnsureSuccessStatusCode();

            var responseBody = await response.Content.ReadAsStringAsync();

            var bookResponse = JsonSerializer.Deserialize<BookResponse>(responseBody);
            return (bookResponse, response);
        }
    }
}