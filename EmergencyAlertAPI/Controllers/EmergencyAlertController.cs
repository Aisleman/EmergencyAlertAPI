
using System.Security.Claims;
using EmergencyAlertAPI.DTOs.EmergencyAlert;
using EmergencyAlertAPI.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EmergencyAlertAPI.Controllers;

[ApiController]
[Authorize]
[Route("api/[controller]")]
public class EmergencyAlertsController : ControllerBase
{
    private readonly EmergencyAlertContext _context;

    public EmergencyAlertsController(EmergencyAlertContext context)
    {
        _context = context;
    }

    private int? GetCurrentUserId()
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        return int.TryParse(userId, out var id) ? id : null;
    }

    private static EmergencyAlertResponseDto ToDto(EmergencyAlert alert)
    {
        return new EmergencyAlertResponseDto
        {
            Id = alert.Id,
            Description = alert.Description,
            Severity = alert.Severity,
            Status = alert.Status,
            CreatedAt = alert.CreatedAt
        };
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<EmergencyAlertResponseDto>>> GetAlerts()
    {
        var userId = GetCurrentUserId();
        if (userId == null) return Unauthorized();

        var alerts = await _context.EmergencyAlerts
            .AsNoTracking()
            .Where(a => a.UserId == userId.Value)
            .OrderByDescending(a => a.CreatedAt)
            .ToListAsync();

        return Ok(alerts.Select(ToDto));
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<EmergencyAlertResponseDto>> GetAlert(int id)
    {
        var userId = GetCurrentUserId();
        if (userId == null) return Unauthorized();

        var alert = await _context.EmergencyAlerts
            .AsNoTracking()
            .FirstOrDefaultAsync(a => a.Id == id && a.UserId == userId.Value);

        if (alert == null) return NotFound();

        return Ok(ToDto(alert));
    }

    [HttpPost]
    public async Task<ActionResult<EmergencyAlertResponseDto>> CreateAlert(
        EmergencyAlertCreateDto request)
    {
        var userId = GetCurrentUserId();
        if (userId == null) return Unauthorized();

        var alert = new EmergencyAlert
        {
            UserId = userId.Value,
            Description = request.Description.Trim(),
            Severity = request.Severity,
            Status = "Active",
            CreatedAt = DateTime.UtcNow
        };

        _context.EmergencyAlerts.Add(alert);
        await _context.SaveChangesAsync();
        
        var configuration = await _context.AlertConfigurations
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.UserId == userId.Value);

        // Notifications are enabled by default if no configuration exists.
        if (configuration?.NotificationsEnabled != false)
        {
            var contacts = await _context.TrustedContacts
                .AsNoTracking()
                .Where(c => c.UserId == userId.Value)
                .ToListAsync();

            foreach (var contact in contacts)
            {
                var log = new NotificationLog
                {
                    EmergencyAlertId = alert.Id,
                    TrustedContactId = contact.Id,
                    Status = "Simulated",
                    CreatedAt = DateTime.UtcNow
                };

                _context.NotificationLogs.Add(log);
            }

            await _context.SaveChangesAsync();
        }
        
        
        return CreatedAtAction(
            nameof(GetAlert),
            new { id = alert.Id },
            ToDto(alert));
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> UpdateAlert(
        int id,
        EmergencyAlertUpdateDto request)
    {
        var userId = GetCurrentUserId();
        if (userId == null) return Unauthorized();

        var alert = await _context.EmergencyAlerts
            .FirstOrDefaultAsync(a => a.Id == id && a.UserId == userId.Value);

        if (alert == null) return NotFound();

        alert.Description = request.Description.Trim();
        alert.Severity = request.Severity;
        alert.Status = request.Status;

        await _context.SaveChangesAsync();

        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> DeleteAlert(int id)
    {
        var userId = GetCurrentUserId();
        if (userId == null) return Unauthorized();

        var alert = await _context.EmergencyAlerts
            .FirstOrDefaultAsync(a => a.Id == id && a.UserId == userId.Value);

        if (alert == null) return NotFound();

        _context.EmergencyAlerts.Remove(alert);
        await _context.SaveChangesAsync();

        return NoContent();
    }
}
