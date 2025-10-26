using System;

namespace G15_InventoryApp_Modern.Models
{
    public class Category
    {
        public string G15_Name { get; set; }
        public System.Collections.Generic.List<Category> G15_Subcategories { get; set; }

        public Category(string name)
        {
            G15_Name = name ?? throw new ArgumentNullException(nameof(name));
            G15_Subcategories = new System.Collections.Generic.List<Category>();
        }

        public override string ToString() => G15_Name;
    }

    public class Product
    {
        public string G15_Name { get; set; }
        public Category G15_Category { get; set; }
        public decimal G15_Price { get; set; }
        public int G15_Quantity { get; set; }

        public Product(string name, Category category, decimal price, int quantity)
        {
            G15_Name = name ?? throw new ArgumentNullException(nameof(name));
            G15_Category = category ?? throw new ArgumentNullException(nameof(category));
            G15_Price = price;
            G15_Quantity = quantity;
        }

        public override string ToString()
        {
            return $"{G15_Name} — {G15_Category.G15_Name} — ${G15_Price:F2} — Qty: {G15_Quantity}";
        }
    }
}