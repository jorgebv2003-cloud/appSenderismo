using rutasMaui.Modelo;
using System.Diagnostics;

namespace rutasMaui.Vistas;

public partial class EstadisticasPage : ContentPage
{
    public int NumRutas { get; set; }
    public double DistanciaMedia { get; set; }
    public required Ruta MasLarga { get; set; }
    public required Ruta MasCorta { get; set; }
    public required Ruta MayorDesnivel { get; set; }
    public required Ruta MenorDesnivel { get; set; }

    public EstadisticasPage()
	{
        CargarDatos();
        InitializeComponent();
        BindingContext = this;
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        CargarDatos();
    }

    private void CargarDatos()
    {
        NumRutas = App.ControladorRutasSingleton.ObtenerNumRutas();
        DistanciaMedia = App.ControladorRutasSingleton.ObtenerDistanciaMedia();

        MasLarga = App.ControladorRutasSingleton.ObtenerRutaMasLarga();
        MasCorta = App.ControladorRutasSingleton.ObtenerRutaMasCorta();
        MayorDesnivel = App.ControladorRutasSingleton.ObtenerRutaMayorDesnivel();
        MenorDesnivel = App.ControladorRutasSingleton.ObtenerRutaMenorDesnivel();

        OnPropertyChanged(nameof(NumRutas));
        OnPropertyChanged(nameof(DistanciaMedia));
        OnPropertyChanged(nameof(MasLarga));
        OnPropertyChanged(nameof(MasCorta));
        OnPropertyChanged(nameof(MayorDesnivel));
        OnPropertyChanged(nameof(MenorDesnivel));
    }
}