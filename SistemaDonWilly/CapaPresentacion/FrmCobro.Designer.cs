namespace CapaPresentacion
{
    partial class FrmCobro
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
            this.lblPedidos = new System.Windows.Forms.Label();
            this.dgvPedidos = new System.Windows.Forms.DataGridView();
            this.lblDetalle = new System.Windows.Forms.Label();
            this.dgvDetalle = new System.Windows.Forms.DataGridView();
            this.lblPagos = new System.Windows.Forms.Label();
            this.dgvPagos = new System.Windows.Forms.DataGridView();
            this.grpSaldo = new System.Windows.Forms.GroupBox();
            this.lblTotalTxt = new System.Windows.Forms.Label();
            this.lblTotal = new System.Windows.Forms.Label();
            this.lblPagadoTxt = new System.Windows.Forms.Label();
            this.lblPagado = new System.Windows.Forms.Label();
            this.lblSaldoTxt = new System.Windows.Forms.Label();
            this.lblSaldo = new System.Windows.Forms.Label();
            this.grpCobro = new System.Windows.Forms.GroupBox();
            this.btnImprimirPrecuenta = new System.Windows.Forms.Button();
            this.lblMedio = new System.Windows.Forms.Label();
            this.cboMedio = new System.Windows.Forms.ComboBox();
            this.lblImporte = new System.Windows.Forms.Label();
            this.nudImporte = new System.Windows.Forms.NumericUpDown();
            this.lblRecibido = new System.Windows.Forms.Label();
            this.nudRecibido = new System.Windows.Forms.NumericUpDown();
            this.lblVueltoTxt = new System.Windows.Forms.Label();
            this.lblVuelto = new System.Windows.Forms.Label();
            this.lblReferencia = new System.Windows.Forms.Label();
            this.txtReferencia = new System.Windows.Forms.TextBox();
            this.lblNotaYape = new System.Windows.Forms.Label();
            this.btnCobrar = new System.Windows.Forms.Button();
            this.btnActualizar = new System.Windows.Forms.Button();
            this.btnSalir = new System.Windows.Forms.Button();
            this.pnlTitulo.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPedidos)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDetalle)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPagos)).BeginInit();
            this.grpSaldo.SuspendLayout();
            this.grpCobro.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudImporte)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudRecibido)).BeginInit();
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
            this.lblTitulo.Size = new System.Drawing.Size(407, 32);
            this.lblTitulo.TabIndex = 0;
            this.lblTitulo.Text = "Registrar cobro (CUS-06 / CUS-22)";
            // 
            // lblPedidos
            // 
            this.lblPedidos.AutoSize = true;
            this.lblPedidos.Location = new System.Drawing.Point(17, 61);
            this.lblPedidos.Name = "lblPedidos";
            this.lblPedidos.Size = new System.Drawing.Size(138, 20);
            this.lblPedidos.TabIndex = 1;
            this.lblPedidos.Text = "Pedidos por cobrar:";
            // 
            // dgvPedidos
            // 
            this.dgvPedidos.AllowUserToAddRows = false;
            this.dgvPedidos.AllowUserToDeleteRows = false;
            this.dgvPedidos.AllowUserToResizeRows = false;
            this.dgvPedidos.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvPedidos.BackgroundColor = System.Drawing.Color.White;
            this.dgvPedidos.ColumnHeadersHeight = 29;
            this.dgvPedidos.Location = new System.Drawing.Point(20, 84);
            this.dgvPedidos.MultiSelect = false;
            this.dgvPedidos.Name = "dgvPedidos";
            this.dgvPedidos.ReadOnly = true;
            this.dgvPedidos.RowHeadersVisible = false;
            this.dgvPedidos.RowHeadersWidth = 51;
            this.dgvPedidos.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvPedidos.Size = new System.Drawing.Size(560, 170);
            this.dgvPedidos.TabIndex = 2;
            this.dgvPedidos.SelectionChanged += new System.EventHandler(this.dgvPedidos_SelectionChanged);
            // 
            // lblDetalle
            // 
            this.lblDetalle.AutoSize = true;
            this.lblDetalle.Location = new System.Drawing.Point(17, 261);
            this.lblDetalle.Name = "lblDetalle";
            this.lblDetalle.Size = new System.Drawing.Size(268, 20);
            this.lblDetalle.TabIndex = 3;
            this.lblDetalle.Text = "Consumo del pedido (incluye bebidas):";
            // 
            // dgvDetalle
            // 
            this.dgvDetalle.AllowUserToAddRows = false;
            this.dgvDetalle.AllowUserToDeleteRows = false;
            this.dgvDetalle.AllowUserToResizeRows = false;
            this.dgvDetalle.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvDetalle.BackgroundColor = System.Drawing.Color.White;
            this.dgvDetalle.ColumnHeadersHeight = 29;
            this.dgvDetalle.Location = new System.Drawing.Point(20, 284);
            this.dgvDetalle.MultiSelect = false;
            this.dgvDetalle.Name = "dgvDetalle";
            this.dgvDetalle.ReadOnly = true;
            this.dgvDetalle.RowHeadersVisible = false;
            this.dgvDetalle.RowHeadersWidth = 51;
            this.dgvDetalle.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvDetalle.Size = new System.Drawing.Size(560, 150);
            this.dgvDetalle.TabIndex = 4;
            // 
            // lblPagos
            // 
            this.lblPagos.AutoSize = true;
            this.lblPagos.Location = new System.Drawing.Point(17, 441);
            this.lblPagos.Name = "lblPagos";
            this.lblPagos.Size = new System.Drawing.Size(129, 20);
            this.lblPagos.TabIndex = 5;
            this.lblPagos.Text = "Pagos registrados:";
            // 
            // dgvPagos
            // 
            this.dgvPagos.AllowUserToAddRows = false;
            this.dgvPagos.AllowUserToDeleteRows = false;
            this.dgvPagos.AllowUserToResizeRows = false;
            this.dgvPagos.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvPagos.BackgroundColor = System.Drawing.Color.White;
            this.dgvPagos.ColumnHeadersHeight = 29;
            this.dgvPagos.Location = new System.Drawing.Point(20, 464);
            this.dgvPagos.MultiSelect = false;
            this.dgvPagos.Name = "dgvPagos";
            this.dgvPagos.ReadOnly = true;
            this.dgvPagos.RowHeadersVisible = false;
            this.dgvPagos.RowHeadersWidth = 51;
            this.dgvPagos.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvPagos.Size = new System.Drawing.Size(560, 90);
            this.dgvPagos.TabIndex = 6;
            // 
            // grpSaldo
            // 
            this.grpSaldo.Controls.Add(this.lblTotalTxt);
            this.grpSaldo.Controls.Add(this.lblTotal);
            this.grpSaldo.Controls.Add(this.lblPagadoTxt);
            this.grpSaldo.Controls.Add(this.lblPagado);
            this.grpSaldo.Controls.Add(this.lblSaldoTxt);
            this.grpSaldo.Controls.Add(this.lblSaldo);
            this.grpSaldo.Location = new System.Drawing.Point(597, 48);
            this.grpSaldo.Name = "grpSaldo";
            this.grpSaldo.Size = new System.Drawing.Size(340, 130);
            this.grpSaldo.TabIndex = 7;
            this.grpSaldo.TabStop = false;
            this.grpSaldo.Text = "  Saldo del pedido (CUS-22)  ";
            // 
            // lblTotalTxt
            // 
            this.lblTotalTxt.AutoSize = true;
            this.lblTotalTxt.Location = new System.Drawing.Point(15, 32);
            this.lblTotalTxt.Name = "lblTotalTxt";
            this.lblTotalTxt.Size = new System.Drawing.Size(73, 20);
            this.lblTotalTxt.TabIndex = 8;
            this.lblTotalTxt.Text = "Total (S/):";
            // 
            // lblTotal
            // 
            this.lblTotal.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblTotal.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblTotal.Location = new System.Drawing.Point(215, 28);
            this.lblTotal.Name = "lblTotal";
            this.lblTotal.Size = new System.Drawing.Size(110, 24);
            this.lblTotal.TabIndex = 9;
            this.lblTotal.Text = "0.00";
            this.lblTotal.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblPagadoTxt
            // 
            this.lblPagadoTxt.AutoSize = true;
            this.lblPagadoTxt.Location = new System.Drawing.Point(15, 62);
            this.lblPagadoTxt.Name = "lblPagadoTxt";
            this.lblPagadoTxt.Size = new System.Drawing.Size(90, 20);
            this.lblPagadoTxt.TabIndex = 10;
            this.lblPagadoTxt.Text = "Pagado (S/):";
            // 
            // lblPagado
            // 
            this.lblPagado.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblPagado.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblPagado.Location = new System.Drawing.Point(215, 58);
            this.lblPagado.Name = "lblPagado";
            this.lblPagado.Size = new System.Drawing.Size(110, 24);
            this.lblPagado.TabIndex = 11;
            this.lblPagado.Text = "0.00";
            this.lblPagado.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblSaldoTxt
            // 
            this.lblSaldoTxt.AutoSize = true;
            this.lblSaldoTxt.Location = new System.Drawing.Point(15, 92);
            this.lblSaldoTxt.Name = "lblSaldoTxt";
            this.lblSaldoTxt.Size = new System.Drawing.Size(149, 20);
            this.lblSaldoTxt.TabIndex = 12;
            this.lblSaldoTxt.Text = "Saldo pendiente (S/):";
            // 
            // lblSaldo
            // 
            this.lblSaldo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblSaldo.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblSaldo.Location = new System.Drawing.Point(215, 88);
            this.lblSaldo.Name = "lblSaldo";
            this.lblSaldo.Size = new System.Drawing.Size(110, 24);
            this.lblSaldo.TabIndex = 13;
            this.lblSaldo.Text = "0.00";
            this.lblSaldo.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // grpCobro
            // 
            this.grpCobro.Controls.Add(this.btnImprimirPrecuenta);
            this.grpCobro.Controls.Add(this.lblMedio);
            this.grpCobro.Controls.Add(this.cboMedio);
            this.grpCobro.Controls.Add(this.lblImporte);
            this.grpCobro.Controls.Add(this.nudImporte);
            this.grpCobro.Controls.Add(this.lblRecibido);
            this.grpCobro.Controls.Add(this.nudRecibido);
            this.grpCobro.Controls.Add(this.lblVueltoTxt);
            this.grpCobro.Controls.Add(this.lblVuelto);
            this.grpCobro.Controls.Add(this.lblReferencia);
            this.grpCobro.Controls.Add(this.txtReferencia);
            this.grpCobro.Controls.Add(this.lblNotaYape);
            this.grpCobro.Controls.Add(this.btnCobrar);
            this.grpCobro.Location = new System.Drawing.Point(597, 188);
            this.grpCobro.Name = "grpCobro";
            this.grpCobro.Size = new System.Drawing.Size(340, 325);
            this.grpCobro.TabIndex = 14;
            this.grpCobro.TabStop = false;
            this.grpCobro.Text = "  Registrar cobro (CUS-06)  ";
            // 
            // btnImprimirPrecuenta
            // 
            this.btnImprimirPrecuenta.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnImprimirPrecuenta.ForeColor = System.Drawing.Color.Red;
            this.btnImprimirPrecuenta.Location = new System.Drawing.Point(15, 245);
            this.btnImprimirPrecuenta.Name = "btnImprimirPrecuenta";
            this.btnImprimirPrecuenta.Size = new System.Drawing.Size(310, 34);
            this.btnImprimirPrecuenta.TabIndex = 27;
            this.btnImprimirPrecuenta.Text = "🖨️ Imprimir Precuenta";
            this.btnImprimirPrecuenta.UseVisualStyleBackColor = true;
            this.btnImprimirPrecuenta.Click += new System.EventHandler(this.btnImprimirPrecuenta_Click);
            // 
            // lblMedio
            // 
            this.lblMedio.AutoSize = true;
            this.lblMedio.Location = new System.Drawing.Point(15, 36);
            this.lblMedio.Name = "lblMedio";
            this.lblMedio.Size = new System.Drawing.Size(115, 20);
            this.lblMedio.TabIndex = 15;
            this.lblMedio.Text = "Medio de pago:";
            // 
            // cboMedio
            // 
            this.cboMedio.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboMedio.FormattingEnabled = true;
            this.cboMedio.Location = new System.Drawing.Point(130, 32);
            this.cboMedio.Name = "cboMedio";
            this.cboMedio.Size = new System.Drawing.Size(195, 28);
            this.cboMedio.TabIndex = 16;
            this.cboMedio.SelectedIndexChanged += new System.EventHandler(this.cboMedio_SelectedIndexChanged);
            // 
            // lblImporte
            // 
            this.lblImporte.AutoSize = true;
            this.lblImporte.Location = new System.Drawing.Point(15, 72);
            this.lblImporte.Name = "lblImporte";
            this.lblImporte.Size = new System.Drawing.Size(124, 20);
            this.lblImporte.TabIndex = 17;
            this.lblImporte.Text = "Importe a cobrar:";
            // 
            // nudImporte
            // 
            this.nudImporte.DecimalPlaces = 2;
            this.nudImporte.Location = new System.Drawing.Point(139, 70);
            this.nudImporte.Maximum = new decimal(new int[] {
            9999900,
            0,
            0,
            131072});
            this.nudImporte.Name = "nudImporte";
            this.nudImporte.Size = new System.Drawing.Size(195, 27);
            this.nudImporte.TabIndex = 18;
            // 
            // lblRecibido
            // 
            this.lblRecibido.AutoSize = true;
            this.lblRecibido.Location = new System.Drawing.Point(15, 108);
            this.lblRecibido.Name = "lblRecibido";
            this.lblRecibido.Size = new System.Drawing.Size(115, 20);
            this.lblRecibido.TabIndex = 19;
            this.lblRecibido.Text = "Monto recibido:";
            // 
            // nudRecibido
            // 
            this.nudRecibido.DecimalPlaces = 2;
            this.nudRecibido.Location = new System.Drawing.Point(130, 104);
            this.nudRecibido.Maximum = new decimal(new int[] {
            9999900,
            0,
            0,
            131072});
            this.nudRecibido.Name = "nudRecibido";
            this.nudRecibido.Size = new System.Drawing.Size(195, 27);
            this.nudRecibido.TabIndex = 20;
            // 
            // lblVueltoTxt
            // 
            this.lblVueltoTxt.AutoSize = true;
            this.lblVueltoTxt.Location = new System.Drawing.Point(15, 144);
            this.lblVueltoTxt.Name = "lblVueltoTxt";
            this.lblVueltoTxt.Size = new System.Drawing.Size(83, 20);
            this.lblVueltoTxt.TabIndex = 21;
            this.lblVueltoTxt.Text = "Vuelto (S/):";
            // 
            // lblVuelto
            // 
            this.lblVuelto.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblVuelto.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblVuelto.Location = new System.Drawing.Point(215, 140);
            this.lblVuelto.Name = "lblVuelto";
            this.lblVuelto.Size = new System.Drawing.Size(110, 24);
            this.lblVuelto.TabIndex = 22;
            this.lblVuelto.Text = "0.00";
            this.lblVuelto.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblReferencia
            // 
            this.lblReferencia.AutoSize = true;
            this.lblReferencia.Location = new System.Drawing.Point(15, 180);
            this.lblReferencia.Name = "lblReferencia";
            this.lblReferencia.Size = new System.Drawing.Size(118, 20);
            this.lblReferencia.TabIndex = 23;
            this.lblReferencia.Text = "Referencia Yape:";
            // 
            // txtReferencia
            // 
            this.txtReferencia.Location = new System.Drawing.Point(130, 176);
            this.txtReferencia.MaxLength = 40;
            this.txtReferencia.Name = "txtReferencia";
            this.txtReferencia.Size = new System.Drawing.Size(195, 27);
            this.txtReferencia.TabIndex = 24;
            // 
            // lblNotaYape
            // 
            this.lblNotaYape.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(110)))), ((int)(((byte)(110)))), ((int)(((byte)(110)))));
            this.lblNotaYape.Location = new System.Drawing.Point(15, 208);
            this.lblNotaYape.Name = "lblNotaYape";
            this.lblNotaYape.Size = new System.Drawing.Size(310, 30);
            this.lblNotaYape.TabIndex = 25;
            this.lblNotaYape.Text = "El pago con Yape se verifica manualmente en caja.";
            // 
            // btnCobrar
            // 
            this.btnCobrar.Location = new System.Drawing.Point(15, 285);
            this.btnCobrar.Name = "btnCobrar";
            this.btnCobrar.Size = new System.Drawing.Size(310, 34);
            this.btnCobrar.TabIndex = 26;
            this.btnCobrar.Text = "Registrar pago";
            this.btnCobrar.UseVisualStyleBackColor = true;
            this.btnCobrar.Click += new System.EventHandler(this.btnCobrar_Click);
            // 
            // btnActualizar
            // 
            this.btnActualizar.Location = new System.Drawing.Point(597, 532);
            this.btnActualizar.Name = "btnActualizar";
            this.btnActualizar.Size = new System.Drawing.Size(164, 30);
            this.btnActualizar.TabIndex = 27;
            this.btnActualizar.Text = "🔄Actualizar lista";
            this.btnActualizar.UseVisualStyleBackColor = true;
            this.btnActualizar.Click += new System.EventHandler(this.btnActualizar_Click);
            // 
            // btnSalir
            // 
            this.btnSalir.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnSalir.Location = new System.Drawing.Point(837, 532);
            this.btnSalir.Name = "btnSalir";
            this.btnSalir.Size = new System.Drawing.Size(100, 30);
            this.btnSalir.TabIndex = 28;
            this.btnSalir.Text = "Salir";
            this.btnSalir.UseVisualStyleBackColor = true;
            this.btnSalir.Click += new System.EventHandler(this.btnSalir_Click);
            // 
            // FrmCobro
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.White;
            this.CancelButton = this.btnSalir;
            this.ClientSize = new System.Drawing.Size(960, 566);
            this.Controls.Add(this.pnlTitulo);
            this.Controls.Add(this.lblPedidos);
            this.Controls.Add(this.dgvPedidos);
            this.Controls.Add(this.lblDetalle);
            this.Controls.Add(this.dgvDetalle);
            this.Controls.Add(this.lblPagos);
            this.Controls.Add(this.dgvPagos);
            this.Controls.Add(this.grpSaldo);
            this.Controls.Add(this.grpCobro);
            this.Controls.Add(this.btnActualizar);
            this.Controls.Add(this.btnSalir);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.ForeColor = System.Drawing.Color.Black;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "FrmCobro";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Registrar cobro (CUS-06 / CUS-22)";
            this.Load += new System.EventHandler(this.FrmCobro_Load);
            this.pnlTitulo.ResumeLayout(false);
            this.pnlTitulo.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPedidos)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDetalle)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPagos)).EndInit();
            this.grpSaldo.ResumeLayout(false);
            this.grpSaldo.PerformLayout();
            this.grpCobro.ResumeLayout(false);
            this.grpCobro.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudImporte)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudRecibido)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel pnlTitulo;
        private System.Windows.Forms.Label lblTitulo;
        private System.Windows.Forms.Label lblPedidos;
        private System.Windows.Forms.DataGridView dgvPedidos;
        private System.Windows.Forms.Label lblDetalle;
        private System.Windows.Forms.DataGridView dgvDetalle;
        private System.Windows.Forms.Label lblPagos;
        private System.Windows.Forms.DataGridView dgvPagos;
        private System.Windows.Forms.GroupBox grpSaldo;
        private System.Windows.Forms.Label lblTotalTxt;
        private System.Windows.Forms.Label lblTotal;
        private System.Windows.Forms.Label lblPagadoTxt;
        private System.Windows.Forms.Label lblPagado;
        private System.Windows.Forms.Label lblSaldoTxt;
        private System.Windows.Forms.Label lblSaldo;
        private System.Windows.Forms.GroupBox grpCobro;
        private System.Windows.Forms.Label lblMedio;
        private System.Windows.Forms.ComboBox cboMedio;
        private System.Windows.Forms.Label lblImporte;
        private System.Windows.Forms.NumericUpDown nudImporte;
        private System.Windows.Forms.Label lblRecibido;
        private System.Windows.Forms.NumericUpDown nudRecibido;
        private System.Windows.Forms.Label lblVueltoTxt;
        private System.Windows.Forms.Label lblVuelto;
        private System.Windows.Forms.Label lblReferencia;
        private System.Windows.Forms.TextBox txtReferencia;
        private System.Windows.Forms.Label lblNotaYape;
        private System.Windows.Forms.Button btnCobrar;
        private System.Windows.Forms.Button btnActualizar;
        private System.Windows.Forms.Button btnSalir;
        private System.Windows.Forms.Button btnImprimirPrecuenta;
    }
}
