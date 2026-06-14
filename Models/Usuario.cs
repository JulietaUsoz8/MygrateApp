namespace PrimerProyecto.Models;
using Newtonsoft.Json;

public class Usuario
{   
    [JsonProperty]
    public  int UsuarioID{get;set;}
    [JsonProperty]
    public string UserName{get; set;}
    [JsonProperty]
    public string Nombre{get;set;}
    [JsonProperty]
    public string Apellido{get; set;}
    [JsonProperty]
    public string Nacionalidad{get; set;}
    [JsonProperty]
    public int DNI{get;set;}
    [JsonProperty]
    public string Contrasena{get; set;}

    public  Usuario(){}


    public  Usuario(int UsuarioID, string UserName, string contraseña, string Nombre, string Apellido, string Nacionalidad, int DNI)
    {
        this.UsuarioID = UsuarioID;
        this.UserName = UserName;
        this.Contrasena = Contrasena;
        this.Nombre = Nombre;
        this.Apellido = Apellido;
        this.Nacionalidad = Nacionalidad;
        this.DNI = DNI;
    }
}