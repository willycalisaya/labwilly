using labwilly.Data;
using labwilly.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace labwilly.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductsController : ControllerBase
    {
        private readonly AppDbContext _context;

        public ProductsController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var data = await _context.Products.ToListAsync();
            return Ok(data);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var product = await _context.Products.FindAsync(id);
            if (product == null) return NotFound();
            return Ok(product);
        }

        [HttpPost]
        public async Task<IActionResult> Create(Product model)
        {
            _context.Products.Add(model);
            await _context.SaveChangesAsync();
            return Ok("Creado");
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, Product model)
        {
            var p = await _context.Products.FindAsync(id);
            if (p == null) return NotFound();

            p.Name = model.Name;
            p.Price = model.Price;

            await _context.SaveChangesAsync();
            return Ok("Actualizado");
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var p = await _context.Products.FindAsync(id);
            if (p == null) return NotFound();

            p.IsDeleted = true;
            await _context.SaveChangesAsync();
            return Ok("Eliminado lógicamente");
        }
    }
}
