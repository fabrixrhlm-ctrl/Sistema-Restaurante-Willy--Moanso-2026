namespace CapaPresentacion
{
    partial class FrmDiferencia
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
            this.lblPend = new System.Windows.Forms.Label();
            this.dgvDiferencias = new System.Windows.Forms.DataGridView();
            this.grpRegularizar = new System.Windows.Forms.GroupBox();
            this.lblMotivoTxt = new System.Windows.Forms.Label();
            this.lblMotivo = new System.Windows.Forms.Label();
            this.lblSolucion = new System.Windows.Forms.Label();
            this.txtSolucion = new System.Windows.Forms.TextBox();
            this.lblSustento = new System.Windows.Forms.Label();
            this.txtSustento = new System.Windows.Forms.TextBox();
            this.lblFechaReg = new System.Windows.Forms.Label();
            this.dtpFecha = new System.Windows.Forms.DateTimePicker();
            this.btnRegularizar = new System.Windows.Forms.Button();
            this.lblNotaReg = new System.Windows.Forms.Label();
            this.btnActualizar = new System.Windows.Forms.Button();
            this.btnSalir = new System.Windows.Forms.Button();
            this.pnlTitulo.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDiferencias)).BeginInit();
            this.grpRegularizar.SuspendLayout();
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
            this.lblTitulo.Size = new System.Drawing.Size(527, 32);
            this.lblTitulo.TabIndex = 0;
            this.lblTitulo.Text = "Regularizar diferencia de recepcion (CUS-11)";
            // 
            // lblPend
            // 
            this.lblPend.AutoSize = true;
            this.lblPend.Location = new System.Drawing.Point(20, 62);
            this.lblPend.Name = "lblPend";
            this.lblPend.Size = new System.Drawing.Size(253, 20);
            this.lblPend.TabIndex = 1;
            this.lblPend.Text = "Diferencias de recepcion pendientes:";
            // 
            // dgvDiferencias
            // 
            this.dgvDiferencias.AllowUserToAddRows = false;
            this.dgvDiferencias.AllowUserToDeleteRows = false;
            this.dgvDiferencias.AllowUserToResizeRows = false;
            this.dgvDiferencias.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvDiferencias.BackgroundColor = System.Drawing.Color.White;
            this.dgvDiferencias.ColumnHeadersHeight = 29;
            this.dgvDiferencias.Location = new System.Drawing.Point(20, 84);
            this.dgvDiferencias.MultiSelect = false;
            this.dgvDiferencias.Name = "dgvDiferencias";
            this.dgvDiferencias.ReadOnly = true;
            this.dgvDiferencias.RowHeadersVisible = false;
            this.dgvDiferencias.RowHeadersWidth = 51;
            this.dgvDiferencias.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvDiferencias.Size = new System.Drawing.Size(920, 200);
            this.dgvDiferencias.TabIndex = 2;
            this.dgvDiferencias.SelectionChanged += new System.EventHandler(this.dgvDiferencias_SelectionChanged);
            // 
            // grpRegularizar
            // 
            this.grpRegularizar.Controls.Add(this.lblMotivoTxt);
            this.grpRegularizar.Controls.Add(this.lblMotivo);
            this.grpRegularizar.Controls.Add(this.lblSolucion);
            this.grpRegularizar.Controls.Add(this.txtSolucion);
            this.grpRegularizar.Controls.Add(this.lblSustento);
            this.grpRegularizar.Controls.Add(this.txtSustento);
            this.grpRegularizar.Controls.Add(this.lblFechaReg);
            this.grpRegularizar.Controls.Add(this.dtpFecha);
            this.grpRegularizar.Controls.Add(this.btnRegularizar);
            this.grpRegularizar.Controls.Add(this.lblNotaReg);
            this.grpRegularizar.Location = new System.Drawing.Point(20, 296);
            this.grpRegularizar.Name = "grpRegularizar";
            this.grpRegularizar.Size = new System.Drawing.Size(920, 190);
            this.grpRegularizar.TabIndex = 3;
            this.grpRegularizar.TabStop = false;
            this.grpRegularizar.Text = "  Regularizacion  ";
            // 
            // lblMotivoTxt
            // 
            this.lblMotivoTxt.AutoSize = true;
            this.lblMotivoTxt.Location = new System.Drawing.Point(15, 30);
            this.lblMotivoTxt.Name = "lblMotivoTxt";
            this.lblMotivoTxt.Size = new System.Drawing.Size(131, 20);
            this.lblMotivoTxt.TabIndex = 4;
            this.lblMotivoTxt.Text = "Motivo registrado:";
            // 
            // lblMotivo
            // 
            this.lblMotivo.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblMotivo.Location = new System.Drawing.Point(130, 30);
            this.lblMotivo.Name = "lblMotivo";
            this.lblMotivo.Size = new System.Drawing.Size(770, 20);
            this.lblMotivo.TabIndex = 5;
            this.lblMotivo.Text = "-";
            // 
            // lblSolucion
            // 
            this.lblSolucion.AutoSize = true;
            this.lblSolucion.Location = new System.Drawing.Point(15, 62);
            this.lblSolucion.Name = "lblSolucion";
            this.lblSolucion.Size = new System.Drawing.Size(69, 20);
            this.lblSolucion.TabIndex = 6;
            this.lblSolucion.Text = "Solucion:";
            // 
            // txtSolucion
            // 
            this.txtSolucion.Location = new System.Drawing.Point(15, 84);
            this.txtSolucion.MaxLength = 250;
            this.txtSolucion.Multiline = true;
            this.txtSolucion.Name = "txtSolucion";
            this.txtSolucion.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtSolucion.Size = new System.Drawing.Size(420, 70);
            this.txtSolucion.TabIndex = 7;
            // 
            // lblSustento
            // 
            this.lblSustento.AutoSize = true;
            this.lblSustento.Location = new System.Drawing.Point(455, 62);
            this.lblSustento.Name = "lblSustento";
            this.lblSustento.Size = new System.Drawing.Size(166, 20);
            this.lblSustento.TabIndex = 8;
            this.lblSustento.Text = "Referencia del sustento:";
            // 
            // txtSustento
            // 
            this.txtSustento.Location = new System.Drawing.Point(455, 84);
            this.txtSustento.MaxLength = 60;
            this.txtSustento.Name = "txtSustento";
            this.txtSustento.Size = new System.Drawing.Size(250, 27);
            this.txtSustento.TabIndex = 9;
            // 
            // lblFechaReg
            // 
            this.lblFechaReg.AutoSize = true;
            this.lblFechaReg.Location = new System.Drawing.Point(720, 62);
            this.lblFechaReg.Name = "lblFechaReg";
            this.lblFechaReg.Size = new System.Drawing.Size(50, 20);
            this.lblFechaReg.TabIndex = 10;
            this.lblFechaReg.Text = "Fecha:";
            // 
            // dtpFecha
            // 
            this.dtpFecha.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpFecha.Location = new System.Drawing.Point(720, 84);
            this.dtpFecha.Name = "dtpFecha";
            this.dtpFecha.Size = new System.Drawing.Size(110, 27);
            this.dtpFecha.TabIndex = 11;
            // 
            // btnRegularizar
            // 
            this.btnRegularizar.Location = new System.Drawing.Point(455, 120);
            this.btnRegularizar.Name = "btnRegularizar";
            this.btnRegularizar.Size = new System.Drawing.Size(140, 34);
            this.btnRegularizar.TabIndex = 12;
            this.btnRegularizar.Text = "Regularizar";
            this.btnRegularizar.UseVisualStyleBackColor = true;
            this.btnRegularizar.Click += new System.EventHandler(this.btnRegularizar_Click);
            // 
            // lblNotaReg
            // 
            this.lblNotaReg.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(110)))), ((int)(((byte)(110)))), ((int)(((byte)(110)))));
            this.lblNotaReg.Location = new System.Drawing.Point(610, 120);
            this.lblNotaReg.Name = "lblNotaReg";
            this.lblNotaReg.Size = new System.Drawing.Size(300, 40);
            this.lblNotaReg.TabIndex = 13;
            this.lblNotaReg.Text = "La regularizacion no modifica cantidades; una reposicion se registra como nueva r" +
    "ecepcion.";
            // 
            // btnActualizar
            // 
            this.btnActualizar.Location = new System.Drawing.Point(20, 498);
            this.btnActualizar.Name = "btnActualizar";
            this.btnActualizar.Size = new System.Drawing.Size(130, 30);
            this.btnActualizar.TabIndex = 14;
            this.btnActualizar.Text = "Actualizar lista";
            this.btnActualizar.UseVisualStyleBackColor = true;
            this.btnActualizar.Click += new System.EventHandler(this.btnActualizar_Click);
            // 
            // btnSalir
            // 
            this.btnSalir.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnSalir.Location = new System.Drawing.Point(840, 498);
            this.btnSalir.Name = "btnSalir";
            this.btnSalir.Size = new System.Drawing.Size(100, 30);
            this.btnSalir.TabIndex = 15;
            this.btnSalir.Text = "Salir";
            this.btnSalir.UseVisualStyleBackColor = true;
            this.btnSalir.Click += new System.EventHandler(this.btnSalir_Click);
            // 
            // FrmDiferencia
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.White;
            this.CancelButton = this.btnSalir;
            this.ClientSize = new System.Drawing.Size(960, 550);
            this.Controls.Add(this.pnlTitulo);
            this.Controls.Add(this.lblPend);
            this.Controls.Add(this.dgvDiferencias);
            this.Controls.Add(this.grpRegularizar);
            this.Controls.Add(this.btnActualizar);
            this.Controls.Add(this.btnSalir);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.ForeColor = System.Drawing.Color.Black;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "FrmDiferencia";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Regularizar diferencia de recepcion (CUS-11)";
            this.Load += new System.EventHandler(this.FrmDiferencia_Load);
            this.pnlTitulo.ResumeLayout(false);
            this.pnlTitulo.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDiferencias)).EndInit();
            this.grpRegularizar.ResumeLayout(false);
            this.grpRegularizar.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel pnlTitulo;
        private System.Windows.Forms.Label lblTitulo;
        private System.Windows.Forms.Label lblPend;
        private System.Windows.Forms.DataGridView dgvDiferencias;
        private System.Windows.Forms.GroupBox grpRegularizar;
        private System.Windows.Forms.Label lblMotivoTxt;
        private System.Windows.Forms.Label lblMotivo;
        private System.Windows.Forms.Label lblSolucion;
        private System.Windows.Forms.TextBox txtSolucion;
        private System.Windows.Forms.Label lblSustento;
        private System.Windows.Forms.TextBox txtSustento;
        private System.Windows.Forms.Label lblFechaReg;
        private System.Windows.Forms.DateTimePicker dtpFecha;
        private System.Windows.Forms.Button btnRegularizar;
        private System.Windows.Forms.Label lblNotaReg;
        private System.Windows.Forms.Button btnActualizar;
        private System.Windows.Forms.Button btnSalir;
    }
}
