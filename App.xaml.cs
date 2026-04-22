using Microsoft.Extensions.DependencyInjection;

namespace alarreaS2B
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();
        }

        protected override Window CreateWindow(IActivationState? activationState)
        {
            return new Window(new Views.vRegistro());
        }
    }
}