namespace MauiCukorka
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            Routing.RegisterRoute("Main", typeof(MainPage));
            Routing.RegisterRoute("Edit", typeof(Edit));
            Routing.RegisterRoute("Riport", typeof(Riport));
            Routing.RegisterRoute("Shop", typeof(Shop));

            InitializeComponent();
        }
    }
}
