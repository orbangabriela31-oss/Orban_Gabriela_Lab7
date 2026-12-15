using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using ShoppingListAPI.Data;
using ShoppingListAPI.Models;

namespace ShoppingListAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ShopListsController(ShoppingListContext context) : ControllerBase
{
    const string Duplicate = "Există deja o listă cu această descriere.";

    [HttpGet]
    public async Task<ActionResult<IEnumerable<ShopList>>> GetShopLists() =>
        await context.ShopList.AsNoTracking().OrderByDescending(x => x.Date).ToListAsync();

    [HttpGet("search")]
    public async Task<ActionResult<IEnumerable<ShopList>>> SearchShopLists(string text) =>
        await context.ShopList.AsNoTracking().Where(x => x.Description.Contains(text))
            .OrderByDescending(x => x.Date).ToListAsync();

    [HttpGet("{id:int}")]
    public async Task<ActionResult<ShopList>> GetShopList(int id) =>
        await context.ShopList.FindAsync(id) is ShopList list ? list : NotFound();

    [HttpPost]
    public async Task<ActionResult<ShopList>> PostShopList(ShopList list)
    {
        if (list.ID != 0) return BadRequest();
        context.ShopList.Add(list);
        if (!await SaveUniqueAsync(list)) return Conflict(Duplicate);
        return CreatedAtAction(nameof(GetShopList), new { id = list.ID }, list);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> PutShopList(int id, ShopList list)
    {
        if (id != list.ID) return BadRequest();
        var current = await context.ShopList.FindAsync(id);
        if (current == null) return NotFound();
        current.Description = list.Description;
        current.Date = list.Date;
        current.Budget = list.Budget ?? current.Budget;
        if (!await SaveUniqueAsync(current)) return Conflict(Duplicate);
        return NoContent();
    }

    async Task<bool> SaveUniqueAsync(ShopList list)
    {
        list.Description = list.Description.Trim();
        if (await context.ShopList.AnyAsync(x => x.ID != list.ID && x.Description == list.Description))
            return false;
        try
        {
            await context.SaveChangesAsync();
            return true;
        }
        // Indexul unic protejează și cererile simultane.
        catch (DbUpdateException ex) when (ex.InnerException is SqlException { Number: 2601 or 2627 })
        {
            return false;
        }
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> DeleteShopList(int id)
    {
        var list = await context.ShopList.FindAsync(id);
        if (list == null) return NotFound();
        context.ShopList.Remove(list);
        await context.SaveChangesAsync();
        return NoContent();
    }
}
