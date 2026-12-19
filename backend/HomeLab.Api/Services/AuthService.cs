using HomeLab.Api.Dtos;
using HomeLab.Api.Middleware;
using HomeLab.Api.Repositories;

namespace HomeLab.Api.Services;

public interface IAuthService
{
    Task<LoginResponse> LoginAsync(LoginRequest request);
    Task<MeResponse> GetMeAsync(int userId);
}

/// <summary>The login rules. The controller only passes data in and out.</summary>
public class AuthService : IAuthService
{
    private readonly IUserRepository _users;
    private readonly ITokenService _tokens;

    public AuthService(IUserRepository users, ITokenService tokens)
    {
        _users = users;
        _tokens = tokens;
    }

    public async Task<LoginResponse> LoginAsync(LoginRequest request)
    {
        var user = await _users.GetByEmailAsync(request.Email.Trim());

        // Same message for "no such user" and "wrong password", so nobody can guess emails.
        if (user is null || !user.IsActive || !BCrypt.Net.BCrypt.Verify(request.Password, user.PasswordHash))
            throw new AppException(401, "Invalid email or password");

        return new LoginResponse
        {
            Token = _tokens.CreateToken(user),
            User = new UserInfo { Id = user.Id, FullName = user.FullName, Role = user.Role }
        };
    }

    public async Task<MeResponse> GetMeAsync(int userId)
    {
        var user = await _users.GetByIdAsync(userId);
        if (user is null || !user.IsActive)
            throw new AppException(404, "User not found");

        return new MeResponse
        {
            Id = user.Id,
            FullName = user.FullName,
            Role = user.Role,
            OnDuty = user.OnDuty
        };
    }
}
