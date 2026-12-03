
using System.Security.Claims;
using EmergencyAlertAPI.DTOs.AlertConfiguration;
using EmergencyAlertAPI.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EmergencyAlertAPI.Controllers;

[ApiController]
[Authorize]
[Route("api/[controller]")]
public class AlertConfigurationController : ControllerBase
{
    private readonly EmergencyAlertContext _context;

    public AlertConfigurationController(EmergencyAlertContext context)
    {
        _context = context;
    }

    private int? GetCurrentUserId()
    {
        var claim = User.FindFirstValue(ClaimTypes.NameIdentifier);
        return int.TryParse(claim, out var id) ? id : null;
    }

    private static AlertConfigurationResponseDto ToDto(
        Models.AlertConfiguration config)
    {
        return new AlertConfigurationResponseDto
        {
            Id = config.Id,
            NotificationsEnabled = config.NotificationsEnabled,
            DefaultSeverity = config.DefaultSeverity
        };
    }

    // GET: api/AlertConfiguration
    [HttpGet]
    public async Task<ActionResult<AlertConfigurationResponseDto>> GetConfiguration()
    {
        var userId = GetCurrentUserId();
        if (userId == null) return Unauthorized();

        var config = await _context.AlertConfigurations
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.UserId == userId.Value);

        if (config == null) return NotFound();

        return Ok(ToDto(config));
    }

    // POST: api/AlertConfiguration
    [HttpPost]
    public async Task<ActionResult<AlertConfigurationResponseDto>> CreateConfiguration(
        AlertConfigurationCreateDto request)
    {
        var userId = GetCurrentUserId();
        if (userId == null) return Unauthorized();

        var exists = await _context.AlertConfigurations
            .AnyAsync(c => c.UserId == userId.Value);

        if (exists)
            return Conflict("You already have an alert configuration.");

        var config = new Models.AlertConfiguration
        {
            UserId = userId.Value,
            NotificationsEnabled = request.NotificationsEnabled,
            DefaultSeverity = request.DefaultSeverity
        };

        _context.AlertConfigurations.Add(config);
        await _context.SaveChangesAsync();

        return CreatedAtAction(
            nameof(GetConfiguration),
            ToDto(config));
    }

    // PUT: api/AlertConfiguration
    [HttpPut]
    public async Task<IActionResult> UpdateConfiguration(
        AlertConfigurationUpdateDto request)
    {
        var userId = GetCurrentUserId();
        if (userId == null) return Unauthorized();

        var config = await _context.AlertConfigurations
            .FirstOrDefaultAsync(c => c.UserId == userId.Value);

        if (config == null) return NotFound();

        config.NotificationsEnabled = request.NotificationsEnabled;
        config.DefaultSeverity = request.DefaultSeverity;

        await _context.SaveChangesAsync();

        return NoContent();
    }

    // DELETE: api/AlertConfiguration
    [HttpDelete]
    public async Task<IActionResult> DeleteConfiguration()
    {
        var userId = GetCurrentUserId();
        if (userId == null) return Unauthorized();

        var config = await _context.AlertConfigurations
            .FirstOrDefaultAsync(c => c.UserId == userId.Value);

        if (config == null) return NotFound();

        _context.AlertConfigurations.Remove(config);
        await _context.SaveChangesAsync();

        return NoContent();
    }
}
