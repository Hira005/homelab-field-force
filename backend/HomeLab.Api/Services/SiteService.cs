using HomeLab.Api.Dtos;
using HomeLab.Api.Models;
using HomeLab.Api.Repositories;
using MySqlConnector;

namespace HomeLab.Api.Services;

public interface ISiteService
{
    Task<IEnumerable<SiteDto>> GetAllAsync(int? customerId);
    Task<SiteDto> GetAsync(int id);
    Task<SiteDto> CreateAsync(SiteRequest request);
    Task<SiteDto> UpdateAsync(int id, SiteRequest request);
    Task DeleteAsync(int id);
}

public class SiteService : ISiteService
{
    private readonly ISiteRepository _sites;
    private readonly ICustomerRepository _customers;

    public SiteService(ISiteRepository sites, ICustomerRepository customers)
    {
        _sites = sites;
        _customers = customers;
    }

    public async Task<IEnumerable<SiteDto>> GetAllAsync(int? customerId)
    {
        var sites = await _sites.GetAllAsync(customerId);
        return sites.Select(ToDto);
    }

    public async Task<SiteDto> GetAsync(int id)
    {
        var site = await _sites.GetByIdAsync(id) ?? throw Fail.NotFound("Site");
        return ToDto(site);
    }

    public async Task<SiteDto> CreateAsync(SiteRequest request)
    {
        await EnsureCustomerExistsAsync(request.CustomerId);

        var site = new Site();
        Apply(site, request);

        var id = await _sites.InsertAsync(site);
        return await GetAsync(id);
    }

    public async Task<SiteDto> UpdateAsync(int id, SiteRequest request)
    {
        var site = await _sites.GetByIdAsync(id) ?? throw Fail.NotFound("Site");
        await EnsureCustomerExistsAsync(request.CustomerId);

        Apply(site, request);

        await _sites.UpdateAsync(site);
        return ToDto(site);
    }

    public async Task DeleteAsync(int id)
    {
        _ = await _sites.GetByIdAsync(id) ?? throw Fail.NotFound("Site");

        try
        {
            await _sites.DeleteAsync(id);
        }
        catch (MySqlException ex) when (ex.Number == 1451) // a job still points to this site
        {
            throw Fail.InUse("site");
        }
    }

    private async Task EnsureCustomerExistsAsync(int customerId)
    {
        if (await _customers.GetByIdAsync(customerId) is null)
            throw Fail.Validation("customerId", "Customer does not exist");
    }

    private static void Apply(Site site, SiteRequest request)
    {
        site.CustomerId = request.CustomerId;
        site.Address = request.Address.Trim();
        site.Latitude = request.Latitude;
        site.Longitude = request.Longitude;
        site.ContactName = Clean(request.ContactName);
        site.ContactPhone = Clean(request.ContactPhone);
    }

    private static string? Clean(string? value) =>
        string.IsNullOrWhiteSpace(value) ? null : value.Trim();

    private static SiteDto ToDto(Site site) => new()
    {
        Id = site.Id,
        CustomerId = site.CustomerId,
        Address = site.Address,
        Latitude = site.Latitude,
        Longitude = site.Longitude,
        ContactName = site.ContactName,
        ContactPhone = site.ContactPhone
    };
}
