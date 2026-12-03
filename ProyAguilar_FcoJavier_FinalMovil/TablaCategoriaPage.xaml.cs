using ProyAguilar_FcoJavier_FinalMovil.Services;

namespace ProyAguilar_FcoJavier_FinalMovil
{
    public partial class TablaCategoriaPage : ContentPage
    {
        private readonly string _categoria;

        public TablaCategoriaPage(string categoria)
        {
            InitializeComponent();
            _categoria = categoria;
            Title = categoria;
            LabelTituloInventario.Text = $"Inventario: {categoria}";
            CargarTablaAsync();
        }

        private async void CargarTablaAsync()
        {
            try
            {
                ListaArticulos.ItemsSource = await TiendaMagicaDbService.ObtenerPorCategoriaAsync(_categoria);
            }
            catch (Exception ex)
            {
                var host = Application.Current?.Windows.FirstOrDefault()?.Page ?? this;
                await host.DisplayAlertAsync("Error", $"No se pudo leer la tabla: {ex.Message}", "OK");
            }
        }

        private async void OnEliminarTablaClicked(object sender, EventArgs e)
        {
            var host = Application.Current?.Windows.FirstOrDefault()?.Page ?? this;
            bool confirmar = await host.DisplayAlertAsync(
                "Confirmar borrado",
                $"¿Estás seguro de eliminar todos los artículos de '{_categoria}'?",
                "Sí, eliminar",
                "Cancelar");

            if (!confirmar) return;

            try
            {
                await TiendaMagicaDbService.EliminarCategoriaAsync(_categoria);
                CargarTablaAsync();
            }
            catch (Exception ex)
            {
                await host.DisplayAlertAsync("Error", $"Error al eliminar tabla: {ex.Message}", "OK");
            }
        }
    }
}