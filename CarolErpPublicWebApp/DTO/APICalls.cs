using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;

namespace CarolErpPublicWebApp.DTO
{
    public class APICalls
    {
        // Reusable HttpClient to prevent socket exhaustion
        private static readonly HttpClient _httpClient = new HttpClient();

        public static async Task<string> GetApiAsync(string apiUrl, string token = null)
        {
            var request = new HttpRequestMessage(HttpMethod.Get, apiUrl);

            if (!string.IsNullOrWhiteSpace(token))
            {
                request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
            }

            try
            {
                var response = await _httpClient.SendAsync(request);
                return await response.Content.ReadAsStringAsync();
            }
            catch (HttpRequestException ex)
            {
                return ex.Message;
            }
        }

        public static async Task<string> PostApiAsync(string apiUrl, string jsonData, string token = null)
        {
            var request = new HttpRequestMessage(HttpMethod.Post, apiUrl);

            if (!string.IsNullOrWhiteSpace(token))
            {
                request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
            }

            request.Content = new StringContent(jsonData, Encoding.UTF8, "application/json");

            try
            {
                var response = await _httpClient.SendAsync(request);

                // Read the response content regardless of success or failure status code
                return await response.Content.ReadAsStringAsync();
            }
            catch (HttpRequestException ex)
            {
                return ex.Message;
            }
        }
    }
}