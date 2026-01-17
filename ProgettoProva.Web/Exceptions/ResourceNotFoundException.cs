using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Web;

namespace ProgettoProva.Web.Exceptions
{
    public class ResourceNotFoundException : Exception  //here ho selezionato 'Exception'>dx>'quick actions & refactoring'
    {
        public ResourceNotFoundException(): base("resource not found")
        {
        }
        public ResourceNotFoundException(string message) : base(message)
        {
        }
        public ResourceNotFoundException(string message, Exception innerException) : base(message, innerException)
        {
        }
        protected ResourceNotFoundException(SerializationInfo info, StreamingContext context) : base(info, context)  //questa è protected, serve x deserializzare delle eccezzioni, cmnq è poco usata
        {
        }

    }
}