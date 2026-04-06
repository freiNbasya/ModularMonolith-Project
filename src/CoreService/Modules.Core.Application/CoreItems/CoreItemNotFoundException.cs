namespace Modules.Core.Application.CoreItems;

public sealed class CoreItemNotFoundException : Exception
{
    public CoreItemNotFoundException()
        : base("Core item was not found.")
    {
    }
}
