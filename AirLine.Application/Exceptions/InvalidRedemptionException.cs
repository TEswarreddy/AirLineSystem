using System.Net;
using System.Text.Json;
namespace AirLine.Application.Exceptions
{
    public class InvalidRedemptionException : AppException
    {
        public InvalidRedemptionException(string message)
            : base(message, HttpStatusCode.BadRequest) { }
    }  
}