using System.Net;

namespace gxs_taskplatform.Api.Application.Common.Integrations.TaskPlatform;

public class TaskPlatformException : Exception
{
    public HttpStatusCode? StatusCode { get; }

    public TaskPlatformException(string message, HttpStatusCode? statusCode = null, Exception? innerException = null)
        : base(message, innerException)
    {
        StatusCode = statusCode;
    }
}
