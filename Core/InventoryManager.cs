using System;
using System.Collections.Generic;
using System.Linq;
using G15_InventoryApp_Modern.Models;

namespace G15_InventoryApp_Modern.Core
{
    public class InventoryException : Exception
    {
        public InventoryException(string message) : base(message) { }
    }

    public class InventoryManager
    {
        public List<Product> G15_Products { get; } = new List<Product>();
        public List<Category> G15_Categories { get; } = new List<Category>();

        public void G15_AddCategory(Category cat)
        {
            if (cat == null) throw new ArgumentNullException(nameof(cat));
            G15_Categories.Add(cat);
        }

        public void G15_AddProduct(Product p)
        {
            if (p == null) throw new InventoryException("Producto nulo.");
            if (string.IsNullOrWhiteSpace(p.G15_Name)) throw new InventoryException("Nombre del producto incompleto.");
            if (p.G15_Category == null) throw new InventoryException("Categoría del producto incompleta.");
            if (p.G15_Price < 0) throw new InventoryException("Precio inválido.");
            if (p.G15_Quantity < 0) throw new InventoryException("Cantidad inválida.");

            if (G15_Products.Any(x => string.Equals(x.G15_Name, p.G15_Name, StringComparison.OrdinalIgnoreCase)))
                throw new InventoryException($"Producto duplicado: {p.G15_Name}");

            G15_Products.Add(p);
        }

        public List<Product> G15_SearchByName(string namePart)
        {
            if (string.IsNullOrWhiteSpace(namePart)) return G15_Products.ToList();
            return G15_Products
                .Where(p => p.G15_Name.IndexOf(namePart, StringComparison.OrdinalIgnoreCase) >= 0)
                .ToList();
        }

        public List<Product> G15_GetSortedByPrice(bool ascending = true)
        {
            var copy = G15_Products.ToList();
            copy.Sort((a, b) => a.G15_Price.CompareTo(b.G15_Price));
            if (!ascending) copy.Reverse();
            return copy;
        }

        public int G15_GetStockForCategoryRecursive(Category cat)
        {
            if (cat == null) return 0;
            int total = 0;
            total += G15_Products.Where(p => p.G15_Category == cat).Sum(p => p.G15_Quantity);
            foreach (var sub in cat.G15_Subcategories)
                total += G15_GetStockForCategoryRecursive(sub);
            return total;
        }
    }
}