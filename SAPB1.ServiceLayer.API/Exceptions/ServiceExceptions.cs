using System.Net;

namespace SAPB1.ServiceLayer.API.Exceptions
{
    public class NotFoundException : Exception
    {
        public string EntityType { get; }
        public string EntityId { get; }

        public NotFoundException(string entityType, string entityId)
            : base($"{entityType} with identifier '{entityId}' was not found")
        {
            EntityType = entityType;
            EntityId = entityId;
        }
    }

    public class BadRequestException : Exception
    {
        public BadRequestException(string message) : base(message)
        {
        }

        public BadRequestException(string message, Exception innerException) : base(message, innerException)
        {
        }
    }

    public class UnauthorizedException : Exception
    {
        public UnauthorizedException(string message) : base(message) { }
    }

    public class ServiceLayerException : Exception
    {
        public HttpStatusCode StatusCode { get; }

        public ServiceLayerException(string message, HttpStatusCode statusCode) 
            : base(message)
        {
            StatusCode = statusCode;
        }
    }
}