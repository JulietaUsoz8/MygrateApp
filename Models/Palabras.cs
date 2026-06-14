namespace PrimerProyecto.Models;
using Newtonsoft.Json;

public class Palabra
{
      [JsonProperty]
    public int PalabraID{get;set;}
      [JsonProperty]
    public string Nombre{get;set;}
     [JsonProperty]
    public string Tradcuccion{get;set;}
    [JsonProperty]
    public string Descripcion{get;set;}

    public Palabra(){}

    public Palabra(int PalabraID, string Nombre, string Tradcuccion, string Descripcion)
    {
        this.PalabraID=PalabraID;
         this.Nombre=Nombre; 
          this.Tradcuccion=Tradcuccion;
        this.Descripcion=Descripcion;
    }
}