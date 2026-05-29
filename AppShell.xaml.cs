namespace MauiAppHotel
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();

            // Registra a rota da SobrePage para permitir navegação
            Routing.RegisterRoute("SobrePage", typeof(SobrePage));
        }
    }
}
