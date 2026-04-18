using Agent_UI.Models;
using System.Net.Http;
using System.Net.Http.Json;
using static System.Net.WebRequestMethods;
namespace Agent_UI.Services
{
    public class AgencyService
    {
        private readonly HttpClient _httpClient;

        public AgencyService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<AgencyResponseDto> GetAgencyByIdAsync(int id)
        {
            // Call backend detail endpoint and return result.
            // Throws if not found so callers can fallback or show error.
            var result = await _httpClient.GetFromJsonAsync<AgencyResponseDto>($"api/agency/{id}");
            if (result == null)
                throw new InvalidOperationException($"Agency with id {id} was not returned by the API.");
            return result;
        }

        public async Task<PagedResult<AgencyResponseDto>> GetAgenciesAsync(
        int pageNumber = 1, int pageSize = 10,
        string? search = null, string? status = null)
        {
            var url = $"api/agency?pageNumber={pageNumber}&pageSize={pageSize}";

            if (!string.IsNullOrWhiteSpace(search))
                url += $"&search={Uri.EscapeDataString(search)}";

            if (!string.IsNullOrWhiteSpace(status))
                url += $"&status={Uri.EscapeDataString(status)}";

            return await _httpClient.GetFromJsonAsync<PagedResult<AgencyResponseDto>>(url);
        }

        public async Task<AgencyResponseDto> CreateAgencyAsync(AgencyRequestDto agency)
        {
            var response = await _httpClient.PostAsJsonAsync("api/agency", agency);
            response.EnsureSuccessStatusCode();
            return await response.Content.ReadFromJsonAsync<AgencyResponseDto>();
        }

        public async Task UpdateAgencyAsync(int id, AgencyRequestDto agency)
        {
            var response = await _httpClient.PutAsJsonAsync($"api/agency/{id}", agency);
            response.EnsureSuccessStatusCode();
        }

        public async Task DeleteAgencyAsync(int id)
        {
            var response = await _httpClient.DeleteAsync($"api/agency/{id}");
            response.EnsureSuccessStatusCode();
        }
    }
}
