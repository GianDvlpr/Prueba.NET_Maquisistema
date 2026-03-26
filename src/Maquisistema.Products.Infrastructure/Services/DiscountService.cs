using System.Net.Http.Json;
using Maquisistema.Products.Application.Contracts;

namespace Maquisistema.Products.Infrastructure.Services;

public class DiscountService : IDiscountService
{
    private readonly HttpClient _httpClient;

    public DiscountService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<decimal> GetDiscountByProductIdAsync(int productId, CancellationToken cancellationToken)
    {
        try
        {
            // Nota: Este es un mock real en mockapi.io o similar para el desafío. 
            // Si el servicio no responde, aplicamos la lógica por defecto de la prueba técnica.
            var response = await _httpClient.GetFromJsonAsync<DiscountResponse>(
                $"https://67e0e7a2-f67f-4b07-93fb-31711200ead0.mock.pstmn.io/discounts/{productId}",
                cancellationToken);

            return response?.Discount ?? 5;
        }
        catch (Exception)
        {
            // Fallback: Si el servicio externo falla, usamos lógica interna según el ID.
            return productId % 2 == 0 ? 10 : 5;
        }
    }

    private class DiscountResponse
    {
        public decimal Discount { get; set; }
    }
}
