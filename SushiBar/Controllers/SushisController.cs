using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SushiBarAPI.Data;
using SushiBarAPI.Models;


namespace SushiBarAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SushisController(AppDbContext context) : ControllerBase
    {
        private readonly AppDbContext _context = context;

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Sushi>>> GetSushis()
        {
            return await _context.Sushis.ToListAsync();
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Sushi>> GetSushi(int id)
        {
            var sushi = await _context.Sushis.FindAsync(id);
            if (sushi == null)
                return NotFound();

            return sushi;
        }

        [HttpPost]
        public async Task<ActionResult<Sushi>> CreateSushi(Sushi sushi)
        {
            _context.Sushis.Add(sushi);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetSushi), new { id = sushi.Id }, sushi);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateSushi(int id, Sushi sushi)
        {
            if (id != sushi.Id)
                return BadRequest();

            _context.Entry(sushi).State = EntityState.Modified;
            await _context.SaveChangesAsync();
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteSushi(int id)
        {
            var sushi = await _context.Sushis.FindAsync(id);
            if (sushi == null)
                return NotFound();

            _context.Sushis.Remove(sushi);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}
