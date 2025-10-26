namespace G15_InventoryApp_Modern
{
    partial class MainForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        // Controls
        private System.Windows.Forms.TextBox G15_txtNombre;
        private System.Windows.Forms.ComboBox G15_cmbCategory;
        private System.Windows.Forms.NumericUpDown G15_numPrecio;
        private System.Windows.Forms.NumericUpDown G15_numCantidad;
        private System.Windows.Forms.Button G15_btnAgregar;
        private System.Windows.Forms.TextBox G15_txtBuscar;
        private System.Windows.Forms.Button G15_btnOrdenAsc;
        private System.Windows.Forms.Button G15_btnOrdenDesc;
        private System.Windows.Forms.TextBox G15_txtNuevaCategoria;
        private System.Windows.Forms.Button G15_btnAgregarCategoria;
        private System.Windows.Forms.Button G15_btnCalcularStock;
        private System.Windows.Forms.Label G15_lblResultadoStock;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.G15_txtNombre = new System.Windows.Forms.TextBox();
            this.G15_cmbCategory = new System.Windows.Forms.ComboBox();
            this.G15_numPrecio = new System.Windows.Forms.NumericUpDown();
            this.G15_numCantidad = new System.Windows.Forms.NumericUpDown();
            this.G15_btnAgregar = new System.Windows.Forms.Button();
            this.G15_txtBuscar = new System.Windows.Forms.TextBox();
            this.G15_btnOrdenAsc = new System.Windows.Forms.Button();
            this.G15_btnOrdenDesc = new System.Windows.Forms.Button();
            this.G15_txtNuevaCategoria = new System.Windows.Forms.TextBox();
            this.G15_btnAgregarCategoria = new System.Windows.Forms.Button();
            this.G15_btnCalcularStock = new System.Windows.Forms.Button();
            this.G15_lblResultadoStock = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.G15_lstProducts = new System.Windows.Forms.ListBox();
            ((System.ComponentModel.ISupportInitialize)(this.G15_numPrecio)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.G15_numCantidad)).BeginInit();
            this.SuspendLayout();
            // 
            // G15_txtNombre
            // 
            this.G15_txtNombre.Location = new System.Drawing.Point(130, 15);
            this.G15_txtNombre.Name = "G15_txtNombre";
            this.G15_txtNombre.Size = new System.Drawing.Size(220, 22);
            this.G15_txtNombre.TabIndex = 15;
            // 
            // G15_cmbCategory
            // 
            this.G15_cmbCategory.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.G15_cmbCategory.FormattingEnabled = true;
            this.G15_cmbCategory.Location = new System.Drawing.Point(130, 49);
            this.G15_cmbCategory.Name = "G15_cmbCategory";
            this.G15_cmbCategory.Size = new System.Drawing.Size(220, 24);
            this.G15_cmbCategory.TabIndex = 13;
            // 
            // G15_numPrecio
            // 
            this.G15_numPrecio.DecimalPlaces = 2;
            this.G15_numPrecio.Location = new System.Drawing.Point(130, 83);
            this.G15_numPrecio.Maximum = new decimal(new int[] {
            1000000,
            0,
            0,
            0});
            this.G15_numPrecio.Name = "G15_numPrecio";
            this.G15_numPrecio.Size = new System.Drawing.Size(220, 22);
            this.G15_numPrecio.TabIndex = 11;
            // 
            // G15_numCantidad
            // 
            this.G15_numCantidad.Location = new System.Drawing.Point(130, 117);
            this.G15_numCantidad.Maximum = new decimal(new int[] {
            1000000,
            0,
            0,
            0});
            this.G15_numCantidad.Name = "G15_numCantidad";
            this.G15_numCantidad.Size = new System.Drawing.Size(220, 22);
            this.G15_numCantidad.TabIndex = 9;
            // 
            // G15_btnAgregar
            // 
            this.G15_btnAgregar.Location = new System.Drawing.Point(130, 150);
            this.G15_btnAgregar.Name = "G15_btnAgregar";
            this.G15_btnAgregar.Size = new System.Drawing.Size(220, 30);
            this.G15_btnAgregar.TabIndex = 8;
            this.G15_btnAgregar.Text = "Agregar producto";
            this.G15_btnAgregar.UseVisualStyleBackColor = true;
            this.G15_btnAgregar.Click += new System.EventHandler(this.G15_btnAgregar_Click);
            // 
            // G15_txtBuscar
            // 
            this.G15_txtBuscar.Location = new System.Drawing.Point(130, 200);
            this.G15_txtBuscar.Name = "G15_txtBuscar";
            this.G15_txtBuscar.Size = new System.Drawing.Size(220, 22);
            this.G15_txtBuscar.TabIndex = 6;
            this.G15_txtBuscar.TextChanged += new System.EventHandler(this.G15_txtBuscar_TextChanged);
            // 
            // G15_btnOrdenAsc
            // 
            this.G15_btnOrdenAsc.Location = new System.Drawing.Point(130, 235);
            this.G15_btnOrdenAsc.Name = "G15_btnOrdenAsc";
            this.G15_btnOrdenAsc.Size = new System.Drawing.Size(105, 28);
            this.G15_btnOrdenAsc.TabIndex = 5;
            this.G15_btnOrdenAsc.Text = "Ordenar precio ↑";
            this.G15_btnOrdenAsc.UseVisualStyleBackColor = true;
            this.G15_btnOrdenAsc.Click += new System.EventHandler(this.G15_btnOrdenAsc_Click);
            // 
            // G15_btnOrdenDesc
            // 
            this.G15_btnOrdenDesc.Location = new System.Drawing.Point(245, 235);
            this.G15_btnOrdenDesc.Name = "G15_btnOrdenDesc";
            this.G15_btnOrdenDesc.Size = new System.Drawing.Size(105, 28);
            this.G15_btnOrdenDesc.TabIndex = 4;
            this.G15_btnOrdenDesc.Text = "Ordenar precio ↓";
            this.G15_btnOrdenDesc.UseVisualStyleBackColor = true;
            this.G15_btnOrdenDesc.Click += new System.EventHandler(this.G15_btnOrdenDesc_Click);
            // 
            // G15_txtNuevaCategoria
            // 
            this.G15_txtNuevaCategoria.Location = new System.Drawing.Point(16, 285);
            this.G15_txtNuevaCategoria.Name = "G15_txtNuevaCategoria";
            this.G15_txtNuevaCategoria.Size = new System.Drawing.Size(274, 22);
            this.G15_txtNuevaCategoria.TabIndex = 3;
            // 
            // G15_btnAgregarCategoria
            // 
            this.G15_btnAgregarCategoria.Location = new System.Drawing.Point(300, 283);
            this.G15_btnAgregarCategoria.Name = "G15_btnAgregarCategoria";
            this.G15_btnAgregarCategoria.Size = new System.Drawing.Size(50, 26);
            this.G15_btnAgregarCategoria.TabIndex = 2;
            this.G15_btnAgregarCategoria.Text = "Añadir";
            this.G15_btnAgregarCategoria.UseVisualStyleBackColor = true;
            this.G15_btnAgregarCategoria.Click += new System.EventHandler(this.G15_btnAgregarCategoria_Click);
            // 
            // G15_btnCalcularStock
            // 
            this.G15_btnCalcularStock.Location = new System.Drawing.Point(16, 320);
            this.G15_btnCalcularStock.Name = "G15_btnCalcularStock";
            this.G15_btnCalcularStock.Size = new System.Drawing.Size(200, 28);
            this.G15_btnCalcularStock.TabIndex = 1;
            this.G15_btnCalcularStock.Text = "Calcular stock (categoría)";
            this.G15_btnCalcularStock.UseVisualStyleBackColor = true;
            this.G15_btnCalcularStock.Click += new System.EventHandler(this.G15_btnCalcularStock_Click);
            // 
            // G15_lblResultadoStock
            // 
            this.G15_lblResultadoStock.AutoSize = true;
            this.G15_lblResultadoStock.Location = new System.Drawing.Point(220, 326);
            this.G15_lblResultadoStock.Name = "G15_lblResultadoStock";
            this.G15_lblResultadoStock.Size = new System.Drawing.Size(0, 16);
            this.G15_lblResultadoStock.TabIndex = 0;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(16, 18);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(115, 16);
            this.label1.TabIndex = 16;
            this.label1.Text = "Nombre producto:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(16, 52);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(69, 16);
            this.label2.TabIndex = 14;
            this.label2.Text = "Categoría:";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(16, 86);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(49, 16);
            this.label3.TabIndex = 12;
            this.label3.Text = "Precio:";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(16, 120);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(64, 16);
            this.label4.TabIndex = 10;
            this.label4.Text = "Cantidad:";
            // 
            // G15_lstProducts
            // 
            this.G15_lstProducts.FormattingEnabled = true;
            this.G15_lstProducts.ItemHeight = 16;
            this.G15_lstProducts.Location = new System.Drawing.Point(356, 15);
            this.G15_lstProducts.Name = "G15_lstProducts";
            this.G15_lstProducts.Size = new System.Drawing.Size(382, 372);
            this.G15_lstProducts.TabIndex = 17;
            this.G15_lstProducts.SelectedIndexChanged += new System.EventHandler(this.listBox1_SelectedIndexChanged_1);
            // 
            // MainForm
            // 
            this.ClientSize = new System.Drawing.Size(784, 401);
            this.Controls.Add(this.G15_lstProducts);
            this.Controls.Add(this.G15_lblResultadoStock);
            this.Controls.Add(this.G15_btnCalcularStock);
            this.Controls.Add(this.G15_btnAgregarCategoria);
            this.Controls.Add(this.G15_txtNuevaCategoria);
            this.Controls.Add(this.G15_btnOrdenDesc);
            this.Controls.Add(this.G15_btnOrdenAsc);
            this.Controls.Add(this.G15_txtBuscar);
            this.Controls.Add(this.G15_btnAgregar);
            this.Controls.Add(this.G15_numCantidad);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.G15_numPrecio);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.G15_cmbCategory);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.G15_txtNombre);
            this.Controls.Add(this.label1);
            this.Name = "MainForm";
            this.Text = "G15 - Inventory App (MainForm)";
            this.Load += new System.EventHandler(this.MainForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.G15_numPrecio)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.G15_numCantidad)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ListBox G15_lstProducts;
    }
}