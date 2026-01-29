using Microsoft.EntityFrameworkCore;
using MyFitnessPal.Data;
using MyFitnessPal.DTOs;
using MyFitnessPal.Models;

namespace MyFitnessPal.Services;

public class UserService : IUserService
{
    private readonly ApplicationDbContext _context;

    public UserService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<UserDto>> GetAllAsync()
    {
        return await _context.Users
            .Select(u => new UserDto(u.Id, u.Name, u.Email, u.Weight, u.Height, u.DailyCalorieGoal))
            .ToListAsync();
    }

    public async Task<UserDto?> GetByIdAsync(int id)
    {
        var user = await _context.Users.FindAsync(id);
        if (user == null) return null;
        
        return new UserDto(user.Id, user.Name, user.Email, user.Weight, user.Height, user.DailyCalorieGoal);
    }

    public async Task<UserDto> CreateAsync(CreateUserDto dto)
    {
        var user = new User
        {
            Name = dto.Name,
            Email = dto.Email,
            Weight = dto.Weight,
            Height = dto.Height,
            DailyCalorieGoal = dto.DailyCalorieGoal
        };

        _context.Users.Add(user);
        await _context.SaveChangesAsync();

        return new UserDto(user.Id, user.Name, user.Email, user.Weight, user.Height, user.DailyCalorieGoal);
    }

    public async Task<UserDto?> UpdateAsync(int id, UpdateUserDto dto)
    {
        var user = await _context.Users.FindAsync(id);
        if (user == null) return null;

        if (dto.Name != null) user.Name = dto.Name;
        if (dto.Email != null) user.Email = dto.Email;
        if (dto.Weight.HasValue) user.Weight = dto.Weight.Value;
        if (dto.Height.HasValue) user.Height = dto.Height.Value;
        if (dto.DailyCalorieGoal.HasValue) user.DailyCalorieGoal = dto.DailyCalorieGoal.Value;

        await _context.SaveChangesAsync();

        return new UserDto(user.Id, user.Name, user.Email, user.Weight, user.Height, user.DailyCalorieGoal);
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var user = await _context.Users.FindAsync(id);
        if (user == null) return false;

        _context.Users.Remove(user);
        await _context.SaveChangesAsync();
        return true;
    }
}
