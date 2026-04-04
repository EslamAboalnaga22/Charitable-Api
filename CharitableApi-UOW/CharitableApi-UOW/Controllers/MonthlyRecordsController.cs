using AutoMapper;
using CharitableApi_Simple.DTOs.Request;
using CharitableApi_Simple.DTOs.Response;
using CharitableApi_Simple.Models;
using CharitableApi_UOW.DataService.Repositories.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace CharitableApi_UOW.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MonthlyRecordsController(IUnitOfWork unitOfWork, IMapper mapper) : ControllerBase
    {
        private readonly IUnitOfWork unitOfWork = unitOfWork;
        private readonly IMapper mapper = mapper;

        [HttpGet]
        public async Task<IActionResult> GetAllAsync()
        {
            var monthlyRecords = await unitOfWork.MonthlyRecords.All();

            var monthlyRecordsDto = mapper.Map<IEnumerable<MonthlyRecordDetails>>(monthlyRecords);

            return Ok(monthlyRecordsDto);
        }

        [HttpGet("GetSumAmount")]
        public async Task<IActionResult> GetSumAmount()
        {
            var result = unitOfWork.MonthlyRecords.GetSumAmount();

            return Ok($"Sum Amount = {result}");
        }


        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetByIdAsync(int id)
        {
            var monthlyRecord = await unitOfWork.MonthlyRecords.GetById(id);

            var monthlyRecordDto = mapper.Map<MonthlyRecordDetails>(monthlyRecord);

            return Ok(monthlyRecordDto);
        }

        [HttpPost]
        public async Task<IActionResult> CreateAsync(MonthlyRecordRequest request)
        {
            var monthlyRecord = mapper.Map<MonthlyRecord>(request);

            await unitOfWork.MonthlyRecords.Add(monthlyRecord);
            await unitOfWork.CompleteAsync();

            return Ok(request);
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> UpdateAsync(int id, MonthlyRecord request)
        {
            var monthlyRecord = mapper.Map<MonthlyRecord>(request);
            monthlyRecord.Id = id;

            unitOfWork.MonthlyRecords.Update(monthlyRecord);
            await unitOfWork.CompleteAsync();

            return Ok(request);
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> DeleteAsync(int id)
        {
            var monthlyRecord = await unitOfWork.MonthlyRecords.GetById(id);

            unitOfWork.MonthlyRecords.Delete(monthlyRecord);
            await unitOfWork.CompleteAsync();

            return Ok(monthlyRecord);
        }
    }
}
