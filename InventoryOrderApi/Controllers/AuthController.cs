using InventoryOrderApi.Data;
using InventoryOrderApi.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace InventoryOrderApi.Controllers;

public record LoginRequest(string Username, string Password);

[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    private readonly AppDbContext _db;
    private readonly TokenService _tokens;

    public AuthController(AppDbContext db, TokenService tokens)
    {
        _db = db;
        _tokens = tokens;
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login(LoginRequest req)
    {
        var user = await _db.Users.FirstOrDefaultAsync(u => u.Username == req.Username);
        if (user is null || !BCrypt.Net.BCrypt.Verify(req.Password, user.PasswordHash))
            return Unauthorized(new { message = "Invalid username or password" });

        return Ok(new { token = _tokens.Create(user), username = user.Username, role = user.Role });
    }

    // token sariya work aaguthaa-nu test panna mattum
    [HttpGet("me")]
    [Authorize]
    public IActionResult Me() => Ok(new
    {
        username = User.Identity?.Name,
        role = User.IsInRole("Admin") ? "Admin" : "Staff"
    });
}