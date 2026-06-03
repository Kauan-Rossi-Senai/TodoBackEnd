using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TodoApi.Data;
using TodoApi.Model;

namespace TodoApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ItemsController : ControllerBase
    {
        private readonly AppDbContext _context;

        public ItemsController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> ListItems()
        {
            var items = await _context.Items.ToListAsync();
            return Ok(items);
        }
        [HttpGet("{id}")]
        public async Task<ActionResult<TodoItem>> GetItem(int id)
        {
            var item = await _context.Items.FindAsync(id);
            if (item == null)
                return NotFound("Item Não encontrado");

            return Ok(item);
        }
        [HttpPost]
        public async Task<ActionResult<TodoItem>> PostItem(TodoItem item)
        {
            if (item == null)
                return BadRequest("Erro no body do item");

            _context.Items.Add(item);
            await _context.SaveChangesAsync();
            return Ok(item);
        }
        [HttpPut("{id}")]
        public async Task<ActionResult<TodoItem>> PutItem(TodoItem item, int id)
        {
            var oldItem = await _context.Items.FindAsync(id);
            if (oldItem == null)
                return NotFound("Item não encontrado");

            oldItem.Nome = item.Nome;
            oldItem.Telefone = item.Telefone;
            oldItem.Email = item.Email;
            _context.Items.Update(oldItem);
            await _context.SaveChangesAsync();
            return Ok(oldItem);
        }
        [HttpDelete("{id}")]
        public async Task<ActionResult> DeleteItem(int id)
        {
            var item = await _context.Items.FindAsync(id);
            if (item == null)
                return NotFound("Item Não encontrado");
            _context.Items.Remove(item);
            await _context.SaveChangesAsync();
            return Ok("Item Deletado com Sucesso!");
        }
    }
}
