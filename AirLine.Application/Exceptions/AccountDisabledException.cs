using System.Net;

namespace AirLine.Application.Exceptions
{
    public class AccountDisabledException : AppException
    {
        public AccountDisabledException()
            : base("Account is disabled.", HttpStatusCode.Forbidden)
        {
        }
    }
}