
using System.Security.Claims;
using EmergencyAlertAPI.DTOs.NotificationLog;
using EmergencyAlertAPI.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EmergencyAlertAPI.Controllers;

[ApiController]
[Authorize]
[Route("api/[controller]")]
public class NotificationLogController : ControllerBase
{
    private readonly EmergencyAlertContext _context;

    public NotificationLogController(EmergencyAlertContext context)
    {
        _context = context;
    }

    // GET: api/NotificationLog
    [HttpGet]
    public async Task<ActionResult<IEnumerable<NotificationLogResponseDto>>> GetLogs()
    {
        var claim = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (!int.TryParse(claim, out var userId))
            return Unauthorized();

        var logs = await _context.NotificationLogs
            .AsNoTracking()
            .Where(n => n.EmergencyAlert.UserId == userId)
            .OrderByDescending(n => n.CreatedAt)
            .Select(n => new NotificationLogResponseDto
            {
                Id = n.Id,
                EmergencyAlertId = n.EmergencyAlertId,
                TrustedContactId = n.TrustedContactId,
                ContactName = n.TrustedContact.Name,
                Status = n.Status,
                CreatedAt = n.CreatedAt
            })
            .ToListAsync();

        return Ok(logs);
    }

    // GET: api/NotificationLog/alert/5
    [HttpGet("alert/{alertId:int}")]
    public async Task<ActionResult<IEnumerable<NotificationLogResponseDto>>> GetLogsForAlert(
        int alertId)
    {
        var claim = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (!int.TryParse(claim, out var userId))
            return Unauthorized();

        var ownsAlert = await _context.EmergencyAlerts
            .AnyAsync(a => a.Id == alertId && a.UserId == userId);

        if (!ownsAlert)
            return NotFound();

        var logs = await _context.NotificationLogs
            .AsNoTracking()
            .Where(n => n.EmergencyAlertId == alertId)
            .Select(n => new NotificationLogResponseDto
            {
                Id = n.Id,
                EmergencyAlertId = n.EmergencyAlertId,
                TrustedContactId = n.TrustedContactId,
                ContactName = n.TrustedContact.Name,
                Status = n.Status,
                CreatedAt = n.CreatedAt
            })
            .ToListAsync();

        return Ok(logs);
    }
}
