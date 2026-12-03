using EmergencyAlertAPI.DTOs;
using EmergencyAlertAPI.DTOs.User;
using EmergencyAlertAPI.Models;
using EmergencyAlertAPI.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EmergencyAlertAPI.Controllers;

[Route("api/[controller]")]
[ApiController]
public class AuthController : ControllerBase
{
    private readonly EmergencyAlertContext _context;
    private readonly PasswordService _passwordService;
    private readonly JwtTokenService _jwtTokenService;
    
    public AuthController(
        EmergencyAlertContext context,
        PasswordService passwordService,
        JwtTokenService jwtTokenService)
    {
        _context = context;
        _passwordService = passwordService;
        _jwtTokenService = jwtTokenService;
    }

    [HttpPost("register")]
    public async Task<ActionResult<UserResponseDto>> Register(RegisterUserDto request)
    {
        var email = request.Email.Trim().ToLowerInvariant();
        
        var existingUser = await _context.Users.AnyAsync(u => u.Email == email);
        if (existingUser)
        {
            return Conflict("An account with this email already exists");
        }

        var user = new User
        {
            Name = request.Name.Trim(),
            Email = email
        };

        user.PasswordHash = _passwordService.HashPassword(
            user,
            request.Password
        );
        
        _context.Users.Add(user);
        await _context.SaveChangesAsync();
        
        var response = new UserResponseDto
        {
            Id = user.Id,
            Name = user.Name,
            Email = user.Email
        };
        return StatusCode(201, response);
    }
    
    
    [HttpPost("login")]
    public async Task<ActionResult<UserResponseDto>> Login(
        LoginUserDto request)
    {
        var email = request.Email.Trim().ToLowerInvariant();

        var user = await _context.Users
            .FirstOrDefaultAsync(u => u.Email == email);

        if (user == null)
        {
            return Unauthorized("Invalid email or password.");
        }

        var passwordIsValid = _passwordService.VerifyPassword(
            user,
            request.Password
        );

        if (!passwordIsValid)
        {
            return Unauthorized("Invalid email or password.");
        }

        var response = new UserResponseDto
        {
            Id = user.Id,
            Name = user.Name,
            Email = user.Email
        };

        return Ok(new
        {
            Token = _jwtTokenService.GenerateToken(user),
            User = response
        });
    }

}