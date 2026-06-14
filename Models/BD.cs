using System.Data.SqlClient;
using Microsoft.Data.SqlClient;

using Dapper;
using System.Reflection.Metadata;
namespace PrimerProyecto.Models;

public class ErrorViewModel
{
    public string? RequestId { get; set; }
    public bool ShowRequestId => !string.IsNullOrEmpty(RequestId);
}

public static class BD
{
 private static string _connectionString =
    "Server=.\\SQLEXPRESS;Database=model;Trusted_Connection=True;TrustServerCertificate=True;";


public static void TestConexion()
{
    using var connection = new SqlConnection(_connectionString);
    connection.Open();
}




    public static Usuario GetUsuario(int UsuarioID)
    {
        using (SqlConnection connection = new SqlConnection(_connectionString))
        {
            string query = "SELECT * FROM Usuario WHERE UsuarioID = @UsuarioID";
            return connection.QueryFirstOrDefault<Usuario>(query, new { UsuarioID });
        }
    }

    public static int Login(string Username, string Contrasena)
    {
        int id = 0;
        using (SqlConnection connection = new SqlConnection(_connectionString))
        {
            string query = "SELECT idUsuario FROM Usuario WHERE username = @pUsername AND Contrasena = @pcontrasenia";
            id = connection.QueryFirstOrDefault<int>(query, new { pusername = Username, pcontrasena = Contrasena });
        }
        if (id != 0)
        {
            return id;
        }
        else
        {
            return id = -1;
        }
    }

    public static int RegistrarUsuario(
      string Nombre,
      string Apellido,
      string Username, string Nacionalidad, int DNI,
       string Contrasena
    
      )
    {
        string query = @"
        INSERT INTO Usuario (
            Nombre, Apellido, Contrasena, Username,
            DNI, Nacionalidad
        )
        VALUES (
            @Nombre,
            @Apellido,
            @Contrasena,
            @Username,
            @DNI,
            @Nacionalidad
        );

        SELECT CAST(SCOPE_IDENTITY() AS INT);";

        using (SqlConnection connection = new SqlConnection(_connectionString))
        {
           connection.Open();

            var nuevoId = connection.QuerySingle<int>(
                query,
                new
                {
                    Nombre = Nombre,
                    Apellido = Apellido,
                    Contrasena = Contrasena,
                    Username = Username,
                    DNI =DNI,
                    Nacionalidad = Nacionalidad
                }
            );

            return nuevoId;
        }
    }

    
    public static Guia InfoGuia(int GuiaID)
    {
        using (SqlConnection connection = new SqlConnection(_connectionString))
        {
            string sql = "SELECT * FROM Guia WHERE GuiaID = @GuiaID";
            return connection.QueryFirstOrDefault<Guia>(sql, new { GuiaID });
        }
    }
     public static List<Guia> Guias()
    {
    List<Guia>Guias = new List<Guia>();
        using (SqlConnection connection = new SqlConnection(_connectionString))
        {
            string sql = @"
            SELECT *
            FROM Guia";

        
            Guias = connection.Query<Guia>(sql).ToList();
        }
        return Guias;
    }




      public static Trabajo InfoTrabajo(int TrabajoID)
    {
        using (SqlConnection connection = new SqlConnection(_connectionString))
        {
            string sql = "SELECT * FROM Trabajo WHERE TrabajoID = @TrabajoID";
            return connection.QueryFirstOrDefault<Trabajo>(sql, new { TrabajoID });
        }
    }
     public static List<Trabajo> Trabajos()
    {
        List<Trabajo> Trabajos = new List<Trabajo>();
        using (SqlConnection connection = new SqlConnection(_connectionString))
        {
            string sql = @"
            SELECT Trabajo.*
            FROM Trabajo";

            Trabajos = connection.Query<Trabajo>(sql).ToList();
        }
        return Trabajos;
    }




        public static List<Documentacion> Documentaciones()
    {
        List<Documentacion> Documentaciones = new List<Documentacion>();
        using (SqlConnection connection = new SqlConnection(_connectionString))
        {
            string sql = @"
            SELECT Documentacion.*
            FROM Documentacion";

            Documentaciones = connection.Query<Documentacion>(sql).ToList();
        }
        return Documentaciones;
    }
        public static List<Palabra> Palabras()
    {
        List<Palabra> Palabras = new List<Palabra>();
        using (SqlConnection connection = new SqlConnection(_connectionString))
        {
            string sql = @"
            SELECT Palabra.*
            FROM Palabra";

            Palabras = connection.Query<Palabra>(sql).ToList();
        }
        return Palabras;
    }

           public static List<Ubicacion> Ubicaciones()
    {
                List<Ubicacion> Ubicaciones = new List<Ubicacion>();
        using (SqlConnection connection = new SqlConnection(_connectionString))
        {
            string sql = @"
            SELECT Ubicacion.*
            FROM Ubicacion";

          
            Ubicaciones = connection.Query<Ubicacion>(sql).ToList();
        }
        return Ubicaciones;
    }

    public static Usuario verInfoUsuario(int UsuarioID)
    {
        using (SqlConnection connection = new SqlConnection(_connectionString))
        {
            string sql = "SELECT * FROM Usuario WHERE Usuario.UsuarioID = @UsuarioID";

            return connection.QueryFirstOrDefault<Usuario>(sql, new { UsuarioID });
        }
    }

}