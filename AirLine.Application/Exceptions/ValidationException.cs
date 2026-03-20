using System.Net;
using System.Text.Json;
namespace AirLine.Application.Exceptions
{
    public class ValidationException : AppException
    {
        public ValidationException(string message)
            : base(message, HttpStatusCode.BadRequest) { }
    }
}