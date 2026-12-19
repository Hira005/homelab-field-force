using Dapper;
using HomeLab.Api.Data;
using HomeLab.Api.Models;

namespace HomeLab.Api.Repositories;

public interface ICustomerRepository
{
    Task<IEnumerable<Customer>> GetAllAsync(string? search);
    Task<Customer?> GetByIdAsync(int id);
    Task<int> InsertAsync(Customer customer);
    Task UpdateAsync(Customer customer);
    Task DeleteAsync(int id);
}

public class CustomerRepository : ICustomerRepository
{
    private const string Columns = "id, name, phone, email, created_at";

    private readonly IDbConnectionFactory _factory;

    public CustomerRepository(IDbConnectionFactory factory)
    {
        _factory = factory;
    }

    public async Task<IEnumerable<Customer>> GetAllAsync(string? search)
    {
        using var connection = _factory.CreateConnection();
        return await connection.QueryAsync<Customer>(
            $@"SELECT {Columns} FROM customers
               WHERE (@Search IS NULL OR name LIKE @Pattern OR phone LIKE @Pattern)
               ORDER BY name",
            new { Search = search, Pattern = $"%{search}%" });
    }

    public async Task<Customer?> GetByIdAsync(int id)
    {
        using var connection = _factory.CreateConnection();
        return await connection.QuerySingleOrDefaultAsync<Customer>(
            $"SELECT {Columns} FROM customers WHERE id = @Id",
            new { Id = id });
    }

    public async Task<int> InsertAsync(Customer customer)
    {
        const string sql = @"
            INSERT INTO customers (name, phone, email)
            VALUES (@Name, @Phone, @Email);
            SELECT CAST(LAST_INSERT_ID() AS SIGNED);";

        using var connection = _factory.CreateConnection();
        return await connection.QuerySingleAsync<int>(sql, customer);
    }

    public async Task UpdateAsync(Customer customer)
    {
        using var connection = _factory.CreateConnection();
        await connection.ExecuteAsync(
            "UPDATE customers SET name = @Name, phone = @Phone, email = @Email WHERE id = @Id",
            customer);
    }

    public async Task DeleteAsync(int id)
    {
        using var connection = _factory.CreateConnection();
        await connection.ExecuteAsync("DELETE FROM customers WHERE id = @Id", new { Id = id });
    }
}
