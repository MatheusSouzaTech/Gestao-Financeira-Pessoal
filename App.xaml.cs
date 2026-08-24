namespace Gestao_Financeiras
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();

            // O front-end e desenhado em dark mode; forcar o tema evita que a
            // moldura nativa (barra de status, teclado, seletores) apareca clara.
            UserAppTheme = AppTheme.Dark;
        }

        protected override Window CreateWindow(IActivationState? activationState)
        {
            return new Window(new MainPage()) { Title = "Gestão Financeira" };
        }
    }
}
