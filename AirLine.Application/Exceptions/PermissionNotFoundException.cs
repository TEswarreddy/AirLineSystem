using System.Net;

namespace AirLine.Application.Exceptions
{
    public class PermissionNotFoundException : AppException
    {
        public PermissionNotFoundException()
            : base("Permission not found.", HttpStatusCode.NotFound)
        {
        }
    }
}