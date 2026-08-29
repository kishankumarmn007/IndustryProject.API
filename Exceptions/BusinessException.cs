using System;

namespace IndustryProject.Exceptions
{
    // Base class for business exceptions that carries an HTTP status code
    public abstract class BusinessException : Exception
    {
        public abstract int StatusCode { get; }

        protected BusinessException(string message) : base(message)
        {
        }
    }
}
