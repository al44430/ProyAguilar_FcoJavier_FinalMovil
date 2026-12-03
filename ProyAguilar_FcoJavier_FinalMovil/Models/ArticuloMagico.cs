using SQLite;

namespace ProyAguilar_FcoJavier_FinalMovil.Models
{
    [Table("ArticulosMagicos")]
    public class ArticuloMagico
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public string Categoria { get; set; } = string.Empty;
        public decimal Precio { get; set; }
        public int Existencia { get; set; }

        [Ignore]
        public string SKU
        {
            get
            {
                string prefijo = Categoria switch
                {
                    "Pociones" => "POC",
                    "Amuletos" => "AMU",
                    "Pergaminos" => "PER",
                    "Piedras Mágicas" => "PIE",
                    _ => "ART"
                };
                return Id < 1000 ? $"{prefijo}-{Id:D3}" : $"{prefijo}-{Id}";
            }
        }

        [Ignore]
        public string PrecioTexto => $"{Precio:0.00}";

        [Ignore]
        public Color StockColor => Existencia <= 5 ? Color.FromArgb("#c0392b") : Color.FromArgb("#2c221e");
    }
}