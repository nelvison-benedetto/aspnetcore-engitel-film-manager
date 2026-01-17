using ProgettoProva.Web.Exceptions;
using ProgettoProva.Web.Extensions;
using ProgettoProva.Web.Extensions.Database;
using ProgettoProva.Web.Models.Film;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Reflection;
using System.Web;

namespace ProgettoProva.Web.Services
{
    public class AdoNetFilmService : IFilmService
    {
        //private const string connectionString = "Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog=TestDatabase; Integrated Security=True;Connect Timeout=30;Encrypt=True;TrustServerCertificate=False;ApplicationIntent=ReadWrite;MultiSubnetFailover=False";
        //here fra (localdb) e MSSQLLocalDB ci sono 2 backslash, il primo è x ... (cmnq x il nome db di quando setti il collegamento al db allora 1 solo '\')

        private static readonly string connectionString = ConfigurationManager.ConnectionStrings["DefaultConnection"].ConnectionString;  // puoi anche usare multiple connection strs!!

        //helper
        public void AddFilm(FilmViewModel film)
        {

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();
                using (SqlCommand command = connection.CreateCommand())
                {  //comando x lettura e scrittura 
                    command.CommandText = @"  
                      insert into [Film](Title,ReleaseDate,Director,Producer) 
                      output inserted FilmId
                      values(@Title, @ReleaseDate, @Director, @Producer)";

                    //command.Parameters.AddWithValue("Title", film.Title);
                    //command.Parameters.AddWithValue("ReleaseDate", film.ReleaseData);
                    //command.Parameters.AddWithValue("Director", film.Director);
                    ////command.Parameters.AddWithValue("Producer", film.Producer);
                    ////command.Parameters.AddWithValue("Producer", film.Producer == null? DBNull.Value : (object)film.Producer);
                    //command.Parameters.AddWithValueOrDBNull("Producer", film.Producer);

                    var record = new FilmRecord()
                    {
                        Title = film.Title,
                        Director = film.Director,
                        Producer = film.Producer,
                        ReleaseDate = film.ReleaseDate,
                    };

                    //BindParameters(command.Parameters, new Dictionary<string, object>()
                    //command.Parameters.BindParameters( new Dictionary<string, object>()
                    //{
                    //    //{ "Title", film.Title},  //si puo anche scrivere cosi, cosi fa il prof?
                    //    ["Title"] = film.Title,
                    //    ["ReleaseDate"] = film.ReleaseData,
                    //    ["Director"] = film.Director,
                    //    ["Producer"] = film.Producer
                    //});

                    command.Parameters.BindParameters(film, new string[] { nameof(film.Cast) });  //è vantaggioso usare il nameof!!soprattuto x quando si rinominano i e.g. 'Genre' da qualche altra parte allora qua si aggiorna auto
                    //command.ExecuteNonQuery();
                    int FilmId = (int)command.ExecuteScalar();  //return solo data 1col (va bene x noi xk ne abbiamo solo 1 noi)
                    for (int i = 0; i < film.Cast.Count; i++)
                    {
                        command.CommandText = @"
                            insert into dbo.Actor(FilmId, [Name])
                            values (@FilmId, @Name)"
                        ;
                        command.Parameters.Clear();  //svuota i params!!
                        command.Parameters.AddWithValue("FilmId", FilmId);
                        command.Parameters.AddWithValue("ActorName", film.Cast[i]);
                        command.ExecuteNonQuery();  //!!esgui come una insert (non comq una query)
                    }
                }
            }
        }

        //helper
        private List<FilmDataGridItemViewModel> GetFilms()
        {
            //var films = new List<FilmViewModel>();
            Dictionary<int, FilmDataGridItemViewModel> filmsDict = new Dictionary<int, FilmDataGridItemViewModel>();
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();

                //recupera info di tutti i film
                using (SqlCommand command = connection.CreateCommand())
                {
                    command.CommandText = @"SELECT Title, ReleaseDate, Director, Producer FROM dbo.[Film]";
                    command.CommandType = CommandType.Text;
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            int filmIdPos = reader.GetOrdinal("FilmId");
                            int titlePos = reader.GetOrdinal("Title");
                            int releaseDatePos = reader.GetOrdinal("ReleaseDate");
                            int directorPos = reader.GetOrdinal("Director");
                            int producerPos = reader.GetOrdinal("Producer");
                            int genrePos = reader.GetOrdinal("Genre");

                            do
                            {
                                var film = new FilmDataGridItemViewModel
                                {
                                    FilmId = reader.GetInt32(filmIdPos),
                                    Title = reader.GetString(titlePos),
                                    ReleaseDate = reader.GetDateTime(releaseDatePos),
                                    Director = reader.GetString(directorPos),
                                    Producer = !reader.IsDBNull(producerPos) ? reader.GetString(producerPos) : null,
                                    Genre = reader.GetString(genrePos),
                                    /*Cast = new List<string>() { "mike" }*/
                                };
                                filmsDict.Add(film.FilmId, film);
                            } while (reader.Read());
                        }
                    }
                }
                //recupera info di tutti gli attori x i film selezionati
                using (SqlCommand command = connection.CreateCommand())
                {
                    command.CommandText = @"
                    select [FilmId], [Name] from dbo.Actor
                    ";
                    command.CommandType = CommandType.Text;
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            int filmIdPos = reader.GetOrdinal("FilmId");
                            int namePos = reader.GetOrdinal("Name");
                            do
                            {
                                int filmId = reader.GetInt32(filmIdPos);
                                string name = reader.GetString(namePos);
                                /*FilmDataGridItemViewModel film = films.FirstOrDefault(f=> f.FilmId == FilmId);*/  //è un predicate (return un boolean)

                                //if(films.ContainsKey(FilmId)){films[FilmId],Cast.Add(Name)}  //pero con questa faresti 2 cicli!! mentre invece w TryGetValue fai 1 solo cycle
                                if (filmsDict.TryGetValue(filmId, out FilmDataGridItemViewModel film)) //better performnance than .Contains()!!!
                                {
                                    film.Cast.Add(name);
                                }
                                //film?.Cast.Add(name);
                                //foreach (FilmDataGridItemViewModel film in film)
                                //{  //a livello di performance NON buono!!
                                //    if (film.FilmId == FilmId)
                                //    {
                                //        film.Cast.Add(Name);
                                //        break;
                                //    }
                                //}
                            }
                            while (reader.Read());
                        }
                    }
                }
            }
            return filmsDict.Values.ToList();
        }


        //helper
        public void UpdateFilm(int filmId, FilmViewModel film)
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();
                using (SqlTransaction transaction = connection.BeginTransaction())
                {
                    //TRANSATION!!(o tutto ok o tutto fallisce!!), aprire trasaction dopo che hai aperto la connessione!!

                    using (SqlCommand command = connection.CreateCommand())
                    {
                        command.CommandText = @"
                         update Film
                         set Title = @Title, Director = @Director, Producer = @Producer, 
                            where FilmId = @FilmId
                        ";
                        command.Transaction = transaction;  //!!appena dopo il commandText
                        command.Parameters.BindParameters(film, new string[] { nameof(film.Cast) });
                        command.Parameters.AddWithValue("FilmId", filmId);
                        int affectedRows = command.ExecuteNonQuery();
                        if (affectedRows == 0) { throw new ResourceNotFoundException("film non trovato"); }

                    }
                    using (SqlCommand command = connection.CreateCommand())
                    {
                        command.CommandText = @"delete from Actor where FilmId = @FilmId";
                        command.Transaction = transaction;  //important
                        command.Parameters.AddWithValue("FilmId", filmId);
                        command.ExecuteNonQuery();

                    }
                    if (film.Cast.Count() > 0)
                    {
                        using (SqlCommand command = connection.CreateCommand())
                        {
                            command.CommandText = @"insert Actor (FilmId,[Name]) values (@filmId,@Name)";
                            command.Transaction = transaction; //important
                            for (int i = 0; i < film.Cast.Count; i++)
                            {
                                command.Parameters.Clear();
                                //command.Parameters.AddWithValue("Name", actorName);
                                command.Parameters.AddWithValue("FilmId", filmId);
                                int affectedRows = command.ExecuteNonQuery();
                            }
                        }
                    }
                    //transaction.Rollback();  x ripristinare se blocco di instruction != good esito
                    transaction.Commit();
                }
            }
        }

        //helper
        public FilmViewModel GetFilmById(int id)
        {
            FilmViewModel filmToReturn;
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();
                using (SqlCommand command = connection.CreateCommand())
                {
                    command.CommandText = @"select top(1) f.FilmId, f.Title, f.ReleaseDate, f.Director, f.Producer 
                    from [Film] as f where f.FilmId = @FilmId.";
                    command.Parameters.AddWithValue("FilmId", id);  //hai solo 1 param, quaindi non hai bisogno della tua custom extension AddWithValueOrDBNUll
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        if (!reader.Read())
                        {
                            throw new ResourceNotFoundException("Film by FilmId non trovato");
                        }
                        int titlePos = reader.GetOrdinal("Title");
                        int releaseDatePos = reader.GetOrdinal("ReleaseDate");
                        int directorPos = reader.GetOrdinal("Director");
                        int producerPos = reader.GetOrdinal("Producer");
                        int genreIdPos = reader.GetOrdinal("GenreId");

                        filmToReturn = new FilmViewModel()
                        {
                            Title = reader.GetString(titlePos),
                            Director = reader.GetString(directorPos),
                            Producer = reader.GetString(producerPos) ?? null,
                            ReleaseDate = reader.GetDateTime(releaseDatePos),
                            // Cast = new List<string>(),
                            GenreId = reader.GetInt16(genreIdPos)
                        };
                    }
                }
                using (SqlCommand command = connection.CreateCommand())
                {
                    command.CommandText = @"SELECT [Name] FROM Actor WHERE FilmId = @FilmId;";
                    command.CommandType = CommandType.Text;
                    command.Parameters.AddWithValue("FilmId", id);
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            filmToReturn.Cast.Add(reader.GetString(0));
                        }
                    }

                }
            }
            return filmToReturn;
        }
    }
}