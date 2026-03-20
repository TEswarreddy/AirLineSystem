using System.Net;

namespace AirLine.Application.Exceptions
{
    public class DefaultRoleNotFoundException : AppException
    {
        public DefaultRoleNotFoundException()
            : base("Default role not found.", HttpStatusCode.InternalServerError)
        {
        }
    }
}