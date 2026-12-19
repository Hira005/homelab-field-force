using HomeLab.Api.Dtos;
using HomeLab.Api.Models;
using HomeLab.Api.Repositories;
using MySqlConnector;

namespace HomeLab.Api.Services;

public interface ICustomerService
{
    Task<IEnumerable<CustomerDto>> GetAllAsync(string? search);
    Task<CustomerDto> GetAsync(int id);
    Task<CustomerDto> CreateAsync(CustomerRequest request);
    Task<CustomerDto> UpdateAsync(int id, CustomerRequest request);
    Task DeleteAsync(int id);
}

public class CustomerService : ICustomerService
{
    private readonly ICustomerRepository _customers;

    public CustomerService(ICustomerRepository customers)
    {
        _customers = customers;
    }

    public async Task<IEnumerable<CustomerDto>> GetAllAsync(string? search)
    {
        search = string.IsNullOrWhiteSpace(search) ? null : search.Trim();
        var customers = await _customers.GetAllAsync(search);
        return customers.Select(ToDto);
    }

    public async Task<CustomerDto> GetAsync(int id)
    {
        var customer = await _customers.GetByIdAsync(id) ?? throw Fail.NotFound("Customer");
        return ToDto(customer);
    }

    public async Task<CustomerDto> CreateAsync(CustomerRequest request)
    {
        var customer = new Customer
        {
            Name = request.Name.Trim(),
            Phone = Clean(request.Phone),
            Email = Clean(request.Email)
        };

        var id = await _customers.InsertAsync(customer);
        return await GetAsync(id);
    }

    public async Task<CustomerDto> UpdateAsync(int id, CustomerRequest request)
    {
        var customer = await _customers.GetByIdAsync(id) ?? throw Fail.NotFound("Customer");

        customer.Name = request.Name.Trim();
        customer.Phone = Clean(request.Phone);
        customer.Email = Clean(request.Email);

        await _customers.UpdateAsync(customer);
        return ToDto(customer);
    }

    public async Task DeleteAsync(int id)
    {
        _ = await _customers.GetByIdAsync(id) ?? throw Fail.NotFound("Customer");

        try
        {
            await _customers.DeleteAsync(id);
        }
        catch (MySqlException ex) when (ex.Number == 1451) // a site still points to this customer
        {
            throw Fail.InUse("customer");
        }
    }

    private static string? Clean(string? value) =>
        string.IsNullOrWhiteSpace(value) ? null : value.Trim();

    private static CustomerDto ToDto(Customer customer) => new()
    {
        Id = customer.Id,
        Name = customer.Name,
        Phone = customer.Phone,
        Email = customer.Email
    };
}
