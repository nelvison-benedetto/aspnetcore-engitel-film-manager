using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;  //questa da importare

namespace ProgettoProva.Web.Services
{
    public class AdoNetGenreService : IGenreService
    {
        //private const string connectionString = "Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog=TestDatabase; Integrated Security=True;Connect Timeout=30;Encrypt=True;TrustServerCertificate=False;ApplicationIntent=ReadWrite;MultiSubnetFailover=False";
        //here fra (localdb) e MSSQLLocalDB ci sono 2 backslash, il primo è x ... (cmnq x il nome db di quando setti il collegamento al db allora 1 solo '\')

        private static readonly string connectionString = ConfigurationManager.ConnectionStrings["DefaultConnection"].ConnectionString;  // puoi anche usare multiple connection strs!!

        //helper
        public async Task<List<SelectListItem>> GetGenreListItems()
        {
            List<SelectListItem> items = new List<SelectListItem>() { };
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                await connection.OpenAsync();
                using (SqlCommand command = connection.CreateCommand())
                {
                    command.CommandText = @"select GenreId, [Name] from dbo.Genre";
                    command.CommandType = CommandType.Text;
                    using (SqlDataReader reader = await command.ExecuteReaderAsync())
                    {
                        if (await reader.ReadAsync())
                        {
                            int genreIdPos = reader.GetOrdinal("GenreId");
                            int namePos = reader.GetOrdinal("Name");
                            do
                            {
                                SelectListItem item = new SelectListItem()
                                {
                                    Value = reader.GetInt16(genreIdPos).ToString(),
                                    Text = reader.GetString(namePos)
                                };
                                items.Add(item);
                            } while (reader.Read());
                        }
                    }
                }
            }
            //using Task.FromResult(items);
            return items;
        }

    }
}