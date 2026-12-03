namespace ProyAguilar_FcoJavier_FinalMovil
{
    public partial class AppFlyoutPage : FlyoutPage
    {
        public AppFlyoutPage()
        {
            InitializeComponent();
            Detail = CrearNavegacion(new AnadirArticuloPage());
        }

        private NavigationPage CrearNavegacion(Page pagina)
        {
            return new NavigationPage(pagina)
            {
                BarBackgroundColor = Color.FromArgb("#1e1e1e"),
                BarTextColor = Colors.White
            };
        }

        private void NavegarA(Page pagina)
        {
            Detail = CrearNavegacion(pagina);
            IsPresented = false;
        }

        private void OnAnadirArticuloClicked(object sender, EventArgs e) => NavegarA(new AnadirArticuloPage());
        private void OnPocionesClicked(object sender, EventArgs e) => NavegarA(new TablaCategoriaPage("Pociones"));
        private void OnAmuletosClicked(object sender, EventArgs e) => NavegarA(new TablaCategoriaPage("Amuletos"));
        private void OnPergaminosClicked(object sender, EventArgs e) => NavegarA(new TablaCategoriaPage("Pergaminos"));
        private void OnPiedrasMagicasClicked(object sender, EventArgs e) => NavegarA(new TablaCategoriaPage("Piedras Mágicas"));
    }
}