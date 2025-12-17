using rutasMaui.Controlador;
using rutasMaui.Modelo;
using System.Collections.Generic;
using System.Diagnostics;

namespace rutasMaui.Vistas;

public partial class ListaRutasPage : ContentPage
{
    private List<Ruta> listaTodasRutas;

    public ListaRutasPage()
    {
        InitializeComponent();

        //Asegurar que el contenido de las barras de búsqueda y filtro está vacío
        RutasSearchBar.Text = string.Empty;
        ProvinciasFilterBar.Text = string.Empty;
        EtiquetasFilterBar.Text = string.Empty;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        // Esperar a que termine la carga de datos
        await App.ControladorRutasSingleton.getResultadoCargaDatos();

        var todas = App.ControladorRutasSingleton.ObtenerTodas();

        if (todas == null)
        {
            listaTodasRutas = new List<Ruta>();
        } else
        {
            listaTodasRutas = todas.ToList();
        }

        RutasCollectionView.ItemsSource = listaTodasRutas;
    }

    private void OnSearchButtonClicked(object sender, EventArgs e)
    {
        // Cambiar el icono de la lupa a "applied"
        SearchButton.IsVisible = false;
        SearchAppliedButton.IsVisible = true;

        FilterAppliedButton.IsVisible = false;
        FilterButton.IsVisible = true;

        // Mostrar barra de búsqueda por ID
        RutasSearchBarContainer.IsVisible = true;
        // Ocultar barras de filtros
        ProvinciasFilterBarContainer.IsVisible = false;
        EtiquetasFilterBarContainer.IsVisible = false;

        //Mostrar todas las rutas
        RutasCollectionView.ItemsSource = listaTodasRutas;

        //Vaciar el contenido de las barras de filtro
        ProvinciasFilterBar.Text = string.Empty;
        EtiquetasFilterBar.Text = string.Empty;


    }

    private void OnSearchAppliedButtonClicked(object sender, EventArgs e)
    {
        // Cambiar el icono de "applied" a la lupa
        SearchAppliedButton.IsVisible = false;
        SearchButton.IsVisible = true;


        // Ocultar barra de búsqueda por ID
        RutasSearchBarContainer.IsVisible = false;

        //Mostrar todas las rutas
        RutasCollectionView.ItemsSource = listaTodasRutas;

        //Vaciar el contenido de la barra de búsqueda
        RutasSearchBar.Text = string.Empty;

    }

    private void OnFilterButtonClicked(object sender, EventArgs e)
    {
        // Cambiar el icono del filtro a "applied"
        FilterButton.IsVisible = false;
        FilterAppliedButton.IsVisible = true;

        SearchAppliedButton.IsVisible = false;
        SearchButton.IsVisible = true;

        // Mostrar barra de filtros
        ProvinciasFilterBarContainer.IsVisible = true;
        
        // Ocultar barra de búsqueda por ID
        RutasSearchBarContainer.IsVisible = false;

        //Mostrar todas las rutas
        RutasCollectionView.ItemsSource = listaTodasRutas;

        //Vaciar el contenido de la barra de búsqueda
        RutasSearchBar.Text = string.Empty;

    }

    private void OnFilterAppliedButtonClicked(object sender, EventArgs e)
    {
        // Cambiar el icono de "applied" al de filtro
        FilterAppliedButton.IsVisible = false;
        FilterButton.IsVisible = true;

        // Ocultar barras de filtros
        ProvinciasFilterBarContainer.IsVisible = false;
        EtiquetasFilterBarContainer.IsVisible = false;

        //Mostrar todas las rutas
        RutasCollectionView.ItemsSource = listaTodasRutas;

        //Vaciar el contenido de las barras de filtro
        ProvinciasFilterBar.Text = string.Empty;
        EtiquetasFilterBar.Text = string.Empty;

    }

    void OnRutasSearchBarTextChanged(object sender, TextChangedEventArgs e)
    {
        string texto = e.NewTextValue;

        // Si está vacío: restaurar todas las rutas
        if (string.IsNullOrWhiteSpace(texto))
        {
            RutasCollectionView.ItemsSource = listaTodasRutas;
            return;
        }

        // Convertir texto a int si es posible
        if (int.TryParse(texto, out int idBuscado))
        {
            var rutaEncontrada = App.ControladorRutasSingleton.ObtenerPorId(idBuscado);
            if (rutaEncontrada == null)
            {
                // No se encontró ninguna ruta con ese ID
                RutasCollectionView.ItemsSource = new List<Ruta>();
                return;
            }
            //Se encontró la ruta
            rutaEncontrada = App.ControladorRutasSingleton.ObtenerPorId(idBuscado);
            var listaRutasBusqueda = new List<Ruta>();
            listaRutasBusqueda.Add(rutaEncontrada);
            RutasCollectionView.ItemsSource = listaRutasBusqueda;
        }
        else
        {
            // Si escribe letras: no hay coincidencias
            RutasCollectionView.ItemsSource = new List<Ruta>();
        }
    }

    private void OnProvinciasFilterBarTextChanged(object sender, TextChangedEventArgs e)
    {
        String texto = e.NewTextValue;

        if (string.IsNullOrWhiteSpace(texto))
        {
            RutasCollectionView.ItemsSource = listaTodasRutas;
            return;
        }

        var rutasFiltradas = App.ControladorRutasSingleton.FiltrarPorProvincia(texto);

        if (rutasFiltradas == null)
        {
            rutasFiltradas = new List<Ruta>();
        }
        
        RutasCollectionView.ItemsSource = rutasFiltradas.ToList();
    }

    private void OnEtiquetaFilterBarTextChanged(object sender, TextChangedEventArgs e)
    {
        String texto = e.NewTextValue;

         if (string.IsNullOrWhiteSpace(texto))
         {
             RutasCollectionView.ItemsSource = listaTodasRutas;
             return;
         }

         var rutasFiltradas = App.ControladorRutasSingleton.FiltrarPorEtiqueta(texto);

         if (rutasFiltradas == null)
         {
             rutasFiltradas = new List<Ruta>();
         }

         RutasCollectionView.ItemsSource = rutasFiltradas.ToList();
    }

    private void OnProvinceButtonClicked(object sender, EventArgs e)
    {
        // Cambiar la visibilidad de las barras de filtros
        ProvinciasFilterBarContainer.IsVisible = false;
        EtiquetasFilterBarContainer.IsVisible = true;

        //Mostrar todas las rutas
        RutasCollectionView.ItemsSource = listaTodasRutas;

        //Vaciar el contenido de la barra de filtro de provincias
        ProvinciasFilterBar.Text = string.Empty;

    }
    private void OnTagButtonClicked(object sender, EventArgs e)
    {
        // Cambiar la visibilidad de las barras de filtros
        ProvinciasFilterBarContainer.IsVisible = true;
        EtiquetasFilterBarContainer.IsVisible = false;

        //Mostrar todas las rutas
        RutasCollectionView.ItemsSource = listaTodasRutas;

        //Vaciar el contenido de la barra de filtro de etiquetas
        EtiquetasFilterBar.Text = string.Empty;
    }

    private async void OnRutaSeleccionada(object sender, SelectionChangedEventArgs e)
    {
        var ruta = e.CurrentSelection.FirstOrDefault() as Ruta;
        if (ruta == null)
            return;

        // Limpiar selección visual
        ((CollectionView)sender).SelectedItem = null;

        // Navegar pasando solo el Id
        await Shell.Current.GoToAsync($"{nameof(InfoRutaPage)}?IdRuta={ruta.Id}");
    }

}
