using CharitableApi_Simple.DTOs.Request;
using CharitableApi_Simple.MappingProfile;
using CharitableApi_Simple.Models;
using CharitableApi_Simple.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace CharitableApi_Simple.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DonationsController(IAllService<Donation> donationService) : ControllerBase
    {
        private readonly IAllService<Donation> donationService = donationService;

        [HttpGet]
        public async Task<IActionResult> GetAllAsync()
        {
            var donations = await donationService.GetAll();

            return Ok(donations);
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetByIdAsync(int id)
        {
            var donation = await donationService.GetById(id);

            if (donation is null)
                return NotFound();

            return Ok(donation);
        }

        [HttpPost]
        public async Task<IActionResult> Create(Donation donation)
        {
            await donationService.Add(donation);

            return Ok(donation);
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> UpdateAsync(int id, [FromForm] Donation donation)
        {
            donationService.Update(donation);

            return Ok(donation);
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> DeleteAsync(int id)
        {
            var donation = await donationService.GetById(id);

            if (donation is null)
                return NotFound();

            donationService.Delete(donation);

            return Ok(donation);
        }
    }
}
