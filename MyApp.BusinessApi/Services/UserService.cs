
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using MyApp.BusinessApi.DTOs;
using MyApp.BusinessApi.Interfaces;
using MyApp.Data.Context;
using MyApp.Data.Entities;

namespace MyApp.BusinessApi.Services;

public class UserService : IUserService
{
    private readonly AppDbContext _context;
    private readonly IPasswordHasher<User> _passwordHasher;

    public UserService(
        AppDbContext context,
        IPasswordHasher<User> passwordHasher)
    {
        _context = context;
        _passwordHasher = passwordHasher;
    }

    public async Task<AuthResponseDto> RegisterAsync(RegisterDto dto)
    {
        // Check whether the username already exists
        User? existingUser = await _context.Users
            .FirstOrDefaultAsync(u => u.Username == dto.Username);

        if (existingUser != null)
        {
            return new AuthResponseDto
            {
                Success = false,
                Message = "Username already exists"
            };
        }

        // Create a new user
        User user = new User
        {
            Username = dto.Username
        };

        // Hash the password
        user.PasswordHash =
            _passwordHasher.HashPassword(user, dto.Password);

        // Save the user into the database
        _context.Users.Add(user);

        await _context.SaveChangesAsync();

        // Return success response
        return new AuthResponseDto
        {
            Success = true,
            Message = "User registered successfully"
        };
    }
}
