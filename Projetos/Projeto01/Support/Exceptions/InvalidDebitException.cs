using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Support.Exceptions
{
    public sealed class InvalidDebitException : ApplicationException
    {

        public double? InvalidValue { get; private set; }

        public InvalidDebitException()
        {
            
        }

        public InvalidDebitException(string? message) : base(message)
        {
            
        }

        public InvalidDebitException(string? message, Exception? innerException) : base(message, innerException)
        {
            
        }

        public InvalidDebitException(string? message, double? value) : base(message)
        {
            this.InvalidValue = value;
        }

    }
}
