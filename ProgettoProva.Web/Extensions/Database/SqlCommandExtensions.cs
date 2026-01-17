using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Web;

namespace ProgettoProva.Web.Extensions.Database
{
    public static class SqlCommandExtensions
    {
        public static void AddWithValueOrDBNull(this SqlCommand command, string parameterName, object value)
        {  //prendi SqlParameterCollection cosi poi in film controller dove usi quesot puoi scrivere command.Parameters.AddWithValueOrDBNull...
            if (value == null)
            {
                command.Parameters.AddWithValue(parameterName, DBNull.Value);
            }
            else {
                command.Parameters.AddWithValue(parameterName, value);
            }
        }

        


    }
}