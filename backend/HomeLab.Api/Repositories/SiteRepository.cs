using Dapper;
using HomeLab.Api.Data;
using HomeLab.Api.Models;

namespace HomeLab.Api.Repositories;

public interface ISiteRepository
{
    Task<IEnumerable<Site>> GetAllAsync(int? customerId);
    Task<Site?> GetByIdAsync(int id);
    Task<int> InsertAsync(Site site);
    Task UpdateAsync(Site site);
    Task DeleteAsync(int id);
}

public class SiteRepository : ISiteRepository
{
    private const string Columns =
        "id, customer_id, address, latitude, longitude, contact_name, contact_phone";

    private readonly IDbConnectionFactory _factory;

    public SiteRepository(IDbConnectionFactory factory)
    {
        _factory = factory;
    }

    public async Task<IEnumerable<Site>> GetAllAsync(int? customerId)
    {
        using var connection = _factory.CreateConnection();
        return await connection.QueryAsync<Site>(
            $@"SELECT {Columns} FROM sites
               WHERE (@CustomerId IS NULL OR customer_id = @CustomerId)
               ORDER BY address",
            new { CustomerId = customerId });
    }

    public async Task<Site?> GetByIdAsync(int id)
    {
        using var connection = _factory.CreateConnection();
        return await connection.QuerySingleOrDefaultAsync<Site>(
            $"SELECT {Columns} FROM sites WHERE id = @Id",
            new { Id = id });
    }

    public async Task<int> InsertAsync(Site site)
    {
        const string sql = @"
            INSERT INTO sites (customer_id, address, latitude, longitude, contact_name, contact_phone)
            VALUES (@CustomerId, @Address, @Latitude, @Longitude, @ContactName, @ContactPhone);
            SELECT CAST(LAST_INSERT_ID() AS SIGNED);";

        using var connection = _factory.CreateConnection();
        return await connection.QuerySingleAsync<int>(sql, site);
    }

    public async Task UpdateAsync(Site site)
    {
        const string sql = @"
            UPDATE sites
            SET customer_id = @CustomerId, address = @Address, latitude = @Latitude,
                longitude = @Longitude, contact_name = @ContactName, contact_phone = @ContactPhone
            WHERE id = @Id";

        using var connection = _factory.CreateConnection();
        await connection.ExecuteAsync(sql, site);
    }

    public async Task DeleteAsync(int id)
    {
        using var connection = _factory.CreateConnection();
        await connection.ExecuteAsync("DELETE FROM sites WHERE id = @Id", new { Id = id });
    }
}
