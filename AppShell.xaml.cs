using rutasMaui.Vistas;

namespace rutasMaui
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();

            Routing.RegisterRoute(nameof(InfoRutaPage), typeof(InfoRutaPage));
        }

    }
}
