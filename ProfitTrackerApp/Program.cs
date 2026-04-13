using System;
using System.Collections.Generic;
using System.Linq;

namespace ProfitTrackerApp
{
    // Clase Producto: Define la estructura de los datos
    public class Product
    {
        public string Name { get; set; }
        public decimal CostPrice { get; set; }
        public decimal SellingPrice { get; set; }
        public int Quantity { get; set; }

        public decimal ProfitPerUnit => SellingPrice - CostPrice;
        public decimal TotalProfit => ProfitPerUnit * Quantity;
    }

    class Program
    {
        static void Main(string[] args)
        {
            List<Product> inventory = new List<Product>();
            Console.WriteLine("=== RASTREADOR DE RENTABILIDAD PARA EMPRENDEDORES ===");
            
            while (true)
            {
                Console.WriteLine("\n¿Quieres agregar un producto? (s/n):");
                if (Console.ReadLine().ToLower() != "s") break;

                var p = new Product();
                
                Console.Write("Nombre del producto: ");
                p.Name = Console.ReadLine();

                Console.Write("Costo de compra (ej: 10,50): ");
                p.CostPrice = decimal.Parse(Console.ReadLine());

                Console.Write("Precio de venta (ej: 25,00): ");
                p.SellingPrice = decimal.Parse(Console.ReadLine());

                Console.Write("Cantidad en stock: ");
                p.Quantity = int.Parse(Console.ReadLine());

                inventory.Add(p);
                Console.WriteLine("¡Producto agregado con éxito!");
            }

            // Reporte final
            Console.Clear();
            Console.WriteLine("========================================");
            Console.WriteLine("       REPORTE DE NEGOCIO FINAL         ");
            Console.WriteLine("========================================");
            
            foreach (var prod in inventory)
            {
                Console.WriteLine($"- {prod.Name.ToUpper()}:");
                Console.WriteLine($"  Stock: {prod.Quantity} | Margen: ${prod.ProfitPerUnit}");
                Console.WriteLine($"  Ganancia Potencial Total: ${prod.TotalProfit}");
                Console.WriteLine("----------------------------------------");
            }

            decimal totalPortfolio = inventory.Sum(x => x.TotalProfit);
            Console.WriteLine($"\nGANANCIA TOTAL ESTIMADA: ${totalPortfolio}");
            Console.WriteLine("\nPresiona cualquier tecla para salir...");
            Console.ReadKey();
        }
    }
}