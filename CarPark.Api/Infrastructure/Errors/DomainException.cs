/*
 * DomainException.cs
 * ------------------
 * Custom exception type to represent business/domain errors with an associated HTTP status code.
 * This helps middleware decide how to convert exceptions into HTTP responses.
 */
namespace CarPark.Api.Infrastructure.Errors
{
    public class DomainException : Exception
    {
        public int StatusCode { get; }
        public DomainException(string message, int statusCode = 400) : base(message)
        {
            StatusCode = statusCode;
        }
    }
}
