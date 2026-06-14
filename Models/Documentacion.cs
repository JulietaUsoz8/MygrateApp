namespace PrimerProyecto.Models;
using Newtonsoft.Json;

public class Documentacion
{
        [JsonProperty]
    public int DocID{get;set;}
        [JsonProperty]
    public string Titulo{get;set;}
            [JsonProperty]
    public string Ley{get;set;}
        [JsonProperty]
    public string Descripcion{get;set;}

    public Documentacion(){}

    public Documentacion(int DocID, string Titulo, string Ley, string Descripcion)
    {
        this.DocID= DocID;
        this.Titulo= Titulo;
        this.Ley= Ley;
        this.Descripcion= Descripcion;
    }
}