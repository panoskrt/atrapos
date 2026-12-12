using Npgsql;
using RoutePoiManager.Infrastructure.Persistence;

namespace RoutePoiManager.UnitTests;

public sealed class DatabaseUrlTests
{
    [Fact]
    public void Converts_a_full_url()
    {
        var b = Parse("postgres://routepoi:s3cret@db.example.com:6543/routepoi");

        Assert.Equal("db.example.com", b.Host);
        Assert.Equal(6543, b.Port);
        Assert.Equal("routepoi", b.Database);
        Assert.Equal("routepoi", b.Username);
        Assert.Equal("s3cret", b.Password);
    }

    [Fact]
    public void Defaults_the_port_and_accepts_the_postgresql_scheme()
    {
        var b = Parse("postgresql://user:pw@host/db");

        Assert.Equal(5432, b.Port);
        Assert.Equal("db", b.Database);
    }

    [Fact]
    public void Decodes_escaped_credentials()
    {
        var b = Parse("postgres://us%40er:p%3Aw%2Fd%40x@host/db");

        Assert.Equal("us@er", b.Username);
        Assert.Equal("p:w/d@x", b.Password);
    }

    [Theory]
    [InlineData("require", SslMode.Require)]
    [InlineData("verify-full", SslMode.VerifyFull)]
    [InlineData("disable", SslMode.Disable)]
    public void Maps_sslmode(string value, SslMode expected) =>
        Assert.Equal(expected, Parse($"postgres://u:p@host/db?sslmode={value}").SslMode);

    [Theory]
    [InlineData("not a url")]
    [InlineData("mysql://u:p@host/db")]
    [InlineData("postgres://u:p@host")]
    [InlineData("postgres://u:p@host/db?sslmode=sometimes")]
    public void Rejects_invalid_urls_without_echoing_the_password(string url)
    {
        var ex = Assert.Throws<InvalidOperationException>(() => DatabaseUrl.ToConnectionString(url));
        Assert.DoesNotContain(":p@", ex.Message, StringComparison.Ordinal);
    }

    private static NpgsqlConnectionStringBuilder Parse(string url) => new(DatabaseUrl.ToConnectionString(url));
}
