using System.Text.Json;
using System.Text.Json.Serialization;

namespace RealEstate.API.Tests.Api;

internal static class TestJson
{
    public static readonly JsonSerializerOptions Options = new(JsonSerializerDefaults.Web)
    {
        Converters = { new JsonStringEnumConverter(JsonNamingPolicy.CamelCase) },
    };

    public static async Task<T> ReadAsync<T>(HttpResponseMessage response)
    {
        var body = await response.Content.ReadAsStringAsync();
        var result = JsonSerializer.Deserialize<T>(body, Options);

        return result ?? throw new InvalidOperationException($"Respuesta vacía o inválida: {body}");
    }
}
