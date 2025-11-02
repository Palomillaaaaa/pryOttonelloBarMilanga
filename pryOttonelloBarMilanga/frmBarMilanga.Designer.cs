namespace pryOttonelloBarMilanga
{
    partial class frmBarMilanga
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmBarMilanga));
            this.lblTitulo = new System.Windows.Forms.Label();
            this.dvgDatos = new System.Windows.Forms.DataGridView();
            this.Mozos = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Comidas = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.BebidasConAlcohol = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.BebidasSinAlcohol = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Postres = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.lblTotalGeneral = new System.Windows.Forms.Label();
            this.btnCerrar = new System.Windows.Forms.Button();
            this.btnValidarDatos = new System.Windows.Forms.Button();
            this.btnMozodelDia = new System.Windows.Forms.Button();
            this.btnTotales = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dvgDatos)).BeginInit();
            this.SuspendLayout();
            // 
            // lblTitulo
            // 
            this.lblTitulo.AutoSize = true;
            this.lblTitulo.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitulo.Location = new System.Drawing.Point(51, 74);
            this.lblTitulo.Name = "lblTitulo";
            this.lblTitulo.Size = new System.Drawing.Size(565, 29);
            this.lblTitulo.TabIndex = 0;
            this.lblTitulo.Text = "Ingrese los importes de venta por mozo y categoría:";
            // 
            // dvgDatos
            // 
            this.dvgDatos.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dvgDatos.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.Mozos,
            this.Comidas,
            this.BebidasConAlcohol,
            this.BebidasSinAlcohol,
            this.Postres});
            this.dvgDatos.Location = new System.Drawing.Point(54, 108);
            this.dvgDatos.Name = "dvgDatos";
            this.dvgDatos.RowHeadersWidth = 62;
            this.dvgDatos.Size = new System.Drawing.Size(816, 223);
            this.dvgDatos.TabIndex = 1;
            // 
            // Mozos
            // 
            this.Mozos.HeaderText = "Mozos";
            this.Mozos.MinimumWidth = 8;
            this.Mozos.Name = "Mozos";
            this.Mozos.Width = 150;
            // 
            // Comidas
            // 
            this.Comidas.HeaderText = "Comidas";
            this.Comidas.MinimumWidth = 8;
            this.Comidas.Name = "Comidas";
            this.Comidas.Width = 150;
            // 
            // BebidasConAlcohol
            // 
            this.BebidasConAlcohol.HeaderText = "Bebidas con Alcohol";
            this.BebidasConAlcohol.MinimumWidth = 8;
            this.BebidasConAlcohol.Name = "BebidasConAlcohol";
            this.BebidasConAlcohol.Width = 150;
            // 
            // BebidasSinAlcohol
            // 
            this.BebidasSinAlcohol.HeaderText = "Bebidas Sin Alcohol";
            this.BebidasSinAlcohol.MinimumWidth = 8;
            this.BebidasSinAlcohol.Name = "BebidasSinAlcohol";
            this.BebidasSinAlcohol.Width = 150;
            // 
            // Postres
            // 
            this.Postres.HeaderText = "Postres";
            this.Postres.MinimumWidth = 8;
            this.Postres.Name = "Postres";
            this.Postres.Width = 150;
            // 
            // lblTotalGeneral
            // 
            this.lblTotalGeneral.AutoSize = true;
            this.lblTotalGeneral.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTotalGeneral.Location = new System.Drawing.Point(51, 364);
            this.lblTotalGeneral.Name = "lblTotalGeneral";
            this.lblTotalGeneral.Size = new System.Drawing.Size(166, 29);
            this.lblTotalGeneral.TabIndex = 2;
            this.lblTotalGeneral.Text = "Total General:";
            this.lblTotalGeneral.Click += new System.EventHandler(this.label1_Click);
            // 
            // btnCerrar
            // 
            this.btnCerrar.Location = new System.Drawing.Point(758, 454);
            this.btnCerrar.Name = "btnCerrar";
            this.btnCerrar.Size = new System.Drawing.Size(112, 36);
            this.btnCerrar.TabIndex = 6;
            this.btnCerrar.Text = "Cerrar";
            this.btnCerrar.UseVisualStyleBackColor = true;
            this.btnCerrar.Click += new System.EventHandler(this.btnCerrar_Click);
            // 
            // btnValidarDatos
            // 
            this.btnValidarDatos.Location = new System.Drawing.Point(184, 417);
            this.btnValidarDatos.Name = "btnValidarDatos";
            this.btnValidarDatos.Size = new System.Drawing.Size(122, 45);
            this.btnValidarDatos.TabIndex = 4;
            this.btnValidarDatos.Text = "Validar Datos";
            this.btnValidarDatos.UseVisualStyleBackColor = true;
            this.btnValidarDatos.Click += new System.EventHandler(this.btnValidarDatos_Click);
            // 
            // btnMozodelDia
            // 
            this.btnMozodelDia.Location = new System.Drawing.Point(312, 417);
            this.btnMozodelDia.Name = "btnMozodelDia";
            this.btnMozodelDia.Size = new System.Drawing.Size(122, 45);
            this.btnMozodelDia.TabIndex = 5;
            this.btnMozodelDia.Text = "Mozo del Dia";
            this.btnMozodelDia.UseVisualStyleBackColor = true;
            // 
            // btnTotales
            // 
            this.btnTotales.Location = new System.Drawing.Point(56, 417);
            this.btnTotales.Name = "btnTotales";
            this.btnTotales.Size = new System.Drawing.Size(122, 45);
            this.btnTotales.TabIndex = 3;
            this.btnTotales.Text = "Totales";
            this.btnTotales.UseVisualStyleBackColor = true;
            this.btnTotales.Click += new System.EventHandler(this.btnTotales_Click);
            // 
            // frmBarMilanga
            // 
            this.ClientSize = new System.Drawing.Size(918, 514);
            this.Controls.Add(this.btnTotales);
            this.Controls.Add(this.btnMozodelDia);
            this.Controls.Add(this.btnValidarDatos);
            this.Controls.Add(this.btnCerrar);
            this.Controls.Add(this.lblTotalGeneral);
            this.Controls.Add(this.dvgDatos);
            this.Controls.Add(this.lblTitulo);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "frmBarMilanga";
            this.Text = "Bar Milanga";
            this.Load += new System.EventHandler(this.frmBarMilanga_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dvgDatos)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblTitulo;
        private System.Windows.Forms.DataGridView dvgDatos;
        private System.Windows.Forms.Label lblTotalGeneral;
        private System.Windows.Forms.Button btnCerrar;
        private System.Windows.Forms.Button btnValidarDatos;
        private System.Windows.Forms.Button btnMozodelDia;
        private System.Windows.Forms.Button btnTotales;
        private System.Windows.Forms.DataGridViewTextBoxColumn Mozos;
        private System.Windows.Forms.DataGridViewTextBoxColumn Comidas;
        private System.Windows.Forms.DataGridViewTextBoxColumn BebidasConAlcohol;
        private System.Windows.Forms.DataGridViewTextBoxColumn BebidasSinAlcohol;
        private System.Windows.Forms.DataGridViewTextBoxColumn Postres;
    }
}