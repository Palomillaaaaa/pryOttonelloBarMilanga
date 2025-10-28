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
            this.lblTitulo = new System.Windows.Forms.Label();
            this.dvgDatos = new System.Windows.Forms.DataGridView();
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
            this.lblTitulo.Size = new System.Drawing.Size(350, 18);
            this.lblTitulo.TabIndex = 0;
            this.lblTitulo.Text = "Ingrese los importes de venta por mozo y categoría:";
            // 
            // dvgDatos
            // 
            this.dvgDatos.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dvgDatos.Location = new System.Drawing.Point(54, 108);
            this.dvgDatos.Name = "dvgDatos";
            this.dvgDatos.Size = new System.Drawing.Size(581, 223);
            this.dvgDatos.TabIndex = 2;
            // 
            // lblTotalGeneral
            // 
            this.lblTotalGeneral.AutoSize = true;
            this.lblTotalGeneral.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTotalGeneral.Location = new System.Drawing.Point(51, 364);
            this.lblTotalGeneral.Name = "lblTotalGeneral";
            this.lblTotalGeneral.Size = new System.Drawing.Size(101, 18);
            this.lblTotalGeneral.TabIndex = 3;
            this.lblTotalGeneral.Text = "Total General:";
            this.lblTotalGeneral.Click += new System.EventHandler(this.label1_Click);
            // 
            // btnCerrar
            // 
            this.btnCerrar.Location = new System.Drawing.Point(100, 417);
            this.btnCerrar.Name = "btnCerrar";
            this.btnCerrar.Size = new System.Drawing.Size(122, 45);
            this.btnCerrar.TabIndex = 4;
            this.btnCerrar.Text = "Cerrar";
            this.btnCerrar.UseVisualStyleBackColor = true;
            // 
            // btnValidarDatos
            // 
            this.btnValidarDatos.Location = new System.Drawing.Point(238, 417);
            this.btnValidarDatos.Name = "btnValidarDatos";
            this.btnValidarDatos.Size = new System.Drawing.Size(122, 45);
            this.btnValidarDatos.TabIndex = 5;
            this.btnValidarDatos.Text = "Validar Datos";
            this.btnValidarDatos.UseVisualStyleBackColor = true;
            // 
            // btnMozodelDia
            // 
            this.btnMozodelDia.Location = new System.Drawing.Point(376, 417);
            this.btnMozodelDia.Name = "btnMozodelDia";
            this.btnMozodelDia.Size = new System.Drawing.Size(122, 45);
            this.btnMozodelDia.TabIndex = 6;
            this.btnMozodelDia.Text = "Mozo del Dia";
            this.btnMozodelDia.UseVisualStyleBackColor = true;
            // 
            // btnTotales
            // 
            this.btnTotales.Location = new System.Drawing.Point(514, 417);
            this.btnTotales.Name = "btnTotales";
            this.btnTotales.Size = new System.Drawing.Size(122, 45);
            this.btnTotales.TabIndex = 7;
            this.btnTotales.Text = "Totales";
            this.btnTotales.UseVisualStyleBackColor = true;
            // 
            // frmBarMilanga
            // 
            this.ClientSize = new System.Drawing.Size(770, 486);
            this.Controls.Add(this.btnTotales);
            this.Controls.Add(this.btnMozodelDia);
            this.Controls.Add(this.btnValidarDatos);
            this.Controls.Add(this.btnCerrar);
            this.Controls.Add(this.lblTotalGeneral);
            this.Controls.Add(this.dvgDatos);
            this.Controls.Add(this.lblTitulo);
            this.Name = "frmBarMilanga";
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
    }
}