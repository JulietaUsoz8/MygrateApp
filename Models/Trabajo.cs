namespace PrimerProyecto.Models;
using Newtonsoft.Json;

public class Trabajo
{
    [JsonProperty]
    public int TrabajoID{get;set;}

    [JsonProperty]
    public string Nombre{get;set;}
    [JsonProperty]
    public string Descripcion{get;set;}
    [JsonProperty]
     public string Requisitos{get;set;}

    [JsonProperty]
    public int Sueldo{get;set;}

    public Trabajo(){}

    public Trabajo(int TrabajoID, string Nombre, string Descripcion, string Requisitos, int Sueldo)
    {
        this.TrabajoID = TrabajoID;
        this.Nombre = Nombre;
        this.Descripcion = Descripcion;
        this.Requisitos = Requisitos;
        this.Sueldo = Sueldo;
    }

}