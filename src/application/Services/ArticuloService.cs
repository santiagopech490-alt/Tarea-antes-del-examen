using Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Application.Services
{
    public class ArticuloService
    {
        private List<Articulo> _articulos = new List<Articulo>();

        public ArticuloService()
        {
            // Precargar algunos datos de ejemplo
            _articulos.Add(new Articulo { Nombre = "Laptop", Sku = "LP123", Color = "Gris", Marca = "Dell", Precio = 1200.50m, Stock = 15 });
            _articulos.Add(new Articulo { Nombre = "Mouse", Sku = "MO456", Color = "Negro", Marca = "Logitech", Precio = 25.00m, Stock = 5 });
            _articulos.Add(new Articulo { Nombre = "Teclado", Sku = "TK789", Color = "Negro", Marca = "Razer", Precio = 80.00m, Stock = 8 });
        }

        public void AgregarArticulo(Articulo articulo)
        {
            _articulos.Add(articulo);
            Console.WriteLine("Artículo agregado exitosamente.");
        }

        public List<Articulo> ConsultarTodos()
        {
            return _articulos;
        }

        public List<Articulo> ConsultarStockMenorA(int cantidad)
        {
            return _articulos.Where(a => a.Stock < cantidad).ToList();
        }
    }
}
