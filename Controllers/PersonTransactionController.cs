using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MyWebAPIApp.Data;
using MyWebAPIApp.Models;

namespace MyWebAPIApp.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PersonTransactionController : ControllerBase
    {
        private readonly AppDbContext _context;

        public PersonTransactionController(AppDbContext context)
        {
            _context = context;
        }

        // 🔵 GET all transactions
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var data = await _context.PersonTransactions.ToListAsync();
            return Ok(data);
        }

        // 🟢 POST new transaction
        [HttpPost]
        public async Task<IActionResult> Create(PersonTransaction data)
        {
            data.Timestamp = DateTime.Now;
            _context.PersonTransactions.Add(data);
            await _context.SaveChangesAsync();
            return Ok(data);
        }

        // 🟡 PUT to update Buy/Sell later
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, PersonTransaction updated)
        {
            var existing = await _context.PersonTransactions.FindAsync(id);
            if (existing == null) return NotFound();

            existing.ActionType = updated.ActionType;
            existing.Coin = updated.Coin;
            existing.Amount = updated.Amount;
            existing.Timestamp = DateTime.Now;

            await _context.SaveChangesAsync();
            return Ok(existing);
        }
    }
}