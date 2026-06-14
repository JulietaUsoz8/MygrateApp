namespace PrimerProyecto.Models;
using Newtonsoft.Json;

public class Ubicacion
{
    [JsonProperty]
    public int UbicacionID{get; set;}
    [JsonProperty]
     public string Categoria {get; set;}
    [JsonProperty]
    public string Avif{get; set;}
     [JsonProperty]
    public string Locacion{get;set;}
    [JsonProperty]
    public string Descripcion{get; set;}

    public Ubicacion(){}

    public Ubicacion(int UbicacionID, string Categoria, string Avif, string Locacion, string Descripcion)
    {
        this.UbicacionID = UbicacionID;
         this.Categoria = Categoria;
          this.Avif = Avif;
           this.Locacion = Locacion;
            this.Descripcion = Descripcion;
    }
}