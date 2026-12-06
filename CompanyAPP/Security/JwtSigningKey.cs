namespace CompanyAPP;

internal static class JwtSigningKey
{
    internal const string EnvName = "JwtSettings__Key";

    internal static void ImportFromConfigurationIfMissing(IConfiguration configuration)
    {
        if (!string.IsNullOrWhiteSpace(Environment.GetEnvironmentVariable(EnvName)))
            return;
        if (!string.IsNullOrWhiteSpace(Environment.GetEnvironmentVariable("JWT_KEY")))
            return;

        var fromUserSecrets = configuration["JwtSettings:Key"];
        if (!string.IsNullOrWhiteSpace(fromUserSecrets))
            Environment.SetEnvironmentVariable(EnvName, fromUserSecrets);
    }

    internal static string Required()
    {
        var key = Environment.GetEnvironmentVariable(EnvName)
               ?? Environment.GetEnvironmentVariable("JWT_KEY");
        if (string.IsNullOrWhiteSpace(key))
            throw new InvalidOperationException(
                "JWT Key is missing. Set environment variable JwtSettings__Key.");
        return key;
    }
}
