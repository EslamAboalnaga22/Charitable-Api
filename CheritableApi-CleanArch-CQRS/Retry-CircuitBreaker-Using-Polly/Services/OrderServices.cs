using Polly.CircuitBreaker;
using Retry_CircuitBreaker_Using_Polly.Dto;

namespace Retry_CircuitBreaker_Using_Polly.Services
{
    public class OrderServices(HttpClient httpClient) : IOrderServices
    {
        private readonly HttpClient _httpClient = httpClient;
        public async Task<List<MonthlyRecordDto>?> GetProductsAsync()
        {
            //var response = await _httpClient.GetAsync("api/MonthlyRecords");

            //Console.WriteLine($"+++Response Status Code: {response.StatusCode}");

            //response.EnsureSuccessStatusCode();

            //return await response.Content.ReadFromJsonAsync<List<MonthlyRecordDto>>();
            try
            {
                return await _httpClient.GetFromJsonAsync<List<MonthlyRecordDto>>("api/MonthlyRecords");
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.GetType().FullName);
                Console.WriteLine(ex.Message);
                throw;
            }

        }

        public async Task<MonthlyRecordDto?> GetProductByIdAsync(int id)
        {
            return await _httpClient.GetFromJsonAsync<MonthlyRecordDto?>($"api/MonthlyRecords/{id}");
        }

        public async Task CreateProductAsync(CreateMonthlyRecordDto request)
        {
            await _httpClient.PostAsJsonAsync("api/MonthlyRecords", request);
        }

        public async Task UpdateProductAsync(int id, CreateMonthlyRecordDto request)
        {
            await _httpClient.PutAsJsonAsync($"api/MonthlyRecords/{id}", request);
        }

        public async Task DeleteProductAsync(int id)
        {
            await _httpClient.DeleteAsync($"api/MonthlyRecords/{id}");
        }

    }
}
