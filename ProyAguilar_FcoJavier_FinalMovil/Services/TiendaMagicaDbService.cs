using SQLite;
using ProyAguilar_FcoJavier_FinalMovil.Models;

namespace ProyAguilar_FcoJavier_FinalMovil.Services
{
    public static class TiendaMagicaDbService
    {
        private static SQLiteAsyncConnection? _db;

        private static async Task<SQLiteAsyncConnection> GetDbAsync()
        {
            if (_db != null) return _db;

            string dbPath = Path.Combine(FileSystem.AppDataDirectory, "tiendamagica_movil.db3");
            _db = new SQLiteAsyncConnection(dbPath);
            await _db.CreateTableAsync<ArticuloMagico>();
            await SembrarInicialesAsync(_db);
            return _db;
        }

        private static async Task SembrarInicialesAsync(SQLiteAsyncConnection db)
        {
            if (await db.Table<ArticuloMagico>().CountAsync() > 0) return;

            await db.InsertAllAsync(new List<ArticuloMagico>
            {
                new() { Nombre = "Poción de Curación Mayor", Categoria = "Pociones", Precio = 90.00m, Existencia = 6 },
                new() { Nombre = "Poción de Curación Menor", Categoria = "Pociones", Precio = 50.00m, Existencia = 12 },
                new() { Nombre = "Anillo de Fuerza", Categoria = "Amuletos", Precio = 80.00m, Existencia = 5 },
                new() { Nombre = "Pergamino de Fuego", Categoria = "Pergaminos", Precio = 50.00m, Existencia = 22 },
                new() { Nombre = "Piedra de Trueno", Categoria = "Piedras Mágicas", Precio = 35.00m, Existencia = 45 }
            });
        }

        public static async Task<string> AgregarArticuloAsync(string nombre, string categoria, decimal precio, int existencia)
        {
            var db = await GetDbAsync();
            var nuevo = new ArticuloMagico
            {
                Nombre = nombre.Trim(),
                Categoria = categoria,
                Precio = precio,
                Existencia = existencia
            };
            await db.InsertAsync(nuevo);
            return nuevo.SKU;
        }

        public static async Task<List<ArticuloMagico>> ObtenerPorCategoriaAsync(string categoria)
        {
            var db = await GetDbAsync();
            return await db.Table<ArticuloMagico>()
                           .Where(a => a.Categoria == categoria)
                           .OrderBy(a => a.Id)
                           .ToListAsync();
        }

        public static async Task EliminarCategoriaAsync(string categoria)
        {
            var db = await GetDbAsync();
            var items = await db.Table<ArticuloMagico>().Where(a => a.Categoria == categoria).ToListAsync();
            foreach (var item in items)
            {
                await db.DeleteAsync(item);
            }
        }

        public static async Task EliminarTodoInventarioAsync()
        {
            var db = await GetDbAsync();
            await db.DeleteAllAsync<ArticuloMagico>();
        }
    }
}