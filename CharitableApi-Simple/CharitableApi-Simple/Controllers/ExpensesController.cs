using CharitableApi_Simple.Models;
using CharitableApi_Simple.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace CharitableApi_Simple.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ExpensesController(IAllService<Expense> expenseService) : ControllerBase
    {
        private readonly IAllService<Expense> expenseService = expenseService;

        [HttpGet]
        public async Task<IActionResult> GetAllAsync()
        {
            var expenses = await expenseService.GetAll();

            return Ok(expenses);
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetByIdAsync(int id)
        {
            var expense = await expenseService.GetById(id);

            if (expense is null)
                return NotFound();

            return Ok(expense);
        }

        [HttpPost]
        public async Task<IActionResult> Create(Expense expense)
        {
            await expenseService.Add(expense);

            return Ok(expense);
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> UpdateAsync(int id, [FromForm] Expense expense)
        {
            expenseService.Update(expense);

            return Ok(expense);
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> DeleteAsync(int id)
        {
            var expense = await expenseService.GetById(id);

            if (expense is null)
                return NotFound();

            expenseService.Delete(expense);

            return Ok(expense);
        }
    }
}
