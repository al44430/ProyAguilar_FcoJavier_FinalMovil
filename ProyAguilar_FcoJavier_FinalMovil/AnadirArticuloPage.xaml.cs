using System.Globalization;
using ProyAguilar_FcoJavier_FinalMovil.Services;

namespace ProyAguilar_FcoJavier_FinalMovil
{
    public partial class AnadirArticuloPage : ContentPage
    {
        public AnadirArticuloPage()
        {
            InitializeComponent();
        }

        private void MostrarMensaje(string texto, bool esError)
        {
            BannerEstado.IsVisible = true;
            BannerEstado.BackgroundColor = esError ? Color.FromArgb("#f8d7da") : Color.FromArgb("#d4edda");
            LabelEstado.TextColor = esError ? Color.FromArgb("#721c24") : Color.FromArgb("#155724");
            LabelEstado.Text = texto;
        }

        private async void OnAgregarClicked(object sender, EventArgs e)
        {
            string nombre = EntryNombre.Text?.Trim() ?? string.Empty;
            string categoria = PickerCategoria.SelectedItem?.ToString() ?? string.Empty;

            if (string.IsNullOrWhiteSpace(nombre) || string.IsNullOrEmpty(categoria))
            {
                MostrarMensaje("Error: El nombre y la categoría son obligatorios.", true);
                return;
            }

            string precioTxt = (EntryPrecio.Text ?? string.Empty).Replace(',', '.');
            if (!decimal.TryParse(precioTxt, NumberStyles.Any, CultureInfo.InvariantCulture, out decimal precio) || precio < 0 ||
                !int.TryParse(EntryExistencia.Text, out int existencia) || existencia < 0)
            {
                MostrarMensaje("Error: Precio y existencia deben ser valores numéricos válidos.", true);
                return;
            }

            try
            {
                string sku = await TiendaMagicaDbService.AgregarArticuloAsync(nombre, categoria, precio, existencia);
                MostrarMensaje($"Artículo '{nombre}' agregado a {categoria} con SKU: {sku}", false);

                EntryNombre.Text = string.Empty;
                PickerCategoria.SelectedIndex = -1;
                EntryPrecio.Text = string.Empty;
                EntryExistencia.Text = string.Empty;
            }
            catch (Exception ex)
            {
                MostrarMensaje($"Error al guardar en SQLite: {ex.Message}", true);
            }
        }

        private async void OnEliminarTodoClicked(object sender, EventArgs e)
        {
            var host = Application.Current?.Windows.FirstOrDefault()?.Page ?? this;
            bool confirmar = await host.DisplayAlertAsync(
                "Confirmar borrado",
                "¿Estás seguro de eliminar todo el inventario de las 4 categorías?",
                "Sí, eliminar todo",
                "Cancelar");

            if (!confirmar) return;

            try
            {
                await TiendaMagicaDbService.EliminarTodoInventarioAsync();
                MostrarMensaje("Todo el inventario ha sido eliminado.", false);
            }
            catch (Exception ex)
            {
                MostrarMensaje($"Error al eliminar inventario: {ex.Message}", true);
            }
        }
    }
}