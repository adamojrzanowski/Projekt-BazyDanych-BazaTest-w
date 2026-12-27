using System.Text.Json;

namespace SystemGenerowaniaTestow;

public sealed record AppConfig(string ConnectionString)
{
    public static AppConfig Load()
    {
        var env = Environment.GetEnvironmentVariable("DB2_CONNECTION");
        if (!string.IsNullOrWhiteSpace(env))
        {
            return new AppConfig(env);
        }

        var path = Path.Combine(AppContext.BaseDirectory, "appsettings.json");
        if (File.Exists(path))
        {
            using var doc = JsonDocument.Parse(File.ReadAllText(path));
            if (doc.RootElement.TryGetProperty("ConnectionString", out var element))
            {
                var value = element.GetString();
                if (!string.IsNullOrWhiteSpace(value))
                {
                    return new AppConfig(value);
                }
            }
        }

        return new AppConfig("Server=127.0.0.1:25000;Database=BANKTEST;UID=admin;PWD=admin;");
    }
}
