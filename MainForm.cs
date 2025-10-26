using System;
using System.Windows.Forms;
using G15_InventoryApp_Modern.Core;
using G15_InventoryApp_Modern.Models;

namespace G15_InventoryApp_Modern
{
    public partial class MainForm : Form
    {
        private InventoryManager G15_manager = new InventoryManager();

        public MainForm()
        {
            InitializeComponent();
            SeedSampleData();
            RefreshCategoryList();
            RefreshProductList();
            ApplyModernStyling();
        }

        private void ApplyModernStyling()
        {
            // Use Segoe UI for a modern look
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            // subtle form background
            this.BackColor = System.Drawing.Color.FromArgb(250, 250, 250);
        }

        private void SeedSampleData()
        {
            var catPhones = new Category("Teléfonos");
            var catLaptops = new Category("Portátiles");
            var catAccessories = new Category("Accesorios");
            var catChargers = new Category("Cargadores");
            catAccessories.G15_Subcategories.Add(catChargers);

            G15_manager.G15_AddCategory(catPhones);
            G15_manager.G15_AddCategory(catLaptops);
            G15_manager.G15_AddCategory(catAccessories);
            G15_manager.G15_AddCategory(catChargers);

            try
            {
                G15_manager.G15_AddProduct(new Product("XPhone 10", catPhones, 799.99m, 10));
                G15_manager.G15_AddProduct(new Product("LapPro 15", catLaptops, 1199.50m, 5));
                G15_manager.G15_AddProduct(new Product("USB-C Charger", catChargers, 19.99m, 30));
            }
            catch (Exception)
            {
                // ignore seeding errors
            }
        }

        private void RefreshCategoryList()
        {
            G15_cmbCategory.Items.Clear();
            foreach (var c in G15_manager.G15_Categories)
                G15_cmbCategory.Items.Add(c);
            if (G15_cmbCategory.Items.Count > 0) G15_cmbCategory.SelectedIndex = 0;
            G15_cmbCategory.DisplayMember = "G15_Name";
        }

        private void RefreshProductList(bool sortedAsc = true)
        {
            G15_lstProducts.Items.Clear();
            var search = G15_txtBuscar.Text;
            var list = G15_manager.G15_SearchByName(search);
            if (sortedAsc)
                list = G15_manager.G15_GetSortedByPrice(true).FindAll(p => list.Contains(p));
            else
                list = G15_manager.G15_GetSortedByPrice(false).FindAll(p => list.Contains(p));

            foreach (var p in list)
                G15_lstProducts.Items.Add(p);
        }

        private void G15_btnAgregar_Click(object sender, EventArgs e)
        {
            try
            {
                var name = G15_txtNombre.Text.Trim();
                var cat = G15_cmbCategory.SelectedItem as Category;
                var price = G15_numPrecio.Value;
                var qty = (int)G15_numCantidad.Value;

                var p = new Product(name, cat, price, qty);
                G15_manager.G15_AddProduct(p);
                RefreshProductList();
                MessageBox.Show("Producto agregado correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al agregar producto: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void G15_btnAgregarCategoria_Click(object sender, EventArgs e)
        {
            var cName = G15_txtNuevaCategoria.Text.Trim();
            if (string.IsNullOrWhiteSpace(cName))
            {
                MessageBox.Show("Ingrese el nombre de la categoría.", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            var cat = new Category(cName);
            G15_manager.G15_AddCategory(cat);
            RefreshCategoryList();
            G15_txtNuevaCategoria.Clear();
        }

        private void G15_txtBuscar_TextChanged(object sender, EventArgs e)
        {
            RefreshProductList();
        }

        private void G15_btnOrdenAsc_Click(object sender, EventArgs e)
        {
            RefreshProductList(sortedAsc: true);
        }

        private void G15_btnOrdenDesc_Click(object sender, EventArgs e)
        {
            RefreshProductList(sortedAsc: false);
        }

        private void G15_btnCalcularStock_Click(object sender, EventArgs e)
        {
            var cat = G15_cmbCategory.SelectedItem as Category;
            if (cat == null)
            {
                MessageBox.Show("Seleccione una categoría.", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            int total = G15_manager.G15_GetStockForCategoryRecursive(cat);
            G15_lblResultadoStock.Text = $"Stock total en '{cat.G15_Name}': {total}";
        }

        private void MainForm_Load(object sender, EventArgs e)
        {

        }

        private void listBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void listBox1_SelectedIndexChanged_1(object sender, EventArgs e)
        {

        }
    }
}