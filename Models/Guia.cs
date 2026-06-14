namespace PrimerProyecto.Models;
using Newtonsoft.Json;
public class Guia
{
     [JsonProperty]
     public int GuiaID{get;set;}
    [JsonProperty]
    public string Nombre {get; set;}

    [JsonProperty]
    public string Foto{get; set;}

    [JsonProperty]
    public int Experiencia{get; set;}

    [JsonProperty]
    public string Funcion {get; set;}

    [JsonProperty]
    public int Sueldo{get; set;}

public Guia(){}


public Guia(int GuiaID, string Nombre, string Foto, int Experiencia, string Funcion, int Sueldo){
this.GuiaID = GuiaID;
this.Nombre = Nombre;
this.Foto = Foto;
this.Experiencia = Experiencia;
this.Funcion = Funcion;
this.Sueldo = Sueldo;
}
}



