using GETTER.Web.Components;

namespace GETTER.Web.Clients;

public sealed class WarehousesApiClient
{
    private readonly HttpClient _httpClient;

    public WarehousesApiClient(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<IReadOnlyList<WarehouseDto>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        IReadOnlyList<WarehouseDto>? warehouses =
            await _httpClient.GetFromJsonAsync<IReadOnlyList<WarehouseDto>>
            ("api/warehouses", cancellationToken);

        return warehouses ?? [];
    }
    public async Task<WarehouseDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        WarehouseDto? warehouse =
            await _httpClient.GetFromJsonAsync<WarehouseDto>("api/warehouses/"+id, cancellationToken);

        return warehouse;
    }

    public async Task<HttpResponseMessage> AddWarehouseAsync(AddWarehouseModel dto, CancellationToken cancellationToken = default)
    {
        HttpResponseMessage message = await _httpClient.PostAsJsonAsync("api/warehouses", dto, cancellationToken);
        return message;
    }

    public async Task<HttpResponseMessage> EditWarehouseAsync(AddWarehouseModel dto, Guid id, CancellationToken cancellationToken = default)
    {
        HttpResponseMessage message = await _httpClient.PutAsJsonAsync("api/warehouses/"+id, dto, cancellationToken);
        return message;
    }
    public async Task<HttpResponseMessage> DeleteWarehouseAsync(Guid id, CancellationToken cancellationToken = default)
    {
        HttpResponseMessage message = await _httpClient.DeleteAsync("api/warehouses/"+id, cancellationToken);
        return message;
    }
}
