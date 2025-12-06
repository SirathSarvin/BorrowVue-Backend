using BorrowVue.Api.Data;
using BorrowVue.Api.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace BorrowVue.Api.Controllers;

[Authorize]                                            
[Route("api/[controller]")]
[ApiController]
public class ItemsController : ControllerBase
{
    private readonly AppDbContext _context;

    public ItemsController(AppDbContext context)
    {
        _context = context;
    }

    private int CurrentUserId => int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);

    // POST api/items → Add new item
    [HttpPost]
    public async Task<IActionResult> CreateItem([FromBody] CreateItemDto dto)
    {
        var item = new Item
        {
            Name = dto.Name,
            Description = dto.Description,
            PhotoUrl = dto.PhotoUrl,
            UserId = CurrentUserId
        };

        _context.Items.Add(item);
        await _context.SaveChangesAsync();

        return Ok(new { message = "Item added", itemId = item.Id });
    }

    // POST api/items/{id}/lend → Lend item to someone
    [HttpPost("{id}/lend")]
    public async Task<IActionResult> LendItem(int id, [FromBody] LendItemDto dto)
    {
        var item = await _context.Items.FirstOrDefaultAsync(i => i.Id == id && i.UserId == CurrentUserId);
        if (item == null) return NotFound("Item not found");

        var lending = new Lending
        {
            ItemId = item.Id,
            BorrowerName = dto.BorrowerName,
            BorrowerPhone = dto.BorrowerPhone
        };

        _context.Lendings.Add(lending);
        await _context.SaveChangesAsync();

        return Ok(new { message = "Lent Successfully ", lendingId = lending.Id });
    }

    // POST api/items/{id}/return → Mark as returned
    [HttpPost("{id}/return")]
    public async Task<IActionResult> ReturnItem(int id)
    {
        var lending = await _context.Lendings
            .FirstOrDefaultAsync(l => l.ItemId == id && l.IsReturned == false);

        if (lending == null) return NotFound("Already Returned or not Lent");

        lending.IsReturned = true;
        lending.ReturnDate = DateTime.UtcNow;
        await _context.SaveChangesAsync();

        return Ok(new { message = "Returned da machi! Good boy!" });
    }

    // GET api/items/my → My current lent items
    [HttpGet("my-lent-items")]
    public async Task<IActionResult> MyLentItems()
    {
        var items = await _context.Items
            .Where(i => i.UserId == CurrentUserId)
            .Include(i => i.Lendings.Where(l => !l.IsReturned))
            .Select(i => new
            {
                i.Id,
                i.Name,
                i.PhotoUrl,
                LentTo = i.Lendings.FirstOrDefault() != null
                    ? i.Lendings.First().BorrowerName
                    : null,
                LentDate = i.Lendings.FirstOrDefault() != null
                    ? i.Lendings.First().LentDate
                    : (DateTime?)null
            })
            .ToListAsync();

        return Ok(items);
    }

}

// DTOs (inner class)
public class CreateItemDto
{
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string? PhotoUrl { get; set; }
}

public class LendItemDto
{
    public string BorrowerName { get; set; } = string.Empty;
    public string? BorrowerPhone { get; set; }
}