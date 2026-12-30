using Microsoft.Extensions.Configuration;
using Npgsql;
using RealEstate.API.Infrastructure.Persistence;

namespace RealEstate.API.Tests.Infrastructure;

public sealed class DatabaseConnectionTests
{
    [Fact]
    public void FromPostgresUrl_parses_neon_style_url()
    {
        var connectionString = DatabaseConnection.FromPostgresUrl(
            "postgresql://user%40mail:p%40ss@ep-example-pooler.us-east-2.aws.neon.tech/neondb?sslmode=require&channel_binding=require");

        var builder = new NpgsqlConnectionStringBuilder(connectionString);
        Assert.Equal("ep-example-pooler.us-east-2.aws.neon.tech", builder.Host);
        Assert.Equal(5432, builder.Port);
        Assert.Equal("neondb", builder.Database);
        Assert.Equal("user@mail", builder.Username);
        Assert.Equal("p@ss", builder.Password);
        Assert.Equal(SslMode.Require, builder.SslMode);
        Assert.Equal(ChannelBinding.Require, builder.ChannelBinding);
    }

    [Fact]
    public void FromPostgresUrl_uses_explicit_port()
    {
        var connectionString = DatabaseConnection.FromPostgresUrl("postgres://realestate:secret@localhost:5433/realestate");

        var builder = new NpgsqlConnectionStringBuilder(connectionString);
        Assert.Equal("localhost", builder.Host);
        Assert.Equal(5433, builder.Port);
        Assert.Equal("realestate", builder.Database);
    }

    [Fact]
    public void FromPostgresUrl_rejects_other_schemes()
    {
        Assert.Throws<InvalidOperationException>(
            () => DatabaseConnection.FromPostgresUrl("mysql://user:pass@localhost/db"));
    }

    [Fact]
    public void Resolve_prefers_database_url_over_connection_string()
    {
        var configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["DATABASE_URL"] = "postgres://dbuser:dbpass@dbhost:5432/dbname",
                ["ConnectionStrings:Postgres"] = "Host=other;Database=other",
            })
            .Build();

        var connectionString = DatabaseConnection.Resolve(configuration);
        var builder = new NpgsqlConnectionStringBuilder(connectionString);

        Assert.Equal("dbhost", builder.Host);
        Assert.Equal("dbname", builder.Database);
    }

    [Fact]
    public void Resolve_fails_with_clear_message_when_nothing_is_configured()
    {
        var configuration = new ConfigurationBuilder().Build();

        var exception = Assert.Throws<InvalidOperationException>(() => DatabaseConnection.Resolve(configuration));

        Assert.Contains("DATABASE_URL", exception.Message);
    }
}
