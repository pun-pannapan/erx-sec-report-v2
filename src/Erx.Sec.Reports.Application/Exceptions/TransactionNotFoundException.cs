using System;

namespace Erx.Sec.Reports.Application.Exceptions
{
    public class TransactionNotFoundException : Exception
    {
        public TransactionNotFoundException() : this(string.Empty) { }
        public TransactionNotFoundException(string message) : base(message) { }
    }
}
