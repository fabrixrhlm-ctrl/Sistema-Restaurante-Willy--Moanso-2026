namespace CapaPresentacion
{
    partial class FrmConsultaAbastecimiento
    {
        private System.ComponentModel.IContainer components = null;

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
            this.pnlTitulo = new System.Windows.Forms.Panel();
            this.lblTitulo = new System.Windows.Forms.Label();
            this.grpFiltros = new System.Windows.Forms.GroupBox();
            this.lblReq = new System.Windows.Forms.Label();
            this.cboRequerimiento = new System.Windows.Forms.ComboBox();
            this.lblProveedor = new System.Windows.Forms.Label();
            this.cboProveedor = new System.Windows.Forms.ComboBox();
            this.lblDif = new System.Windows.Forms.Label();
            this.cboDiferencia = new System.Windows.Forms.ComboBox();
            this.btnConsultar = new System.Windows.Forms.Button();
            this.dgvResultados = new System.Windows.Forms.DataGridView();
            this.lblResumen = new System.Windows.Forms.Label();
            this.lblNota = new System.Windows.Forms.Label();
            this.btnSalir = new System.Windows.Forms.Button();
            this.pnlTitulo.SuspendLayout();
            this.grpFiltros.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvResultados)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlTitulo
            // 
            this.pnlTitulo.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(122)))), ((int)(((byte)(46)))), ((int)(((byte)(22)))));
            this.pnlTitulo.Controls.Add(this.lblTitulo);
            this.pnlTitulo.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTitulo.Location = new System.Drawing.Point(0, 0);
            this.pnlTitulo.Name = "pnlTitulo";
            this.pnlTitulo.Size = new System.Drawing.Size(960, 48);
            this.pnlTitulo.TabIndex = 0;
            // 
            // lblTitulo
            // 
            this.lblTitulo.AutoSize = true;
            this.lblTitulo.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblTitulo.ForeColor = System.Drawing.Color.White;
            this.lblTitulo.Location = new System.Drawing.Point(15, 12);
            this.lblTitulo.Name = "lblTitulo";
            this.lblTitulo.Size = new System.Drawing.Size(481, 32);
            this.lblTitulo.TabIndex = 0;
            this.lblTitulo.Text = "🛒Consultar abastecimiento🛒 (CUS-21)";
            // 
            // grpFiltros
            // 
            this.grpFiltros.Controls.Add(this.lblReq);
            this.grpFiltros.Controls.Add(this.cboRequerimiento);
            this.grpFiltros.Controls.Add(this.lblProveedor);
            this.grpFiltros.Controls.Add(this.cboProveedor);
            this.grpFiltros.Controls.Add(this.lblDif);
            this.grpFiltros.Controls.Add(this.cboDiferencia);
            this.grpFiltros.Controls.Add(this.btnConsultar);
            this.grpFiltros.Location = new System.Drawing.Point(20, 62);
            this.grpFiltros.Name = "grpFiltros";
            this.grpFiltros.Size = new System.Drawing.Size(920, 90);
            this.grpFiltros.TabIndex = 1;
            this.grpFiltros.TabStop = false;
            this.grpFiltros.Text = "  Filtros  ";
            // 
            // lblReq
            // 
            this.lblReq.AutoSize = true;
            this.lblReq.Location = new System.Drawing.Point(15, 33);
            this.lblReq.Name = "lblReq";
            this.lblReq.Size = new System.Drawing.Size(110, 20);
            this.lblReq.TabIndex = 2;
            this.lblReq.Text = "Requerimiento:";
            // 
            // cboRequerimiento
            // 
            this.cboRequerimiento.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboRequerimiento.FormattingEnabled = true;
            this.cboRequerimiento.Location = new System.Drawing.Point(105, 29);
            this.cboRequerimiento.Name = "cboRequerimiento";
            this.cboRequerimiento.Size = new System.Drawing.Size(205, 28);
            this.cboRequerimiento.TabIndex = 3;
            // 
            // lblProveedor
            // 
            this.lblProveedor.AutoSize = true;
            this.lblProveedor.Location = new System.Drawing.Point(316, 33);
            this.lblProveedor.Name = "lblProveedor";
            this.lblProveedor.Size = new System.Drawing.Size(101, 20);
            this.lblProveedor.TabIndex = 4;
            this.lblProveedor.Text = "🚚Proveedor:";
            // 
            // cboProveedor
            // 
            this.cboProveedor.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboProveedor.FormattingEnabled = true;
            this.cboProveedor.Location = new System.Drawing.Point(425, 29);
            this.cboProveedor.Name = "cboProveedor";
            this.cboProveedor.Size = new System.Drawing.Size(230, 28);
            this.cboProveedor.TabIndex = 5;
            // 
            // lblDif
            // 
            this.lblDif.AutoSize = true;
            this.lblDif.Location = new System.Drawing.Point(675, 33);
            this.lblDif.Name = "lblDif";
            this.lblDif.Size = new System.Drawing.Size(86, 20);
            this.lblDif.TabIndex = 6;
            this.lblDif.Text = "Diferencias:";
            // 
            // cboDiferencia
            // 
            this.cboDiferencia.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboDiferencia.FormattingEnabled = true;
            this.cboDiferencia.Location = new System.Drawing.Point(750, 29);
            this.cboDiferencia.Name = "cboDiferencia";
            this.cboDiferencia.Size = new System.Drawing.Size(150, 28);
            this.cboDiferencia.TabIndex = 7;
            // 
            // btnConsultar
            // 
            this.btnConsultar.Location = new System.Drawing.Point(15, 56);
            this.btnConsultar.Name = "btnConsultar";
            this.btnConsultar.Size = new System.Drawing.Size(120, 26);
            this.btnConsultar.TabIndex = 8;
            this.btnConsultar.Text = "Consultar🔍";
            this.btnConsultar.UseVisualStyleBackColor = true;
            this.btnConsultar.Click += new System.EventHandler(this.btnConsultar_Click);
            // 
            // dgvResultados
            // 
            this.dgvResultados.AllowUserToAddRows = false;
            this.dgvResultados.AllowUserToDeleteRows = false;
            this.dgvResultados.AllowUserToResizeRows = false;
            this.dgvResultados.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvResultados.BackgroundColor = System.Drawing.Color.White;
            this.dgvResultados.ColumnHeadersHeight = 29;
            this.dgvResultados.Location = new System.Drawing.Point(20, 162);
            this.dgvResultados.MultiSelect = false;
            this.dgvResultados.Name = "dgvResultados";
            this.dgvResultados.ReadOnly = true;
            this.dgvResultados.RowHeadersVisible = false;
            this.dgvResultados.RowHeadersWidth = 51;
            this.dgvResultados.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvResultados.Size = new System.Drawing.Size(920, 340);
            this.dgvResultados.TabIndex = 9;
            // 
            // lblResumen
            // 
            this.lblResumen.AutoSize = true;
            this.lblResumen.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblResumen.Location = new System.Drawing.Point(20, 514);
            this.lblResumen.Name = "lblResumen";
            this.lblResumen.Size = new System.Drawing.Size(0, 23);
            this.lblResumen.TabIndex = 10;
            // 
            // lblNota
            // 
            this.lblNota.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(110)))), ((int)(((byte)(110)))), ((int)(((byte)(110)))));
            this.lblNota.Location = new System.Drawing.Point(20, 534);
            this.lblNota.Name = "lblNota";
            this.lblNota.Size = new System.Drawing.Size(780, 20);
            this.lblNota.TabIndex = 11;
            this.lblNota.Text = "Las cantidades provienen de requerimientos, compras y recepciones; no son un inve" +
    "ntario en tiempo real.";
            // 
            // btnSalir
            // 
            this.btnSalir.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnSalir.Location = new System.Drawing.Point(840, 508);
            this.btnSalir.Name = "btnSalir";
            this.btnSalir.Size = new System.Drawing.Size(100, 30);
            this.btnSalir.TabIndex = 12;
            this.btnSalir.Text = "Salir";
            this.btnSalir.UseVisualStyleBackColor = true;
            this.btnSalir.Click += new System.EventHandler(this.btnSalir_Click);
            // 
            // FrmConsultaAbastecimiento
            // 
            this.AcceptButton = this.btnConsultar;
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.White;
            this.CancelButton = this.btnSalir;
            this.ClientSize = new System.Drawing.Size(960, 566);
            this.Controls.Add(this.pnlTitulo);
            this.Controls.Add(this.grpFiltros);
            this.Controls.Add(this.dgvResultados);
            this.Controls.Add(this.lblResumen);
            this.Controls.Add(this.lblNota);
            this.Controls.Add(this.btnSalir);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.ForeColor = System.Drawing.Color.Black;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "FrmConsultaAbastecimiento";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Consultar abastecimiento (CUS-21)";
            this.Load += new System.EventHandler(this.FrmConsultaAbastecimiento_Load);
            this.pnlTitulo.ResumeLayout(false);
            this.pnlTitulo.PerformLayout();
            this.grpFiltros.ResumeLayout(false);
            this.grpFiltros.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvResultados)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel pnlTitulo;
        private System.Windows.Forms.Label lblTitulo;
        private System.Windows.Forms.GroupBox grpFiltros;
        private System.Windows.Forms.Label lblReq;
        private System.Windows.Forms.ComboBox cboRequerimiento;
        private System.Windows.Forms.Label lblProveedor;
        private System.Windows.Forms.ComboBox cboProveedor;
        private System.Windows.Forms.Label lblDif;
        private System.Windows.Forms.ComboBox cboDiferencia;
        private System.Windows.Forms.Button btnConsultar;
        private System.Windows.Forms.DataGridView dgvResultados;
        private System.Windows.Forms.Label lblResumen;
        private System.Windows.Forms.Label lblNota;
        private System.Windows.Forms.Button btnSalir;
    }
}
