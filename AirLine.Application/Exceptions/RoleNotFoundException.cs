using System.Net;

namespace AirLine.Application.Exceptions
{
    public class RoleNotFoundException : AppException
    {
        public RoleNotFoundException()
            : base("Role not found.", HttpStatusCode.NotFound)
        {
        }
    }
}