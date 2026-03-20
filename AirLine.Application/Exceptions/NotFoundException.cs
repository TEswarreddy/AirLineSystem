using System.Net;
using System.Text.Json;
namespace AirLine.Application.Exceptions
{
    public class NotFoundException : AppException
    {
        public NotFoundException(string message)
            : base(message, HttpStatusCode.NotFound) { }
    }
    
}