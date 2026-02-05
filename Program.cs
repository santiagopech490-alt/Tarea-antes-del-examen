using Application.Services;
using Core.Entities;
using System;
using System.Collections.Generic;

public class Program
{
    private static readonly ArticuloService _articuloService = new ArticuloService();

    public static void Main(string[] args)
    {
        while (true)
        {
            Console.WriteLine("\n--- Menú de Gestión de Artículos ---");
            Console.WriteLine("1. Consultar todos los artículos");
            Console.WriteLine("2. Consultar artículos con stock menor a 10");
            Console.WriteLine("3. Agregar un nuevo artículo");
            Console.WriteLine("4. Salir");
            Console.Write("Seleccione una opción: ");

            string? opcion = Console.ReadLine();

            switch (opcion)
            {
                case "1":
                    ConsultarTodosLosArticulos();
                    break;
                case "2":
                    ConsultarArticulosConPocoStock();
                    break;
                case "3":
                    AgregarNuevoArticulo();
                    break;
                case "4":
                    return;
                default:
                    Console.WriteLine("Opción no válida. Intente de nuevo.");
                    break;
            }
        }
    }

    private static void ConsultarTodosLosArticulos()
    {
        Console.WriteLine("\n--- Listado de Todos los Artículos ---");
        var articulos = _articuloService.ConsultarTodos();
        ImprimirArticulos(articulos);
    }

    private static void ConsultarArticulosConPocoStock()
    {
        Console.WriteLine("\n--- Artículos con Stock Menor a 10 ---");
        var articulos = _articuloService.ConsultarStockMenorA(10);
        ImprimirArticulos(articulos);
    }

    private static void AgregarNuevoArticulo()
    {
        Console.WriteLine("\n--- Agregar Nuevo Artículo ---");
        try
        {
            Console.Write("Nombre: ");
            string nombre = Console.ReadLine() ?? string.Empty;

            Console.Write("SKU: ");
            string sku = Console.ReadLine() ?? string.Empty;

            Console.Write("Color: ");
            string color = Console.ReadLine() ?? string.Empty;

            Console.Write("Marca: ");
            string marca = Console.ReadLine() ?? string.Empty;

            Console.Write("Precio: ");
            decimal precio = decimal.Parse(Console.ReadLine() ?? "0");

            Console.Write("Stock: ");
            int stock = int.Parse(Console.ReadLine() ?? "0");

            var nuevoArticulo = new Articulo
            {
                Nombre = nombre,
                Sku = sku,
                Color = color,
                Marca = marca,
                Precio = precio,
                Stock = stock
            };

            _articuloService.AgregarArticulo(nuevoArticulo);
        }
        catch (FormatException)
        {
            Console.WriteLine("Error: El formato de precio o stock no es válido.");
        }
    }

    private static void ImprimirArticulos(List<Articulo> articulos)
    {
        if (articulos.Count == 0)
        {
            Console.WriteLine("No se encontraron artículos.");
            return;
        }

        foreach (var articulo in articulos)
        {
            Console.WriteLine($"Nombre: {articulo.Nombre}, SKU: {articulo.Sku}, Color: {articulo.Color}, Marca: {articulo.Marca}, Precio: {articulo.Precio:C}, Stock: {articulo.Stock}");
        }
    }
}
