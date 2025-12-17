using rutasMaui.Modelo; 
using System;
using System.Linq; 
using System.Threading.Tasks; 
using System.Collections.Generic;

namespace rutasMaui.Vistas;

[QueryProperty(nameof(IdRuta), "IdRuta")]
public partial class InfoRutaPage : ContentPage
{
    public int IdRuta { get; set; }

    public InfoRutaPage()
	{
		InitializeComponent();
        DificultadPicker.ItemsSource = Enum.GetNames(typeof(Dificultad));
	}

	protected override void OnAppearing()
	{
        base.OnAppearing();

        var ruta = App.ControladorRutasSingleton.ObtenerPorId(IdRuta);
        if (ruta != null)
        {
            BindingContext = ruta;
            DificultadPicker.SelectedItem = ruta.Dificultad.ToString();

          
            CargarEtiquetasPickers(ruta);
        }
    }
    private void CargarEtiquetasPickers(Ruta ruta)
    {
        var etiquetas = ruta.Etiquetas?.ToList() ?? new List<string>(); 
        
        // Picker de Modificar
        EtiquetasPickerModificar.ItemsSource = etiquetas;
        EtiquetasPickerModificar.SelectedItem = null; 

        // Picker de Eliminar
        EtiquetasPickerEliminar.ItemsSource = etiquetas;
        EtiquetasPickerEliminar.SelectedItem = null; 
    }


    private async void OnBackButtonClicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("..");
    }

    private async void OnModificarDificultadClicked(object sender, EventArgs e)
    {
        

        if (DificultadPicker.SelectedIndex == -1)
        {
            await DisplayAlert("Advertencia", "Por favor, selecciona una nueva dificultad.", "OK");
            return;
        }

        string nuevaDificultadString = DificultadPicker.SelectedItem.ToString()!;
        if (!Enum.TryParse(nuevaDificultadString, out Dificultad nuevaDificultad))
        {
            await DisplayAlert("Error", "La dificultad seleccionada no es válida.", "OK");
            return;
        }

        if (BindingContext is not Ruta rutaActual)
        {
            await DisplayAlert("Error", "No se pudo encontrar la ruta para modificar.", "OK");
            return;
        }

        bool exito = App.ControladorRutasSingleton.ModificarDificultad(rutaActual.Id, nuevaDificultad);

        if (exito)
        {
            await DisplayAlert("Éxito", $"La dificultad de '{rutaActual.Nombre}' ha sido cambiada a: {nuevaDificultad}.", "OK");
            BindingContext = null; 
            OnAppearing(); 
        }
        else
        {
            await DisplayAlert("Error", "Ocurrió un error al intentar modificar la dificultad. El ID de la ruta no fue encontrado.", "OK");
        }
    }


    // APARTADO 4: Método para añadir una nueva etiqueta
    private async void OnAddEtiquetaClicked(object sender, EventArgs e)
    {
        if (BindingContext is not Ruta rutaActual)
        {
            await DisplayAlert("Error", "No se pudo encontrar la ruta para modificar.", "OK");
            return;
        }

        string nuevaEtiqueta = (NuevaEtiquetaEntry.Text ?? string.Empty).Trim();

        if (string.IsNullOrWhiteSpace(nuevaEtiqueta))
        {
            await DisplayAlert("Advertencia", "Por favor, escribe una etiqueta a añadir.", "OK");
            return;
        }

        if (rutaActual.Etiquetas.Any(x => x.Equals(nuevaEtiqueta, StringComparison.OrdinalIgnoreCase)))
        {
            await DisplayAlert("Aviso", $"La etiqueta '{nuevaEtiqueta}' ya existe en la ruta.", "OK");
            NuevaEtiquetaEntry.Text = string.Empty;
            return;
        }

        bool exito = App.ControladorRutasSingleton.AgregarEtiqueta(rutaActual.Id, nuevaEtiqueta); 

        if (exito)
        {
            await DisplayAlert("Éxito", $"Etiqueta '{nuevaEtiqueta}' añadida correctamente.", "OK");
            
            NuevaEtiquetaEntry.Text = string.Empty;
            BindingContext = null;
            OnAppearing();
        }
        else
        {
            await DisplayAlert("Error", "Ocurrió un error al añadir la etiqueta. El ID de la ruta no fue encontrado.", "OK");
        }
    }

    // APARTADO 4: Nuevo método para modificar una etiqueta existente
    private async void OnModificarEtiquetaClicked(object sender, EventArgs e)
    {
        if (BindingContext is not Ruta rutaActual)
        {
            await DisplayAlert("Error", "No se pudo encontrar la ruta para modificar.", "OK");
            return;
        }

        // 1. Obtener la etiqueta a modificar (la vieja)
        if (EtiquetasPickerModificar.SelectedIndex == -1)
        {
            await DisplayAlert("Advertencia", "Por favor, selecciona la etiqueta existente a modificar.", "OK");
            return;
        }
        string etiquetaVieja = EtiquetasPickerModificar.SelectedItem.ToString()!;

        // 2. Obtener la nueva etiqueta
        string etiquetaNueva = (EtiquetaModificadaEntry.Text ?? string.Empty).Trim();
        if (string.IsNullOrWhiteSpace(etiquetaNueva))
        {
            await DisplayAlert("Advertencia", "Por favor, escribe la nueva etiqueta.", "OK");
            return;
        }
        
        if (etiquetaVieja.Equals(etiquetaNueva, StringComparison.OrdinalIgnoreCase))
        {
            await DisplayAlert("Aviso", "La etiqueta nueva es idéntica a la etiqueta antigua.", "OK");
            return;
        }

        // 3. Llamar al controlador para modificar
        bool exito = App.ControladorRutasSingleton.ModificarEtiqueta(rutaActual.Id, etiquetaVieja, etiquetaNueva);

        if (exito)
        {
            await DisplayAlert("Éxito", $"Etiqueta '{etiquetaVieja}' modificada a '{etiquetaNueva}' correctamente.", "OK");

            
            EtiquetaModificadaEntry.Text = string.Empty;
            BindingContext = null;
            OnAppearing();
        }
        else
        {
            await DisplayAlert("Error", "Ocurrió un error al modificar la etiqueta. Revisa el ID o si la etiqueta a modificar existe.", "OK");
        }
    }


    // Método eliminar una etiqueta
    private async void OnRemoveEtiquetaClicked(object sender, EventArgs e)
    {
        if (BindingContext is not Ruta rutaActual)
        {
            await DisplayAlert("Error", "No se pudo encontrar la ruta para modificar.", "OK");
            return;
        }

        if (EtiquetasPickerEliminar.SelectedIndex == -1)
        {
            await DisplayAlert("Advertencia", "Por favor, selecciona una etiqueta para eliminar.", "OK");
            return;
        }

        string etiquetaAEliminar = EtiquetasPickerEliminar.SelectedItem.ToString()!;

        bool eliminar = await DisplayAlert("Eliminar Etiqueta", $"¿Desea eliminar la etiqueta '{etiquetaAEliminar}' de la ruta?", "Sí", "No");

        if (eliminar)
        {
            bool exito = App.ControladorRutasSingleton.EliminarEtiqueta(rutaActual.Id, etiquetaAEliminar); 

            if (exito)
            {
                await DisplayAlert("Éxito", $"Etiqueta '{etiquetaAEliminar}' eliminada correctamente.", "OK");

                BindingContext = null;
                OnAppearing();
            }
            else
            {
                await DisplayAlert("Error", "Ocurrió un error al eliminar la etiqueta. El ID de la ruta o la etiqueta no fueron encontrados.", "OK");
            }
        }
    }


    private async void OnEliminarRutaClicked(object sender, EventArgs e)
    {
        
        if (BindingContext is not Ruta rutaActual)
        {
            await DisplayAlert("Error", "No se pudo encontrar la ruta para modificar.", "OK");
            return;
        }

        bool eliminar = await DisplayAlert("Eliminar", $"¿Desea eliminar la ruta '{rutaActual.Nombre}' de la lista? {rutaActual.Id}", "Sí", "No");

        if (eliminar)
        {
            bool exito = App.ControladorRutasSingleton.EliminarRuta(rutaActual.Id);

            if (exito)
            {
                await DisplayAlert("Éxito", $"La ruta '{rutaActual.Nombre}' ha sido eliminada de la lista.", "OK");
                await Shell.Current.GoToAsync("..");
            }
            else
            {
                await DisplayAlert("Error", "Ocurrió un error al intentar eliminar la ruta. El ID de la ruta no fue encontrado.", "OK");
            }
        }
    }
}