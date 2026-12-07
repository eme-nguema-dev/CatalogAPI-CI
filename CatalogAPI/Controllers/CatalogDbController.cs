using CatalogAPI.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CatalogAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CatalogDbController : ControllerBase
    {
        private readonly CatalogDbContext _context;

        public CatalogDbController(CatalogDbContext context)
        {
            _context = context;
        }

        [HttpGet("get-all")]
        public async Task<ActionResult<List<Product>>> GetAll()
            => await _context.Products.ToListAsync();

        [HttpGet("get-byid/{id}")]
        public async Task<ActionResult<Product>> GetById(int id)
        {
            var product = await _context.Products.FindAsync(id);
            if (product == null) return NotFound();
            return product;
        }

        [HttpGet("filter-byprice")]
        public async Task<ActionResult<List<Product>>> FilterByPrice(decimal price, string op)
        {
            IQueryable<Product> query = _context.Products;
            query = op switch
            {
                "sup" => query.Where(p => p.Price >= price),
                "inf" => query.Where(p => p.Price <= price),
                "eq" => query.Where(p => p.Price == price),
                _ => query
            };
            return await query.ToListAsync();
        }

        [HttpPost("create")]
        public async Task<ActionResult<Product>> CreateProduct(Product product)
        {
            _context.Products.Add(product);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(GetById), new { id = product.Id }, product);
        }

        [HttpPut("edit/{id}")]
        public async Task<IActionResult> Edit(int id, Product product)
        {
            if (id != product.Id) return BadRequest();
            if (!await _context.Products.AnyAsync(p => p.Id == id)) return NotFound();

            _context.Entry(product).State = EntityState.Modified;
            await _context.SaveChangesAsync();
            return NoContent();
        }

        [HttpDelete("delete/{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var product = await _context.Products.FindAsync(id);
            if (product == null) return NotFound();

            _context.Products.Remove(product);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}