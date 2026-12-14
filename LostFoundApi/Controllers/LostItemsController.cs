
using Microsoft.AspNetCore.Mvc;
using LostFoundApi.Models;

namespace LostFoundApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class LostItemsController : ControllerBase
    {
        // Список 
        private static readonly List<LostItem> items = new List<LostItem>
        {
            new LostItem { Id = 1, Name = "Ключи", Place = "Аудитория 205" },
            new LostItem { Id = 2, Name = "Флешка", Place = "Библиотека" },
            new LostItem { Id = 3, Name = "Наушники", Place = "Столовая" },
            new LostItem { Id = 4, Name = "Студенческий билет", Place = "Холл" }
        };

        [HttpGet]
        public IActionResult GetAll()
        {
            return Ok(items);
        }

        [HttpPost]
        public IActionResult Add([FromBody] LostItem item)
        {
            item.Id = items.Count == 0 ? 1 : items.Max(x => x.Id) + 1;

            items.Add(item);

            return StatusCode(201, item);
        }

        [HttpGet("{id:int}")]
        public IActionResult GetById(int id)
        {
            LostItem? item = items.FirstOrDefault(x => x.Id == id);

            if (item == null)
            {
                return NotFound();
            }

            return Ok(item);
        }

        [HttpDelete("{id:int}")]
        public IActionResult Delete(int id)
        {
            LostItem? item = items.FirstOrDefault(x => x.Id == id);

            if (item == null)
            {
                return NotFound();
            }

            items.Remove(item);

            return NoContent();
        }

        [HttpGet("search")]
        public IActionResult Search([FromQuery] string place)
        {
            var result = items
                .Where(x => x.Place.Contains(place, StringComparison.OrdinalIgnoreCase))
                .ToList();

            return Ok(result);
        }
    }
}
