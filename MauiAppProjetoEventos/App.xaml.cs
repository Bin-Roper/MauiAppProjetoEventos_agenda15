namespace MauiAppProjetoEventos
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();

            // Define a MainPage com NavigationPage
            MainPage = new NavigationPage(new Views.MainPage());
        }

        protected override Window CreateWindow(IActivationState? activationState)
        {
            var window = base.CreateWindow(activationState);

            // Configura o tamanho da janela
            window.Width = 400;
            window.Height = 600;

            return window;
        }
    }
}
