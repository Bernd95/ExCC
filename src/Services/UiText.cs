using System.Windows;

namespace ExCC.Services;

public static class UiText
{
    public static string Get(string key)
    {
        if (Application.Current.TryFindResource(key) is string text)
        {
            return text;
        }

        throw new KeyNotFoundException($"Die lokalisierte Ressource „{key}“ fehlt.");
    }
}
