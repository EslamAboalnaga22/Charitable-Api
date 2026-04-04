using CharitableApi_Simple.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace CharitableApi_Simple.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class FinalReportssController(IFinalReportService finalReportService) : ControllerBase
    {
        private readonly IFinalReportService finalReportService = finalReportService;

        [HttpGet]
        public async Task<IActionResult> GetFianlReport()
        {
            var result = finalReportService.GetAllAmount();

            return Ok(result);
        }
    }
}
