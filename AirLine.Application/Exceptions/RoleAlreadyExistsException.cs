using System.Net;

namespace AirLine.Application.Exceptions
{
    public class RoleAlreadyExistsException : AppException
    {
        public RoleAlreadyExistsException(string name)
            : base($"Role '{name}' already exists.", HttpStatusCode.Conflict)
        {
        }
    }
}