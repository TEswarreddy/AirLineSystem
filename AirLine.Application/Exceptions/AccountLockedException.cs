using System.Net;

namespace AirLine.Application.Exceptions
{
    public class AccountLockedException : AppException
    {
        public AccountLockedException()
            : base("Account is temporarily locked.", HttpStatusCode.Forbidden)
        {
        }
    }
}