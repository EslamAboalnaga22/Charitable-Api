using Retry_CircuitBreaker_Using_Polly.Dto;

namespace Retry_CircuitBreaker_Using_Polly.Services
{
    public interface IOrderServices
    {
        Task<List<MonthlyRecordDto>?> GetProductsAsync();
        Task<MonthlyRecordDto?> GetProductByIdAsync(int id);
        Task CreateProductAsync(CreateMonthlyRecordDto request);
        Task UpdateProductAsync(int id, CreateMonthlyRecordDto request);
        Task DeleteProductAsync(int id);

    }
}
