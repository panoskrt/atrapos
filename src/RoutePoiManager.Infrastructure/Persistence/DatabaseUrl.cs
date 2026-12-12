using Npgsql;

namespace RoutePoiManager.Infrastructure.Persistence;

/// <summary>Converts a <c>DATABASE_URL</c> (<c>postgres://user:password@host[:port]/database[?sslmode=require]</c>),
/// the form most hosting platforms hand out, into the key=value connection string Npgsql expects.</summary>
public static class DatabaseUrl
{
    public const string EnvironmentVariable = "DATABASE_URL";

    public static string ToConnectionString(string databaseUrl)
    {
        // The message never repeats the URL: it carries the password.
        if (!Uri.TryCreate(databaseUrl.Trim(), UriKind.Absolute, out var uri) ||
            uri.Scheme is not ("postgres" or "postgresql") ||
            string.IsNullOrEmpty(uri.Host))
            throw new InvalidOperationException(
                $"{EnvironmentVariable} must look like postgres://user:password@host:port/database.");

        var database = Uri.UnescapeDataString(uri.AbsolutePath.TrimStart('/'));
        if (string.IsNullOrEmpty(database))
            throw new InvalidOperationException($"{EnvironmentVariable} has no database name after the host.");

        var userInfo = uri.UserInfo.Split(':', 2);
        var builder = new NpgsqlConnectionStringBuilder
        {
            Host = uri.Host,
            Port = uri.IsDefaultPort || uri.Port < 0 ? 5432 : uri.Port,
            Database = database,
            Username = Uri.UnescapeDataString(userInfo[0]),
        };
        if (userInfo.Length == 2)
            builder.Password = Uri.UnescapeDataString(userInfo[1]);

        foreach (var (key, value) in Query(uri.Query))
        {
            if (key.Equals("sslmode", StringComparison.OrdinalIgnoreCase))
            {
                builder.SslMode = Enum.TryParse<SslMode>(value.Replace("-", "", StringComparison.Ordinal), ignoreCase: true, out var mode)
                    ? mode
                    : throw new InvalidOperationException($"{EnvironmentVariable} has an unknown sslmode '{value}'.");
            }
        }

        return builder.ConnectionString;
    }

    private static IEnumerable<(string Key, string Value)> Query(string query) =>
        query.TrimStart('?')
            .Split('&', StringSplitOptions.RemoveEmptyEntries)
            .Select(pair => pair.Split('=', 2))
            .Select(kv => (Uri.UnescapeDataString(kv[0]), kv.Length == 2 ? Uri.UnescapeDataString(kv[1]) : ""));
}
