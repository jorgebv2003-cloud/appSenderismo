using rutasMaui.Modelo;
using System;
using System.Collections.Generic;
using System.Dynamic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading.Tasks;
using System.Xml.Linq;

using System.Diagnostics;

namespace rutasMaui.Controlador
{
    public class ControladorRutas
    {
        private List<Ruta> rutas = new();

        //Constructor
        public ControladorRutas()
        {
            ResultadoCargaDatos = CargarDatosAsync();
            
        }

        private readonly string rutaArchivoDatos = Path.Combine(AppContext.BaseDirectory, "Datos", "rutas.json");
        
        private Task<int> ResultadoCargaDatos;
        public Task<int> getResultadoCargaDatos()
        {
            return ResultadoCargaDatos;
        }

        public async Task<int> CargarDatosAsync()
        {
            Debug.WriteLine("CargarDatosAsync: Iniciando carga de rutas...");
            try
            {
                using var stream = await FileSystem.OpenAppPackageFileAsync("datos.json");
                Debug.WriteLine("Archivo rutas.json abierto correctamente");
                var opciones = new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true,
                    Converters = { new JsonStringEnumConverter() }
                };
                var rutasDesdeArchivo = await JsonSerializer.DeserializeAsync<List<Ruta>>(stream, opciones);

                if (rutasDesdeArchivo != null)
                {
                    rutas = rutasDesdeArchivo;

                    Debug.WriteLine($"Datos cargados correctamente: {rutas.Count} rutas");
                    foreach (var r in rutas)
                        Debug.WriteLine($"   - Ruta: {r.Nombre} ({r.Provincia}), {r.DistanciaKm} km");

                    return rutas.Count;
                }
                else
                {
                    rutas = new List<Ruta>();
                    Debug.WriteLine("No se pudieron cargar las rutas: resultado null");
                    return -2;
                }
            }
            catch
            {
                rutas = new List<Ruta>();
                Debug.WriteLine($"ERROR al cargar datos");
                return -3;
            }
        }

        /*  Métodos de carga y guardado síncronos eliminados para evitar problemas en MAUI
        
        public int CargarDatos()
        {
            try
            {
                if (!File.Exists(rutaArchivoDatos))
                {
                    // Archivo de datos no encontrado
                    rutas = new List<Ruta>();
                    return -1;
                }

                string json = File.ReadAllText(rutaArchivoDatos);

                var opciones = new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true,
                    Converters = { new JsonStringEnumConverter() }
                };

                var rutasDesdeArchivo = JsonSerializer.Deserialize<List<Ruta>>(json, opciones);

                if (rutasDesdeArchivo != null)
                {
                    rutas = rutasDesdeArchivo;
                    // Rutas cargadas correctamente
                    return rutas.Count;
                }
                else
                {
                    rutas = new List<Ruta>();
                    // Archivo vacío o sin rutas válidas
                    return -2;
                }
            }
            catch (Exception)
            {
                // Error al leer o deserializar el archivo de datos
                rutas = new List<Ruta>();
                return -3;
            }
        }

        public int GuardarDatos()
        {
            try
            {
                var opciones = new JsonSerializerOptions
                {
                    WriteIndented = true
                };

                string json = JsonSerializer.Serialize(rutas, opciones);
                File.WriteAllText(rutaArchivoDatos, json);

                // Datos guardados correctamente
                return rutas.Count;
            }
            catch (Exception)
            {
                // Error al escribir o serializar el archivo de datos
                return -1;
            }
        }*/

        public IEnumerable<Ruta> ObtenerTodas() => rutas;

        public Ruta? ObtenerPorId(int id) =>
            rutas.FirstOrDefault(r => r.Id == id);

        public bool InsertarRuta(Ruta ruta)
        {
            if (!ruta.esValida())
                return false;

            if (rutas.Any(r => r.Id == ruta.Id))
                return false;

            rutas.Add(ruta);
            return true;
        }

        public bool EliminarRuta(int id)
        {
            var ruta = ObtenerPorId(id);
            if (ruta == null)
            {
                return false;
            }
            rutas.Remove(ruta);
            return true;
        }

        public bool ModificarDificultad(int id, Dificultad nuevaDificultad)
        {
            var ruta = ObtenerPorId(id);
            if (ruta == null) return false;
            ruta.Dificultad = nuevaDificultad;
            return true;
        }

        public bool AgregarEtiqueta(int id, string etiqueta)
        {
            var ruta = ObtenerPorId(id);
            if (ruta == null) return false;
            if (!ruta.Etiquetas.Contains(etiqueta, StringComparer.OrdinalIgnoreCase))
                ruta.Etiquetas.Add(etiqueta);
            return true;
        }

        public bool EliminarEtiqueta(int id, string etiqueta)
        {
            var ruta = ObtenerPorId(id);
            if (ruta == null) return false;
            return ruta.Etiquetas.RemoveAll(e => e.Equals(etiqueta, StringComparison.OrdinalIgnoreCase)) > 0;
        }

        public bool ModificarEtiqueta(int id, string etiquetaVieja, string etiquetaNueva)
        {
            var ruta = ObtenerPorId(id);
            if (ruta == null) return false;
            if (!ruta.Etiquetas.Contains(etiquetaVieja, StringComparer.OrdinalIgnoreCase))
                return false;
            ruta.Etiquetas.RemoveAll(e => e.Equals(etiquetaVieja, StringComparison.OrdinalIgnoreCase));
            if (!ruta.Etiquetas.Contains(etiquetaNueva, StringComparer.OrdinalIgnoreCase))
                ruta.Etiquetas.Add(etiquetaNueva);
            return true;
        }

        public IEnumerable<Ruta> FiltrarPorProvincia(string provincia) =>
            rutas.Where(r => r.Provincia.Equals(provincia, StringComparison.OrdinalIgnoreCase));

        public IEnumerable<Ruta> FiltrarPorEtiqueta(string etiqueta) =>
            rutas.Where(r => r.Etiquetas.Any(e => e.Equals(etiqueta, StringComparison.OrdinalIgnoreCase)));

        public int ObtenerNumRutas() => rutas.Count;

        public double ObtenerDistanciaMedia() => rutas.Count == 0 ? 0 : rutas.Average(r => r.DistanciaKm);

        public Ruta? ObtenerRutaMasLarga() => rutas.Count == 0 ? null : rutas.OrderByDescending(r => r.DistanciaKm).First();
        public Ruta? ObtenerRutaMasCorta() => rutas.Count == 0 ? null : rutas.OrderBy(r => r.DistanciaKm).First();

        public Ruta? ObtenerRutaMayorDesnivel() => rutas.Count == 0 ? null : rutas.OrderByDescending(r => r.Desnivel).First();
        public Ruta? ObtenerRutaMenorDesnivel() => rutas.Count == 0 ? null : rutas.OrderBy(r => r.Desnivel).First();
    }
}
