namespace Modules.Core.Application.CoreItems;

public sealed class DuplicateActiveCoreItemException : Exception
{
    public DuplicateActiveCoreItemException(string message) : base(message)
    {
    }
}
