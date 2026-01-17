using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity.Core.Common.CommandTrees.ExpressionBuilder;
using System.Data.SqlClient;
using System.Linq;
using System.Runtime.Remoting.Messaging;
using System.Web;

namespace ProgettoProva.Web
{
    public class AdoNet_intro
    {
        const string connectionString =
            "Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog=TestDatabase; Integrated Security=True;Connect Timeout=30;Encrypt=True;TrustServerCertificate=False;ApplicationIntent=ReadWrite;MultiSubnetFailover=False";

        public void Run()
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                //connection.Open();

                //string FirstName = "mario";
                //string LastName = "rossi";
                //string UserName = "xxx";
                //string Password = "meiopsw";

                //SqlCommand insertMario = new SqlCommand()  //truncate table [User];  su smss prima di provare di fare la prima CRUD da qui code
                //{
                //    //CommandText = "INSERT INTO [User] (FirstName, LastName, UserName, [Password]) VALUES ('mario', 'rossi', 'mario.rossi','mariopsw')",
                //    //CommandType = System.Data.CommandType.Text,
                //    //Connection = connection

                //    //CommandText = "INSERT INTO [User] (FirstName, LastName, UserName, [Password]) VALUES ('{firstname}', '{LastName}', '{UserName}','{Password}');",
                //    //CommandType = System.Data.CommandType.Text,
                //    //Connection = connection
                //    //ma questo non è il best method x lanciare una query, xk tiene traccia della query lanciata e quindi memory & security risk 

                //    CommandText = "INSERT INTO [User] (FirstName, LastName, UserName, [Password]) VALUES ( @FirstName, @LastName, @UserName, @Password );",
                //    CommandType = System.Data.CommandType.Text,
                //    Connection = connection
                //    //con @ eviti sql injection attacks e sql non cambia se cambi i values dei parametri (cioe non si mantiene autoaggiornato)
                //};  
                //insertMario.Parameters.AddWithValue("FirstName", FirstName);
                ////insertMario.Parameters.Add(new SqlParameter() { ParameterName="@FirstName", Value=FirstName, SqlDbType...} );  //questa è la variante verbosa quasi mai usata
                //insertMario.Parameters.Add("LastName", SqlDbType.VarChar).Value = LastName;
                ////quest prof ogni tanto la usa
                ////i nomi dei parametri non richiedono la @ davanti. e.g. here 'LastName' senza @

                //insertMario.Parameters.AddWithValue("Password", Password);

                //Console.WriteLine(insertMario.CommandText);  //x debug!!
                //int affectedRows = insertMario.ExecuteNonQuery();  /*w ExecuteQuery() vorrebbe le SELECT direttamente*/

                ////tutto questo è ADO.NET puro e sto usando provider moderno Microsoft.Data.SqlClient (è nei miei plugins)

                //SqlCommand updateMario = connection.CreateCommand();  //ora commando gia assocato alla connection aperta
                //updateMario.CommandText = "UPDATE [User] SET FirstName = @FirstName WHERE UserId = @UserId;";
                //updateMario.CommandType=CommandType.Text;
                //updateMario.Parameters.AddWithValue("FirstName", "luigi");
                //updateMario.Parameters.AddWithValue("UserId", 1);
                //int affectedRows = updateMario.ExecuteNonQuery();
                //Console.WriteLine($"Affected Rows: {affectedRows}");
                //tutto questo è UPDATE

                //SqlCommand deleteMario = connection.CreateCommand();  //ora commando gia associato alla connection aperta
                //deleteMario.CommandText = "DELETE FROM [User] WHERE UserId = @UserId;";
                //deleteMario.CommandType=CommandType.Text;
                //deleteMario.Parameters.AddWithValue("UserId", 2);
                //int affectedRows = deleteMario.ExecuteNonQuery();
                //Console.WriteLine($"Affected Rows: {affectedRows}");
                //tutto questo è DELETE


                //store procedure: Insert User
                /*
                 //quando crei una store procedure su SMSS (o dove crei una sp) metti sempre il commento about metadati!!!
                  //Author:  <author,,name>
                  //contributor: <contributor>
                  //create date: <create date,,>
                  //last review: <giorno & ora>
                  //description: <description,,>

                    CREATE PROCEDURE [dbo].[usp_InsertUser]   //here info nomenclatura check my note .txt
                @FirstName  VARCHAR(50),  //!!!stare attento di scegliere la stessa length x this gia salvato x la tab!!  char17 è convertibile in un varchar (quindi se domani cambi il char x this field sulla tab originale, sulle store procedures che la utilizzano utilizzi varchar17 e si autoadatta automaticamente?? INFOO)? 
                @LastName   VARCHAR(50),  //puoi appendere anche  '=' e poi puoi mettere fallback
                @UserName   VARCHAR(20),  
                @Password   VARCHAR(32)
                AS
                BEGIN
                SET NOCOUNT ON;  //
                INSERT INTO [User] (FirstName, LastName, UserName, [Password])
                VALUES (@FirstName, @LastName, @UserName, @Password);
                END;
                 */
                //store procedure in ADO.NET
                //SqlCommand insertUserSp = connection.CreateCommand();
                //insertUserSp.CommandText = "dbo.InsertUser";
                //insertUserSp.CommandType = CommandType.StoredProcedure;

                //insertUserSp.Parameters.AddWithValue("FirstName",FirstName);
                //insertUserSp.Parameters.AddWithValue("LastName", LastName);
                //insertUserSp.Parameters.AddWithValue("UserName", "mario.rossi77");
                //insertUserSp.Parameters.AddWithValue("Password", Password);
                //int rowsInserted = insertUserSp.ExecuteNonQuery();
                //Console.WriteLine($"Affected Rows: {rowsInserted}");


                //le SELECTs
                connection.Open();

                using (SqlCommand command = connection.CreateCommand())
                {
                    command.CommandText = "select * from dbo.[User]";
                    command.CommandType = CommandType.Text;

                    //!!here vedi che SqlDataReader implementa Idisposable !!, allora dovresti(DEVI!!) wrappare dentro un 'using' !!!
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        int rows = 0;
                        //perfect method!! imparato dal prof dopo anni e anni!!
                        if (reader.Read())
                        {
                            //lettura posizione campi, posizione a livello di colonna!!
                            int UserIdPos = reader.GetOrdinal("UserId");
                            int FirstNamePos = reader.GetOrdinal("FirstName");
                            int LastNamePos = reader.GetOrdinal("LastName");
                            int UserNamePos = reader.GetOrdinal("UserName");
                            int PasswordPos = reader.GetOrdinal("Password");
                            int CreationDatePos = reader.GetOrdinal("CreationDate");
                            int LastModDatePos = reader.GetOrdinal("CreationDate");

                            do
                            {
                                //lettura valori colenne(campi) (0-based, legge eg.che UserId è nella prima colonna quindi return 1 )
                                int UserId = reader.GetInt32(UserIdPos);  //per leggere gli int, e gli passi la posizione 0-based. usare Getordinal x cercare x nome xk magari la tabella cambia quinsdi avresti e.g.colonne invertite
                                //adonet return DBNull.Value se trova un null, e quindi stare attento xk adone non puo castare un dbnull in un int!!!!  oggi si usano altri plugin invece di adonet puro!!, x evitare problemi come questi.
                                string FirstName = reader.GetString(FirstNamePos);  //getstring()/ed altri vogliono UN INTERO!! per quello servono prima che ottieni la posizione della colonna!!!
                                string LastName = reader.GetString(LastNamePos);
                                string UserName = reader.GetString(UserNamePos);
                                string Password = reader.GetString(PasswordPos);
                                DateTime CreationDate = reader.GetDateTime(CreationDatePos);
                                //DateTime? LastModDate = !reader.IsDBNull(LastModDatePos) ? reader.GetDateTime(LastModDatePos) : null;  //? x null sul db, solo che adonet non puo castare 
                                DateTime? LastModDate =
                                    reader.IsDBNull(LastModDatePos)? (DateTime?) null
                                    : reader.GetDateTime(LastModDatePos);


                                //if (!reader.IsDBNull(LastModDatePos))
                                //{
                                //    LastModDate = reader.GetDateTime(LastModDatePos);
                                //}  //altrimenti return null (c#) , quindi per i campi che su db accettano null, allora here fai la condizione isDBNUll()
                                //x non spaccare xk con '?' accetta valori null (dal db), pero X NON SPACCARE IL PROGRAMMA fai la condizione xk adonet NON PUO CASTARE un campo null in 

                                //output dei campi
                                Console.WriteLine(
                                    "Nome {0} {1}, Username {2}, Password {3} CreationDate {4:dd/MM/yyyy HH:mm:ss.fff} LastModDate {5:dd/MM/yyyy HH:mm:ss.fff} ",
                                    FirstName,
                                    LastName,
                                    UserName,
                                    Password,
                                    CreationDate,
                                    LastModDate
                                );
                                rows++;  //interpolazione. le 'fff'(sul db abbiamo fatto LastModDate datetime2(3)) se anche here ne puoi mettere fino a 7, ma se sul db hai settato solo le prime 3 , allora here rendered le altre saranno a 0
                            }
                            while (reader.Read());
                        }

                        Console.WriteLine("n righe {0}", rows);  //number of rows on the db found
                    }
                }
            }
            //others se vuoi. tutto questo è ADO.NET 
        }
    }
}
