using rutasMaui.Controlador;
using rutasMaui.Modelo;
using System.Collections.Generic;

using System.Diagnostics;

namespace rutasMaui
{
    public partial class App : Application
    {

        // Singleton público y readonly para que todas las páginas lo puedan usar
        public static readonly ControladorRutas ControladorRutasSingleton = new ControladorRutas();

        public App()
        {
            InitializeComponent();
            //_ = ControladorRutasSingleton;
        }

        protected override Window CreateWindow(IActivationState? activationState)
        {
            return new Window(new AppShell());
        }
    }
}