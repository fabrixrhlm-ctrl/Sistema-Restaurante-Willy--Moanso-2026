using System;
using System.Drawing;
using System.Drawing.Printing;
using System.Windows.Forms;
using CapaEntidad;
using CapaLogicaNegocio;

namespace CapaPresentacion
{
    /// <summary>
    /// Registrar cobro (CUS-06 / RF-03) con el calculo de saldo CUS-22, que se
    /// ejecuta siempre al seleccionar el pedido. El vuelto no es ingreso y
    /// Yape se verifica manualmente.
    /// </summary>
    public partial class FrmCobro : Form
    {
        public FrmCobro()
        {
            InitializeComponent();
            nudRecibido.ValueChanged += new EventHandler(CalcularVuelto);
            nudImporte.ValueChanged += new EventHandler(CalcularVuelto);
        }

        private void FrmCobro_Load(object sender, EventArgs e)
        {
            try
            {
                cboMedio.Items.Add("EFECTIVO");
                cboMedio.Items.Add("YAPE");
                cboMedio.SelectedIndex = 0;
                Listar();
            }
            catch (Exception ex)
            {
                Util.Error(ex);
            }
        }

        /// <summary>B1: pedidos por cobrar (mesa entregada o para llevar confirmado).</summary>
        private void Listar()
        {
            dgvPedidos.DataSource = null;
            dgvPedidos.DataSource = logPedido.Instancia.ListarPedidosPorCobrar();
            Util.FormatearGrilla(dgvPedidos, "idPedido", "modalidad", "mesa", "estPago", "total", "saldo");
            Util.FormatoMoneda(dgvPedidos, "total", "saldo");
            Util.Encabezado(dgvPedidos, "idPedido", "Nro.");
            Util.Encabezado(dgvPedidos, "estPago", "Estado de pago");
            Util.Encabezado(dgvPedidos, "total", "Total (S/)");
            Util.Encabezado(dgvPedidos, "saldo", "Saldo (S/)");
            MostrarSeleccion();
        }

        private entPedido Seleccionado()
        {
            return dgvPedidos.CurrentRow == null
                ? null
                : dgvPedidos.CurrentRow.DataBoundItem as entPedido;
        }

        private void dgvPedidos_SelectionChanged(object sender, EventArgs e)
        {
            MostrarSeleccion();
        }

        /// <summary>B2 y CUS-22: muestra consumo completo, total, pagos y saldo.</summary>
        private void MostrarSeleccion()
        {
            entPedido p = Seleccionado();

            if (p == null)
            {
                dgvDetalle.DataSource = null;
                dgvPagos.DataSource = null;
                lblTotal.Text = "0.00";
                lblPagado.Text = "0.00";
                lblSaldo.Text = "0.00";
                lblVuelto.Text = "0.00";
                grpCobro.Enabled = false;
                return;
            }

            try
            {
                dgvDetalle.DataSource = logPedido.Instancia.ListarDetalle(p.idPedido);
                Util.FormatearGrilla(dgvDetalle, "producto", "tipoProducto", "cantidad",
                    "precioAplicado", "subtotal");
                Util.FormatoMoneda(dgvDetalle, "precioAplicado", "subtotal");
                Util.Encabezado(dgvDetalle, "tipoProducto", "Tipo");
                Util.Encabezado(dgvDetalle, "precioAplicado", "Precio (S/)");
                Util.Encabezado(dgvDetalle, "subtotal", "Subtotal (S/)");

                dgvPagos.DataSource = logPedido.Instancia.ListarPagos(p.idPedido);
                Util.FormatearGrilla(dgvPagos, "fecPago", "importe", "medioPago", "vuelto", "cajera");
                Util.FormatoMoneda(dgvPagos, "importe", "vuelto");
                Util.Encabezado(dgvPagos, "fecPago", "Fecha");
                Util.Encabezado(dgvPagos, "importe", "Importe (S/)");
                Util.Encabezado(dgvPagos, "medioPago", "Medio");
                Util.Encabezado(dgvPagos, "vuelto", "Vuelto (S/)");

                entSaldoPedido s = logPedido.Instancia.CalcularSaldo(p.idPedido);   // CUS-22
                lblTotal.Text = s.total.ToString("N2");
                lblPagado.Text = s.pagado.ToString("N2");
                lblSaldo.Text = s.saldo.ToString("N2");

                if (s.saldo <= 0)
                {
                    grpCobro.Enabled = false;   // A1 de CUS-22
                    Util.Informar("El pedido ya esta pagado.");
                    return;
                }

                grpCobro.Enabled = true;
                nudImporte.Maximum = s.saldo;
                nudImporte.Value = s.saldo;
                nudRecibido.Value = s.saldo;
                CalcularVuelto(null, EventArgs.Empty);
            }
            catch (Exception ex)
            {
                Util.Error(ex);
            }
        }

        private void cboMedio_SelectedIndexChanged(object sender, EventArgs e)
        {
            bool efectivo = Convert.ToString(cboMedio.SelectedItem) == "EFECTIVO";
            nudRecibido.Enabled = efectivo;
            lblRecibido.Enabled = efectivo;
            lblVuelto.Enabled = efectivo;
            lblVueltoTxt.Enabled = efectivo;
            txtReferencia.Enabled = !efectivo;
            lblReferencia.Enabled = !efectivo;
            lblNotaYape.Visible = !efectivo;
            CalcularVuelto(null, EventArgs.Empty);
        }

        /// <summary>B4: determina el vuelto; no se considera ingreso.</summary>
        private void CalcularVuelto(object sender, EventArgs e)
        {
            if (Convert.ToString(cboMedio.SelectedItem) != "EFECTIVO")
            {
                lblVuelto.Text = "0.00";
                return;
            }

            decimal vuelto = nudRecibido.Value - nudImporte.Value;
            lblVuelto.Text = (vuelto > 0 ? vuelto : 0).ToString("N2");
        }

        /// <summary>B5-B6: confirma el cobro; un pago parcial deja el saldo pendiente (A3).</summary>
        private void btnCobrar_Click(object sender, EventArgs e)
        {
            entPedido p = Seleccionado();

            if (p == null)
            {
                return;
            }

            string medio = Convert.ToString(cboMedio.SelectedItem);

            if (!Util.Confirmar("Se verifico el pago de S/ " + nudImporte.Value.ToString("N2") +
                " con " + medio + "?"))
            {
                return;   // A1: pago no verificado, no se registra ingreso
            }

            try
            {
                entPago pago = new entPago();
                pago.idPedido = p.idPedido;
                pago.importe = nudImporte.Value;
                pago.medioPago = medio;
                pago.montoRecibido = nudRecibido.Value;
                pago.referencia = txtReferencia.Text.Trim();

                entSaldoPedido r = logPedido.Instancia.RegistrarCobro(pago);

                string mensaje = "Cobro registrado." + Environment.NewLine +
                    "Saldo pendiente: S/ " + r.saldo.ToString("N2");

                if (r.vuelto > 0)
                {
                    mensaje += Environment.NewLine + "Vuelto: S/ " + r.vuelto.ToString("N2");
                }

                if (r.saldo <= 0 && p.modalidad == "LLEVAR")
                {
                    mensaje += Environment.NewLine + "El pedido para llevar queda habilitado para preparacion.";
                }

                Util.Informar(mensaje);
                txtReferencia.Text = string.Empty;
                Listar();
            }
            catch (Exception ex)
            {
                Util.Error(ex);   // A2: revise el importe y el saldo pendiente
                MostrarSeleccion();
            }
        }

        private void btnActualizar_Click(object sender, EventArgs e)
        {
            try
            {
                Listar();
            }
            catch (Exception ex)
            {
                Util.Error(ex);
            }
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            Close();
        }


        private void btnImprimirPrecuenta_Click(object sender, EventArgs e)
        {
            entPedido p = Seleccionado();

            if (p == null)
            {
                Util.Informar("Seleccione un pedido para imprimir la precuenta.");
                return;
            }

            if (dgvDetalle.Rows.Count == 0)
            {
                Util.Informar("El pedido no tiene productos registrados.");
                return;
            }

            try
            {
                PrintDocument documento = new PrintDocument();

                documento.DocumentName = "Precuenta - Pedido " + p.idPedido;

                documento.PrintPage += delegate (object origen, PrintPageEventArgs ev)
                {
                    Graphics g = ev.Graphics;

                    float x = ev.MarginBounds.Left;
                    float y = ev.MarginBounds.Top;
                    float ancho = ev.MarginBounds.Width;

                    using (Font titulo = new Font("Arial", 15, FontStyle.Bold))
                    using (Font subtitulo = new Font("Arial", 10, FontStyle.Bold))
                    using (Font normal = new Font("Arial", 9))
                    using (Font negrita = new Font("Arial", 10, FontStyle.Bold))
                    using (Font pequeno = new Font("Arial", 8))
                    using (StringFormat centro = new StringFormat())
                    using (StringFormat derecha = new StringFormat())
                    {
                        centro.Alignment = StringAlignment.Center;
                        derecha.Alignment = StringAlignment.Far;

                        // ENCABEZADO
                        g.DrawString("RESTAURANTE DON WILLY",
                            titulo, Brushes.Black,
                            new RectangleF(x, y, ancho, 30), centro);

                        y += 35;

                        g.DrawString("PRECUENTA - DETALLE DE CONSUMO",
                            subtitulo, Brushes.Black,
                            new RectangleF(x, y, ancho, 20), centro);

                        y += 22;

                        g.DrawString("NO ES COMPROBANTE DE PAGO",
                            pequeno, Brushes.Black,
                            new RectangleF(x, y, ancho, 18), centro);

                        y += 30;

                        g.DrawLine(Pens.Black, x, y, x + ancho, y);
                        y += 10;

                        // DATOS DEL PEDIDO
                        g.DrawString("Pedido N°: " + p.idPedido,
                            negrita, Brushes.Black, x, y);

                        y += 20;

                        g.DrawString("Modalidad: " + p.modalidad,
                            normal, Brushes.Black, x, y);

                        y += 20;

                        if (p.modalidad == "MESA")
                        {
                            g.DrawString("Mesa: " + p.mesa,
                                normal, Brushes.Black, x, y);
                            y += 20;
                        }

                        g.DrawString("Fecha: " + DateTime.Now.ToString("dd/MM/yyyy HH:mm"),
                            normal, Brushes.Black, x, y);

                        y += 30;

                        g.DrawLine(Pens.Black, x, y, x + ancho, y);
                        y += 10;

                        // ENCABEZADOS DE PRODUCTOS
                        g.DrawString("PRODUCTO",
                            negrita, Brushes.Black, x, y);

                        g.DrawString("CANT.",
                            negrita, Brushes.Black, x + ancho * 0.55f, y);

                        g.DrawString("PRECIO",
                            negrita, Brushes.Black, x + ancho * 0.68f, y);

                        g.DrawString("TOTAL",
                            negrita, Brushes.Black,
                            new RectangleF(x + ancho * 0.82f, y,
                            ancho * 0.18f, 20), derecha);

                        y += 25;

                        g.DrawLine(Pens.Black, x, y, x + ancho, y);
                        y += 10;

                        // DETALLE DE PRODUCTOS
                        foreach (DataGridViewRow fila in dgvDetalle.Rows)
                        {
                            if (fila.IsNewRow)
                                continue;

                            string producto = Convert.ToString(
                                fila.Cells["producto"].Value);

                            string cantidad = Convert.ToString(
                                fila.Cells["cantidad"].Value);

                            string precio = Convert.ToDecimal(
                                fila.Cells["precioAplicado"].Value).ToString("N2");

                            string subtotal = Convert.ToDecimal(
                                fila.Cells["subtotal"].Value).ToString("N2");

                            g.DrawString(producto, normal,
                                Brushes.Black,
                                new RectangleF(x, y, ancho * 0.53f, 35));

                            g.DrawString(cantidad, normal,
                                Brushes.Black, x + ancho * 0.55f, y);

                            g.DrawString(precio, normal,
                                Brushes.Black, x + ancho * 0.68f, y);

                            g.DrawString(subtotal, normal,
                                Brushes.Black,
                                new RectangleF(x + ancho * 0.82f, y,
                                ancho * 0.18f, 20), derecha);

                            y += 25;
                        }

                        y += 10;

                        g.DrawLine(Pens.Black, x, y, x + ancho, y);
                        y += 15;

                        // RESUMEN
                        g.DrawString("TOTAL CONSUMO:",
                            negrita, Brushes.Black, x, y);

                        g.DrawString("S/ " + lblTotal.Text,
                            negrita, Brushes.Black,
                            new RectangleF(x, y, ancho, 20), derecha);

                        y += 25;

                        g.DrawString("Pagado: S/ " + lblPagado.Text,
                            normal, Brushes.Black, x, y);

                        y += 20;

                        g.DrawString("Saldo pendiente: S/ " + lblSaldo.Text,
                            negrita, Brushes.Black, x, y);

                        y += 35;

                        g.DrawLine(Pens.Black, x, y, x + ancho, y);
                        y += 15;

                        // PIE DE PRECUENTA
                        g.DrawString("Por favor, verifique su consumo antes de pagar.",
                            pequeno, Brushes.Black,
                            new RectangleF(x, y, ancho, 20), centro);

                        y += 22;

                        g.DrawString("Gracias por su preferencia.",
                            normal, Brushes.Black,
                            new RectangleF(x, y, ancho, 20), centro);
                    }

                    ev.HasMorePages = false;
                };

                // VISTA PREVIA
                using (PrintPreviewDialog vista = new PrintPreviewDialog())
                {
                    vista.Document = documento;
                    vista.Width = 900;
                    vista.Height = 700;
                    vista.ShowDialog(this);
                }
            }
            catch (Exception ex)
            {
                Util.Error(ex);
            }
        }

    }
}
