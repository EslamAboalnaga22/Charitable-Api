using Microsoft.AspNetCore.Mvc;
using Retry_CircuitBreaker_Using_Polly.Dto;
using Retry_CircuitBreaker_Using_Polly.Services;

namespace Retry_CircuitBreaker_Using_Polly.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrdersController(IOrderServices orderServices) : Controller
    {
        private readonly IOrderServices _orderServices = orderServices;

        [HttpGet("monthly-records")]
        public async Task<IActionResult> GetMonthlyRecords()
        {
            try
            {
                var records = await _orderServices.GetProductsAsync();

                return Ok(records);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"An error occurred while retrieving monthly records: {ex.Message}");
            }
        }

        [HttpGet("monthly-record")]
        public async Task<IActionResult> GetMonthlyRecordById(int id)
        {
            try
            {
                var records = await _orderServices.GetProductByIdAsync(id);

                return Ok(records);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"An error occurred while retrieving monthly records: {ex.Message}");
            }
        }

        [HttpPost("monthly-record")]
        public async Task<IActionResult> CreateMonthlyRecord(CreateMonthlyRecordDto recordDto)
        {
            try
            {
                await _orderServices.CreateProductAsync(recordDto);

                return Ok("Created Successfully");
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"An error occurred while retrieving monthly records: {ex.Message}");
            }
        }

        [HttpPut("monthly-record/{id:int}")]
        public async Task<IActionResult> UpdateMonthlyRecord(int id, CreateMonthlyRecordDto recordDto)
        {
            try
            {
                await _orderServices.UpdateProductAsync(id, recordDto);

                return Ok("Updated Successfully");
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"An error occurred while retrieving monthly records: {ex.Message}");
            }
        }

        [HttpDelete("monthly-record/{id:int}")]
        public async Task<IActionResult> DeleteMonthlyRecord(int id)
        {
            try
            {
                await _orderServices.DeleteProductAsync(id);

                return Ok("Deleted Successfully");
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"An error occurred while retrieving monthly records: {ex.Message}");
            }
        }
    }
}
