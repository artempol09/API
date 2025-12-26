using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Linq;

[ApiController]
[Route("api/[controller]")]
public class ItemsController : ControllerBase
{
    private static readonly List<string> _items = new List<string>
    {
        "Apple", "Banana", "Orange", "Grape", "Mango"
    };

 
    [HttpGet("{index}")]
    public IActionResult GetItemByIndex(int index)
    {     
        if (index < 0)
        {
            return BadRequest("»ндекс не может быть отрицательным");
        }

        if (index >= _items.Count)
        {
            return NotFound($"Ёлемент с индексом {index} не найден");
        }

        return Ok(_items[index]);
    }

    [HttpGet("count/{name}")]
    public IActionResult GetCountByName(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            return BadRequest("»м€ не может быть пустым");
        }

        var count = _items.Count(item => item.Equals(name, StringComparison.OrdinalIgnoreCase));
        return Ok(count);
    }

    [HttpGet]
    public IActionResult GetAll(int? sortStrategy = null)
    {
        IEnumerable<string> result = _items;

        if (sortStrategy.HasValue)
        {
            switch (sortStrategy.Value)
            {
                case 0:
                    break;
                case 1:
                    result = _items.OrderBy(item => item);
                    break;
                case -1:
                    result = _items.OrderByDescending(item => item);
                    break;
                default:
                    return BadRequest("Ќекорректное значение параметра sortStrategy");
            }
        }

        return Ok(result.ToList());
    }

    [HttpPost]
    public IActionResult AddItem([FromBody] string item)
    {
        if (string.IsNullOrWhiteSpace(item))
        {
            return BadRequest("Ёлемент не может быть пустым");
        }

        _items.Add(item);
        return Ok();
    }

    [HttpPut("{index}")]
    public IActionResult UpdateItem(int index, [FromBody] string newItem)
    {
        if (index < 0)
        {
            return BadRequest("»ндекс не может быть отрицательным");
        }

        if (index >= _items.Count)
        {
            return NotFound($"Ёлемент с индексом {index} не найден");
        }

        if (string.IsNullOrWhiteSpace(newItem))
        {
            return BadRequest("Ёлемент не может быть пустым");
        }

        _items[index] = newItem;
        return Ok();
    }

    [HttpDelete("{index}")]
    public IActionResult DeleteItem(int index)
    {
        if (index < 0)
        {
            return BadRequest("»ндекс не может быть отрицательным");
        }

        if (index >= _items.Count)
        {
            return NotFound($"Ёлемент с индексом {index} не найден");
        }

        _items.RemoveAt(index);
        return Ok();
    }
}