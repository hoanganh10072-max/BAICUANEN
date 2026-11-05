using System.Text.Json;
using Microsoft.AspNetCore.Http;

namespace webcuanen.Infrastructure;

public static class SessionExtensions
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true
    };

    public static void SetObject<T>(this ISession session, string key, T value)
    {
        if (value == null)
        {
            session.Remove(key);
            return;
        }

        session.SetString(key, JsonSerializer.Serialize(value, JsonOptions));
    }

    public static T GetObject<T>(this ISession session, string key) where T : class
    {
        var json = session.GetString(key);
        return string.IsNullOrEmpty(json) ? null : JsonSerializer.Deserialize<T>(json, JsonOptions);
    }
}
