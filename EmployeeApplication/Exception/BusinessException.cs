using System.Net;

namespace EmployeeApplication.Exceptions
{
    public class BusinessException : Exception
    {
        public BusinessException(string message) : base(message)
        { }
        public BusinessException(string message, HttpStatusCode code) : base(message)
        { }
    }
}
