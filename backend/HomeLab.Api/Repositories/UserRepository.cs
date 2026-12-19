using Dapper;
using HomeLab.Api.Data;
using HomeLab.Api.Models;

namespace HomeLab.Api.Repositories;

public interface IUserRepository
{
    Task<User?> GetByEmailAsync(string email);
    Task<User?> GetByIdAsync(int id);
    Task<IEnumerable<User>> GetAllAsync(string? role);
    Task<int> InsertAsync(User user);
    Task UpdateAsync(User user);
    Task<bool> EmailExistsAsync(string email);
}

/// <summary>All SQL for the users table lives here, and only here.</summary>
public class UserRepository : IUserRepository
{
    private const string Columns =
        "id, full_name, email, password_hash, role, is_active, on_duty, created_at";

    private readonly IDbConnectionFactory _factory;

    public UserRepository(IDbConnectionFactory factory)
    {
        _factory = factory;
    }

    public async Task<User?> GetByEmailAsync(string email)
    {
        using var connection = _factory.CreateConnection();
        return await connection.QuerySingleOrDefaultAsync<User>(
            $"SELECT {Columns} FROM users WHERE email = @Email",
            new { Email = email });
    }

    public async Task<User?> GetByIdAsync(int id)
    {
        using var connection = _factory.CreateConnection();
        return await connection.QuerySingleOrDefaultAsync<User>(
            $"SELECT {Columns} FROM users WHERE id = @Id",
            new { Id = id });
    }

    public async Task<IEnumerable<User>> GetAllAsync(string? role)
    {
        using var connection = _factory.CreateConnection();
        return await connection.QueryAsync<User>(
            $"SELECT {Columns} FROM users WHERE (@Role IS NULL OR role = @Role) ORDER BY full_name",
            new { Role = role });
    }

    public async Task<int> InsertAsync(User user)
    {
        const string sql = @"
            INSERT INTO users (full_name, email, password_hash, role, is_active)
            VALUES (@FullName, @Email, @PasswordHash, @Role, @IsActive);
            SELECT CAST(LAST_INSERT_ID() AS SIGNED);";

        using var connection = _factory.CreateConnection();
        return await connection.QuerySingleAsync<int>(sql, user);
    }

    public async Task UpdateAsync(User user)
    {
        const string sql = @"
            UPDATE users
            SET full_name = @FullName, role = @Role, is_active = @IsActive
            WHERE id = @Id";

        using var connection = _factory.CreateConnection();
        await connection.ExecuteAsync(sql, user);
    }

    public async Task<bool> EmailExistsAsync(string email)
    {
        using var connection = _factory.CreateConnection();
        var count = await connection.QuerySingleAsync<int>(
            "SELECT COUNT(1) FROM users WHERE email = @Email",
            new { Email = email });
        return count > 0;
    }
}
