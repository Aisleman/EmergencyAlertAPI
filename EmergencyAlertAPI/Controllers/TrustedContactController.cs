
using System.Security.Claims;
using EmergencyAlertAPI.DTOs.TrustedContact;
using EmergencyAlertAPI.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EmergencyAlertAPI.Controllers;

[ApiController]
[Authorize]
[Route("api/[controller]")]
public class TrustedContactController : ControllerBase
{
    private readonly EmergencyAlertContext _context;

    public TrustedContactController(EmergencyAlertContext context)
    {
        _context = context;
    }

    private int? GetCurrentUserId()
    {
        var claim = User.FindFirstValue(ClaimTypes.NameIdentifier);
        return int.TryParse(claim, out var id) ? id : null;
    }

    private static TrustedContactResponseDto ToDto(TrustedContact contact)
    {
        return new TrustedContactResponseDto
        {
            Id = contact.Id,
            Name = contact.Name,
            PhoneNumber = contact.PhoneNumber,
            Email = contact.Email
        };
    }

    // GET: api/TrustedContact
    [HttpGet]
    public async Task<ActionResult<IEnumerable<TrustedContactResponseDto>>> GetContacts()
    {
        var userId = GetCurrentUserId();
        if (userId == null) return Unauthorized();

        var contacts = await _context.TrustedContacts
            .AsNoTracking()
            .Where(c => c.UserId == userId.Value)
            .OrderBy(c => c.Name)
            .ToListAsync();

        return Ok(contacts.Select(ToDto));
    }

    // GET: api/TrustedContact/5
    [HttpGet("{id:int}")]
    public async Task<ActionResult<TrustedContactResponseDto>> GetContact(int id)
    {
        var userId = GetCurrentUserId();
        if (userId == null) return Unauthorized();

        var contact = await _context.TrustedContacts
            .AsNoTracking()
            .FirstOrDefaultAsync(c =>
                c.Id == id && c.UserId == userId.Value);

        if (contact == null) return NotFound();

        return Ok(ToDto(contact));
    }

    // POST: api/TrustedContact
    [HttpPost]
    public async Task<ActionResult<TrustedContactResponseDto>> CreateContact(
        TrustedContactCreateDto request)
    {
        var userId = GetCurrentUserId();
        if (userId == null) return Unauthorized();

        var contact = new TrustedContact
        {
            UserId = userId.Value,
            Name = request.Name.Trim(),
            PhoneNumber = request.PhoneNumber.Trim(),
            Email = request.Email?.Trim()
        };

        _context.TrustedContacts.Add(contact);
        await _context.SaveChangesAsync();

        return CreatedAtAction(
            nameof(GetContact),
            new { id = contact.Id },
            ToDto(contact));
    }

    // PUT: api/TrustedContact/5
    [HttpPut("{id:int}")]
    public async Task<IActionResult> UpdateContact(
        int id,
        TrustedContactUpdateDto request)
    {
        var userId = GetCurrentUserId();
        if (userId == null) return Unauthorized();

        var contact = await _context.TrustedContacts
            .FirstOrDefaultAsync(c =>
                c.Id == id && c.UserId == userId.Value);

        if (contact == null) return NotFound();

        contact.Name = request.Name.Trim();
        contact.PhoneNumber = request.PhoneNumber.Trim();
        contact.Email = request.Email?.Trim();

        await _context.SaveChangesAsync();

        return NoContent();
    }

    // DELETE: api/TrustedContact/5
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> DeleteContact(int id)
    {
        var userId = GetCurrentUserId();
        if (userId == null) return Unauthorized();

        var contact = await _context.TrustedContacts
            .FirstOrDefaultAsync(c =>
                c.Id == id && c.UserId == userId.Value);

        if (contact == null) return NotFound();

        var hasLogs = await _context.NotificationLogs
            .AnyAsync(n => n.TrustedContactId == id);

        if (hasLogs)
        {
            return Conflict(
                "This contact has notification history and cannot be deleted.");
        }

        _context.TrustedContacts.Remove(contact);
        await _context.SaveChangesAsync();

        return NoContent();
    }
}
