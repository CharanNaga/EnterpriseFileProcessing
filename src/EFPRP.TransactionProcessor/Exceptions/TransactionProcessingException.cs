using System;
using System.Collections.Generic;
using System.Text;

namespace EFPRP.TransactionProcessor.Exceptions
{
    //Create Exceptions/TransactionProcessingException.cs with TransactionId and an inner exception
    public class TransactionProcessingException : Exception
    {
        public string TransactionId { get; }
        public TransactionProcessingException(string transactionId, string message, Exception innerException) : base(message, innerException)
        {
            TransactionId = transactionId;
        }
    }
}
