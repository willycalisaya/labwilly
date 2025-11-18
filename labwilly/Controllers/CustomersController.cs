using labwilly.Data;
using labwilly.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace labwilly.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CustomersController : ControllerBase
    {
        private readonly AppDbContext _context;

        public CustomersController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var data = await _context.Customers.ToListAsync();
            return Ok(data);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var c = await _context.Customers.FindAsync(id);
            if (c == null) return NotFound();
            return Ok(c);
        }

        [HttpPost]
        public async Task<IActionResult> Create(Customer model)
        {
            _context.Customers.Add(model);
            await _context.SaveChangesAsync();
            return Ok("Creado");
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, Customer model)
        {
            var c = await _context.Customers.FindAsync(id);
            if (c == null) return NotFound();

            c.FirstName = model.FirstName;
            c.LastName = model.LastName;
            c.DocumentNumber = model.DocumentNumber;

            await _context.SaveChangesAsync();
            return Ok("Actualizado");
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var c = await _context.Customers.FindAsync(id);
            if (c == null) return NotFound();

            c.IsDeleted = true;
            await _context.SaveChangesAsync();
            return Ok("Eliminado lógicamente");
        }
    }
}
