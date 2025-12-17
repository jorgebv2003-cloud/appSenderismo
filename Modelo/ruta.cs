using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace rutasMaui.Modelo
{
    public enum Dificultad
    {
        Facil,
        Media,
        Dificil
    }

    public class Ruta
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public Dificultad Dificultad { get; set; }
        public double DistanciaKm { get; set; }
        public double Desnivel { get; set; }
        public string Provincia { get; set; } = string.Empty;
        public bool EsCircular { get; set; }
        public DateTime FechaApertura { get; set; }
        public List<string> Etiquetas { get; set; } = new List<string>();


        public override string ToString()
        {
            string etiquetas = Etiquetas.Count > 0 ? string.Join(", ", Etiquetas) : "Sin etiquetas";
            return $" ID: {Id}\n Nombre: {Nombre}\n Dificultad: {Dificultad}\n Distancia: {DistanciaKm:F2} km\n" +
                   $" Desnivel: {Desnivel:F1} m\n Provincia: {Provincia}\n Circular: {(EsCircular ? "Sí" : "No")}\n" +
                   $" Fecha apertura: {FechaApertura:dd/MM/yyyy}\n Etiquetas: ( {etiquetas} )\n";
        }

        public bool esValida()
        {
            return DistanciaKm >= 0 && Desnivel >= 0 && !string.IsNullOrWhiteSpace(Nombre) && !string.IsNullOrWhiteSpace(Provincia);
        }
    }
}