namespace Modules.Core.Application.CoreItems;

public static class CoreItemTitleNormalizer
{
    public static string Normalize(string title) => title.Trim().ToUpperInvariant();
}
