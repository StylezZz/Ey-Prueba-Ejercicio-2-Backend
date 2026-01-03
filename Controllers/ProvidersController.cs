using BackendEjercicio2.Data;
using BackendEjercicio2.Models.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BackendEjercicio2.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProvidersController : ControllerBase
    {
        private readonly db _context;
        public ProvidersController(db context)
        {   
            _context = context;
        }

        // GET: api/providers
        [HttpGet]
        public async Task<IActionResult> GetProviders()
        {
            var providers = await _context.Providers.OrderByDescending(p => p.LastUpdated).ToListAsync();

            return Ok(providers);
        }

        // GET: api/providers/{id}
        [HttpGet("{id}")]
        public async Task<IActionResult> GetProvider(int id)
        {
            var provider = await _context.Providers.FindAsync(id);
            if(provider == null)
            {
                return NotFound();
            }

            return Ok(provider);
        }

        // POST: api/providers
        [HttpPost]
        public async Task<IActionResult> CreateProvider([FromBody]Provider provider)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            provider.LastUpdated = DateTime.UtcNow;

            _context.Providers.Add(provider);
            await _context.SaveChangesAsync();

            return CreatedAtAction(
                nameof(GetProvider),
                new { id = provider.Id },
                provider
            );
        }

        // PUT: api/providers/{id}
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdatedProvider(int id, [FromBody] Provider provider)
        {
            if (id != provider.Id)
                return BadRequest("ID mismatch");

            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var exists = await _context.Providers.AnyAsync(p => p.Id == id);
            if (!exists)
                return NotFound();

            provider.LastUpdated = DateTime.UtcNow;

            _context.Entry(provider).State = EntityState.Modified;
            await _context.SaveChangesAsync();

            return NoContent();
        }

        // DELETE: api/providers/{id}
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteProvider(int id)
        {
            var provider = await _context.Providers.FindAsync(id);
            if (provider == null)
                return NotFound();

            _context.Providers.Remove(provider);
            await _context.SaveChangesAsync();

            return NoContent();
        }

    }
}