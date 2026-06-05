using financeTracker.Api.Data;
using financeTracker.Api.Models;
using FinanceTracker.Api.DTOs;
using Microsoft.EntityFrameworkCore;

namespace financeTracker.Api.Services;

public class AuthService{

    private readonly AppDbContext _context;
    public AuthService(AppDbContext dbContext){
        _context = dbContext;
    }
    public async Task<AuthResponseDto> RegisterAsync(RegisterDtO dto)
    {
        var existingUser = await _context.Users.FirstOrDefaultAsync(u => u.Email == dto.Email);
        if(existingUser != null) throw new Exception("Email already exists");
        var passwordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password);
        var user = new User
        {
            Email = dto.Email,
            PasswordHash = passwordHash,
            CreatedAt = DateTime.UtcNow
        };
        await _context.Users.AddAsync(user);
        await _context.SaveChangesAsync();
        return new AuthResponseDto { Token = "" };
    }
}   
