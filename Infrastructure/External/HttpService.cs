
using Infrastructure.Interfaces;

namespace Infrastructure.External
{
    public class HttpService : IHttpService
    {
        private readonly HttpClient _httpClient;

        public HttpService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<string> GetSvgFromApiAsync(string queryParameter, CancellationToken cancellationToken)
        {
            var apiUrl = $"https://tagdiscovery.com/api/get-initials?name={queryParameter}";

            try
            {
                var response = await _httpClient.GetAsync(apiUrl, cancellationToken);
                response.EnsureSuccessStatusCode();
                var svgData = await response.Content.ReadAsStringAsync(cancellationToken);
                if (response.Content.Headers.ContentType?.MediaType == "image/svg+xml")
                {
                    return svgData;
                }
                else
                {
                    throw new Exception("Unexpected content type. Expected SVG.");
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Failed to retrieve SVG: {ex.Message}", ex);
            }
        }
    }
}