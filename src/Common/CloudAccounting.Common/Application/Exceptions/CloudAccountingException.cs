using CloudAccounting.Common.Domain;

namespace CloudAccounting.Common.Application.Exceptions;

public sealed class CloudAccountingException : Exception
{
    public CloudAccountingException(string requestName, Error? error = default, Exception? innerException = default)
        : base("Application exception", innerException)
    {
        RequestName = requestName;
        Error = error;
    }

    public string RequestName { get; }
    public Error? Error { get; }
}
