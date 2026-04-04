using CharitableApi_Simple.DTOs.Request;
using CharitableApi_Simple.MappingProfile;
using CharitableApi_Simple.Models;
using CharitableApi_Simple.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace CharitableApi_Simple.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MonthlyRecordsController(IAllService<MonthlyRecord> monthlyRecordService) : ControllerBase
    {
        private readonly IAllService<MonthlyRecord> monthlyRecordService = monthlyRecordService;

        [HttpGet]
        public async Task<IActionResult> GetAllAsync()
        {
            var monthlyRecords = await monthlyRecordService.GetAll();

            var monthlyRecordsDto = monthlyRecords.Select(MonthlyRecordMapping.MapToDto).ToList();

            return Ok(monthlyRecordsDto);
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetByIdAsync(int id)
        {
            var monthlyRecord = await monthlyRecordService.GetById(id);

            if (monthlyRecord is null)
                return NotFound();

            var monthlyRecordDto = MonthlyRecordMapping.MapToDto(monthlyRecord);

            return Ok(monthlyRecordDto);
        }

        [HttpPost]
        public async Task<IActionResult> Create(MonthlyRecordRequest monthlyRecordRequest)
        {
            var monthlyRecord = MonthlyRecordMapping.MapToEntity(monthlyRecordRequest);

            await monthlyRecordService.Add(monthlyRecord);

            return Ok(monthlyRecordRequest);
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> UpdateAsync(int id, [FromForm] MonthlyRecordRequest monthlyRecordRequest)
        {
            var result = MonthlyRecordMapping.MapToEntity(monthlyRecordRequest);
            result.Id = id;

            monthlyRecordService.Update(result);

            return Ok(monthlyRecordRequest);
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> DeleteAsync(int id)
        {
            var monthlyRecord = await monthlyRecordService.GetById(id);

            if (monthlyRecord is null)
                return NotFound();

            monthlyRecordService.Delete(monthlyRecord);

            return Ok(MonthlyRecordMapping.MapToDto(monthlyRecord));
        }
    }
}
