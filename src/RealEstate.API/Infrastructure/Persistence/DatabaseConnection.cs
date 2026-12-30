using Npgsql;

namespace RealEstate.API.Infrastructure.Persistence;

/// <summary>
/// Resuelve la cadena de conexión a PostgreSQL desde <c>DATABASE_URL</c>
/// (formato postgres:// o postgresql://) o desde <c>ConnectionStrings:Postgres</c>.
/// </summary>
public static class DatabaseConnection
{
    public static string Resolve(IConfiguration configuration)
    {
        var databaseUrl = configuration["DATABASE_URL"];
        if (!string.IsNullOrWhiteSpace(databaseUrl))
        {
            return FromPostgresUrl(databaseUrl);
        }

        var connectionString = configuration.GetConnectionString("Postgres");
        if (!string.IsNullOrWhiteSpace(connectionString))
        {
            return connectionString;
        }

        throw new InvalidOperationException(
            "No hay base de datos configurada: definí DATABASE_URL o ConnectionStrings:Postgres.");
    }

    public static string FromPostgresUrl(string url)
    {
        if (!Uri.TryCreate(url, UriKind.Absolute, out var uri)
            || (uri.Scheme != "postgres" && uri.Scheme != "postgresql"))
        {
            throw new InvalidOperationException("DATABASE_URL debe ser una URL postgres:// o postgresql:// válida.");
        }

        var database = uri.AbsolutePath.Trim('/');
        if (string.IsNullOrWhiteSpace(uri.Host) || string.IsNullOrWhiteSpace(database))
        {
            throw new InvalidOperationException("DATABASE_URL debe incluir host y nombre de base de datos.");
        }

        var userInfo = uri.UserInfo.Split(':', 2);
        var builder = new NpgsqlConnectionStringBuilder
        {
            Host = uri.Host,
            Port = uri.Port > 0 ? uri.Port : 5432,
            Database = database,
            Username = Uri.UnescapeDataString(userInfo[0]),
            Password = userInfo.Length > 1 ? Uri.UnescapeDataString(userInfo[1]) : string.Empty,
        };

        foreach (var parameter in uri.Query.TrimStart('?').Split('&', StringSplitOptions.RemoveEmptyEntries))
        {
            var pair = parameter.Split('=', 2);
            if (pair.Length != 2)
            {
                continue;
            }

            var key = pair[0].ToLowerInvariant();
            var value = Uri.UnescapeDataString(pair[1]);

            switch (key)
            {
                case "sslmode" when ParseSslMode(value) is { } sslMode:
                    builder.SslMode = sslMode;
                    break;
                case "channel_binding" when value.Equals("require", StringComparison.OrdinalIgnoreCase):
                    builder.ChannelBinding = ChannelBinding.Require;
                    break;
            }
        }

        return builder.ConnectionString;
    }

    private static SslMode? ParseSslMode(string value) => value.ToLowerInvariant() switch
    {
        "disable" => SslMode.Disable,
        "allow" => SslMode.Allow,
        "prefer" => SslMode.Prefer,
        "require" => SslMode.Require,
        "verify-ca" => SslMode.VerifyCA,
        "verify-full" => SslMode.VerifyFull,
        _ => null,
    };
}
