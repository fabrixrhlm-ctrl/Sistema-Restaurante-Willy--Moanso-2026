
using System;
using System.ComponentModel;
using System.Collections.Generic;
using System.Windows.Forms;
using CapaEntidad;
using CapaLogicaNegocio;

namespace CapaPresentacion
{
    /// <summary>
    /// Registrar solicitudes (CUS-01 / RF-01).
    /// Los pedidos se registran directamente como confirmados
    /// y pasan a preparación.
    /// </summary>
    public partial class FrmSolicitud : Form
    {
        private BindingList<entDetallePedido> _carrito =
            new BindingList<entDetallePedido>();

        private List<entProducto> _productos =
            new List<entProducto>();

        public FrmSolicitud()
        {
            InitializeComponent();
            rbMesa.CheckedChanged += ModalidadCambiada;
        }

        #region Carga

        private void FrmSolicitud_Load(object sender, EventArgs e)
        {
            try
            {
                // Cargar productos disponibles
                _productos = logProducto.Instancia.ListarDisponibles();

                cboProducto.DataSource = _productos;
                cboProducto.DisplayMember = "nombre";
                cboProducto.ValueMember = "idProducto";

                // Cargar mesas activas
                cboMesa.DataSource = logMesa.Instancia.ListarActivas();
                cboMesa.DisplayMember = "codigo";
                cboMesa.ValueMember = "idMesa";

                // Restringir modalidad según perfil
                bool soloCajera =
                    entSesion.TienePerfil(entSesion.PERFIL_CAJERA)
                    && !entSesion.TienePerfil(entSesion.PERFIL_MESERA);

                bool soloMesera =
                    entSesion.TienePerfil(entSesion.PERFIL_MESERA)
                    && !entSesion.TienePerfil(entSesion.PERFIL_CAJERA);

                if (soloCajera)
                {
                    rbLlevar.Checked = true;
                    rbMesa.Enabled = false;
                }
                else if (soloMesera)
                {
                    rbMesa.Checked = true;
                    rbLlevar.Enabled = false;
                }

                // Configurar detalle del pedido
                dgvCarrito.DataSource = _carrito;

                Util.FormatearGrilla(
                    dgvCarrito,
                    "producto",
                    "cantidad",
                    "precioAplicado",
                    "subtotal");

                Util.FormatoMoneda(
                    dgvCarrito,
                    "precioAplicado",
                    "subtotal");

                Util.Encabezado(
                    dgvCarrito,
                    "precioAplicado",
                    "Precio (S/)");

                Util.Encabezado(
                    dgvCarrito,
                    "subtotal",
                    "Subtotal (S/)");

                ModalidadCambiada(null, EventArgs.Empty);
                ActualizarTotal();
            }
            catch (Exception ex)
            {
                Util.Error(ex);
            }
        }

        #endregion

        #region Modalidad

        private void ModalidadCambiada(object sender, EventArgs e)
        {
            cboMesa.Enabled = rbMesa.Checked;
            lblMesa.Enabled = rbMesa.Checked;
        }

        #endregion

        #region Productos

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            entProducto p = cboProducto.SelectedItem as entProducto;

            if (p == null)
            {
                Util.Advertir("Seleccione un producto.");
                return;
            }

            int cantidad = (int)nudCantidad.Value;

            foreach (entDetallePedido existente in _carrito)
            {
                if (existente.idProducto == p.idProducto)
                {
                    existente.cantidad += cantidad;
                    _carrito.ResetBindings();
                    ActualizarTotal();
                    return;
                }
            }

            entDetallePedido d = new entDetallePedido();

            d.idProducto = p.idProducto;
            d.producto = p.nombre;
            d.tipoProducto = p.tipoProducto;
            d.cantidad = cantidad;
            d.precioAplicado = p.precio;

            _carrito.Add(d);
            ActualizarTotal();
        }

        private void btnQuitar_Click(object sender, EventArgs e)
        {
            if (dgvCarrito.CurrentRow == null)
            {
                Util.Advertir("Seleccione un producto para quitar.");
                return;
            }

            entDetallePedido detalle =
                dgvCarrito.CurrentRow.DataBoundItem as entDetallePedido;

            if (detalle != null)
            {
                _carrito.Remove(detalle);
                ActualizarTotal();
            }
        }

        #endregion

        #region Enviar a cocina

        private void btnEnviar_Click(object sender, EventArgs e)
        {
            try
            {
                if (_carrito.Count == 0)
                {
                    Util.Advertir("Agregue al menos un producto al pedido.");
                    return;
                }

                if (rbMesa.Checked &&
                    (cboMesa.SelectedValue == null || cboMesa.SelectedIndex < 0))
                {
                    Util.Advertir("Seleccione una mesa.");
                    return;
                }

                entPedido p = new entPedido();

                p.modalidad = rbMesa.Checked ? "MESA" : "LLEVAR";

                p.idMesa = rbMesa.Checked
                    ? Util.AEntero(cboMesa.SelectedValue)
                    : 0;

                p.detalles = new List<entDetallePedido>(_carrito);

                int numero = logPedido.Instancia.RegistrarSolicitud(p);

                Util.Informar(
                    "Pedido N.º " + numero +
                    " registrado y enviado a cocina.");

                Reiniciar();
            }
            catch (Exception ex)
            {
                Util.Error(ex);
            }
        }

        #endregion

        #region Cancelar y salir

        // Conservamos el nombre del evento anterior
        // para no romper la conexión del botón en el diseñador.
        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            if (_carrito.Count > 0)
            {
                if (!Util.Confirmar(
                    "¿Desea cancelar el registro y descartar los productos?"))
                {
                    return;
                }
            }

            Reiniciar();
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            Close();
        }

        #endregion

        #region Apoyo

        private void ActualizarTotal()
        {
            decimal total = 0;

            foreach (entDetallePedido d in _carrito)
            {
                total += d.subtotal;
            }

            lblTotal.Text = total.ToString("N2");
        }

        private void Reiniciar()
        {
            _carrito.Clear();

            nudCantidad.Value = 1;

            ActualizarTotal();

            ModalidadCambiada(null, EventArgs.Empty);
        }

        #endregion
    }
}
