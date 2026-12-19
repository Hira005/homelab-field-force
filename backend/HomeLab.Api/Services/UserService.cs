using HomeLab.Api.Dtos;
using HomeLab.Api.Middleware;
using HomeLab.Api.Models;
using HomeLab.Api.Repositories;

namespace HomeLab.Api.Services;

public interface IUserService
{
    Task<IEnumerable<UserDto>> GetAllAsync(string? role);
    Task<UserDto> GetAsync(int id);
    Task<UserDto> CreateAsync(CreateUserRequest request);
    Task<UserDto> UpdateAsync(int id, UpdateUserRequest request);
    Task DeactivateAsync(int id, int currentUserId);
}

public class UserService : IUserService
{
    private static readonly string[] Roles = { "planner", "field_staff", "admin" };

    private readonly IUserRepository _users;

    public UserService(IUserRepository users)
    {
        _users = users;
    }

    public async Task<IEnumerable<UserDto>> GetAllAsync(string? role)
    {
        if (role is not null && !Roles.Contains(role))
            throw Fail.Validation("role", "Role must be planner, field_staff or admin");

        var users = await _users.GetAllAsync(role);
        return users.Select(ToDto);
    }

    public async Task<UserDto> GetAsync(int id)
    {
        var user = await _users.GetByIdAsync(id) ?? throw Fail.NotFound("User");
        return ToDto(user);
    }

    public async Task<UserDto> CreateAsync(CreateUserRequest request)
    {
        var email = request.Email.Trim().ToLowerInvariant();

        if (await _users.EmailExistsAsync(email))
            throw Fail.Conflict("Email is already used", "email");

        var user = new User
        {
            FullName = request.FullName.Trim(),
            Email = email,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(request.Password, 11),
            Role = request.Role,
            IsActive = true
        };

        var id = await _users.InsertAsync(user);
        return await GetAsync(id);
    }

    public async Task<UserDto> UpdateAsync(int id, UpdateUserRequest request)
    {
        var user = await _users.GetByIdAsync(id) ?? throw Fail.NotFound("User");

        user.FullName = request.FullName.Trim();
        user.Role = request.Role;
        user.IsActive = request.IsActive;

        await _users.UpdateAsync(user);
        return ToDto(user);
    }

    /// <summary>"Delete" only switches the user off, so old jobs and reports keep their owner.</summary>
    public async Task DeactivateAsync(int id, int currentUserId)
    {
        if (id == currentUserId)
            throw new AppException(400, "You cannot deactivate your own account");

        var user = await _users.GetByIdAsync(id) ?? throw Fail.NotFound("User");

        user.IsActive = false;
        await _users.UpdateAsync(user);
    }

    private static UserDto ToDto(User user) => new()
    {
        Id = user.Id,
        FullName = user.FullName,
        Email = user.Email,
        Role = user.Role,
        IsActive = user.IsActive
    };
}
