using rutasMaui.Modelo;
using System.Collections.Generic;
using System.Linq;

namespace rutasMaui.Vistas;

public partial class NuevaRutaPage : ContentPage
{
    // Lista temporal para etiquetas
    public List<string> EtiquetasTemp { get; set; } = new List<string>();

    public NuevaRutaPage()
    {
        InitializeComponent();

        // Cargar opciones del enum en el Picker
        DificultadPicker.ItemsSource = Enum.GetNames(typeof(Dificultad));

        // BindingContext para que BindableLayout pueda usar EtiquetasTemp
        BindingContext = this;

        // Valores por defecto
        FechaAperturaPicker.Date = DateTime.Today;
        CircularSwitch.IsToggled = false;
    }

    private async void OnAddEtiquetaClicked(object sender, EventArgs e)
    {
        string etiqueta = (EtiquetaEntry.Text ?? string.Empty).Trim();

        if (string.IsNullOrWhiteSpace(etiqueta))
        {
            await DisplayAlert("Aviso", "Escribe una etiqueta antes de añadir.", "OK");
            return;
        }

        if (EtiquetasTemp.Any(x => x.Equals(etiqueta, StringComparison.OrdinalIgnoreCase)))
        {
            await DisplayAlert("Aviso", "Esa etiqueta ya existe.", "OK");
            EtiquetaEntry.Text = string.Empty;
            return;
        }

        EtiquetasTemp.Add(etiqueta);
        EtiquetaEntry.Text = string.Empty;

        RefrescarEtiquetas();
    }

    private void OnRemoveEtiquetaClicked(object sender, EventArgs e)
    {
        if (sender is Button btn && btn.CommandParameter is string etiqueta)
        {
            EtiquetasTemp.RemoveAll(x => x.Equals(etiqueta, StringComparison.OrdinalIgnoreCase));
            RefrescarEtiquetas();
        }
    }

    private async void OnGuardarRutaClicked(object sender, EventArgs e)
    {
        // Validaciones

        if (!int.TryParse((IdEntry.Text ?? "").Trim(), out int id))
        {
            await DisplayAlert("Error", "El ID debe ser un número.", "OK");
            return;
        }

        string nombre = (NombreEntry.Text ?? "").Trim();
        string provincia = (ProvinciaEntry.Text ?? "").Trim();

        if (string.IsNullOrWhiteSpace(nombre))
        {
            await DisplayAlert("Error", "El nombre es obligatorio.", "OK");
            return;
        }

        if (string.IsNullOrWhiteSpace(provincia))
        {
            await DisplayAlert("Error", "La provincia es obligatoria.", "OK");
            return;
        }

        if (DificultadPicker.SelectedIndex == -1)
        {
            await DisplayAlert("Error", "Selecciona una dificultad.", "OK");
            return;
        }

        if (!double.TryParse((DistanciaEntry.Text ?? "").Trim(), out double distanciaKm))
        {
            await DisplayAlert("Error", "La distancia debe ser un número.", "OK");
            return;
        }

        if (!double.TryParse((DesnivelEntry.Text ?? "").Trim(), out double desnivel))
        {
            await DisplayAlert("Error", "El desnivel debe ser un número.", "OK");
            return;
        }

        // Construcción de Ruta
        string difString = DificultadPicker.SelectedItem.ToString();
        Dificultad dificultad = (Dificultad)Enum.Parse(typeof(Dificultad), difString);

        Ruta nueva = new Ruta();
        nueva.Id = id;
        nueva.Nombre = nombre;
        nueva.Provincia = provincia;
        nueva.Dificultad = dificultad;
        nueva.DistanciaKm = distanciaKm;
        nueva.Desnivel = desnivel;
        nueva.EsCircular = CircularSwitch.IsToggled;
        nueva.FechaApertura = FechaAperturaPicker.Date;

        // Etiquetas sin duplicados
        nueva.Etiquetas = EtiquetasTemp
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToList();

        bool exito = App.ControladorRutasSingleton.InsertarRuta(nueva);

        if (!exito)
        {
            await DisplayAlert("Error", "No se pudo guardar. Revisa que el ID no esté repetido y que los datos sean válidos.", "OK");
            return;
        }

        await DisplayAlert("Éxito", $"Ruta '{nueva.Nombre}' creada correctamente.", "OK");

        LimpiarFormulario();

    }

    private void OnLimpiarClicked(object sender, EventArgs e)
    {
        LimpiarFormulario();
    }

    private void LimpiarFormulario()
    {
        IdEntry.Text = string.Empty;
        NombreEntry.Text = string.Empty;
        ProvinciaEntry.Text = string.Empty;
        DistanciaEntry.Text = string.Empty;
        DesnivelEntry.Text = string.Empty;

        DificultadPicker.SelectedIndex = -1;
        CircularSwitch.IsToggled = false;
        FechaAperturaPicker.Date = DateTime.Today;

        EtiquetaEntry.Text = string.Empty;
        EtiquetasTemp.Clear();

        RefrescarEtiquetas();
    }

    private void RefrescarEtiquetas()
    {
        // Refresco simple
        BindableLayout.SetItemsSource(EtiquetasLayout, null);
        BindableLayout.SetItemsSource(EtiquetasLayout, EtiquetasTemp);
    }
}