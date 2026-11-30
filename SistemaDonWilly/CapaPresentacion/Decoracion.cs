using System;
using System.Drawing;
using System.Windows.Forms;

namespace CapaPresentacion
{
    /// <summary>
    /// Decoracion visual del sistema (colores, botones, menu, grillas).
    /// Solo cambia la apariencia: no mueve, redimensiona ni agrega controles,
    /// y no toca la logica de los formularios.
    /// </summary>
    internal static class Decoracion
    {
        // Paleta (misma linea de color que ya usa el sistema)
        public static readonly Color Primario = Util.ColorPrimario;             // marron Don Willy
        public static readonly Color PrimarioOscuro = Color.FromArgb(92, 32, 14);
        public static readonly Color Dorado = Color.FromArgb(201, 151, 63);
        public static readonly Color Crema = Util.ColorFondo;
        public static readonly Color CremaFoco = Color.FromArgb(255, 248, 230);
        public static readonly Color Seleccion = Color.FromArgb(232, 210, 190);
        public static readonly Color Lineas = Color.FromArgb(225, 215, 205);

        #region formularios

        /// <summary>Aplica la decoracion a un formulario y a todos sus controles.</summary>
        public static void Aplicar(Control raiz)
        {
            if (raiz == null)
            {
                return;
            }

            try
            {
                DecorarControl(raiz);

                foreach (Control hijo in raiz.Controls)
                {
                    Aplicar(hijo);
                }
            }
            catch
            {
                // La decoracion nunca debe impedir que se abra una pantalla.
            }
        }

        private static void DecorarControl(Control control)
        {
            if (control is Button)
            {
                DecorarBoton((Button)control);
            }
            else if (control is DataGridView)
            {
                DecorarGrilla((DataGridView)control);
            }
            else if (control is TextBox || control is ComboBox || control is NumericUpDown)
            {
                ResaltarAlEnfocar(control);
            }
        }

        /// <summary>
        /// Solo decora botones con el aspecto por defecto; los que ya tienen
        /// un color propio (verde, azul, rojo...) se respetan.
        /// </summary>
        private static void DecorarBoton(Button boton)
        {
            bool colorPorDefecto = boton.UseVisualStyleBackColor || boton.BackColor == SystemColors.Control;
            bool textoPorDefecto = boton.ForeColor == Color.Black || boton.ForeColor == SystemColors.ControlText;

            if (!colorPorDefecto || !textoPorDefecto)
            {
                return;
            }

            boton.UseVisualStyleBackColor = false;
            boton.FlatStyle = FlatStyle.Flat;
            boton.FlatAppearance.BorderSize = 1;
            boton.FlatAppearance.BorderColor = Primario;
            boton.FlatAppearance.MouseOverBackColor = Primario;
            boton.FlatAppearance.MouseDownBackColor = PrimarioOscuro;
            boton.BackColor = Color.White;
            boton.ForeColor = Primario;
            boton.Cursor = Cursors.Hand;

            // Texto blanco cuando el mouse pasa por encima
            boton.MouseEnter += delegate { boton.ForeColor = Color.White; };
            boton.MouseLeave += delegate { boton.ForeColor = Primario; };
        }

        private static void DecorarGrilla(DataGridView grilla)
        {
            grilla.BackgroundColor = Color.White;
            grilla.BorderStyle = BorderStyle.None;
            grilla.GridColor = Lineas;
            grilla.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            grilla.DefaultCellStyle.SelectionBackColor = Seleccion;
            grilla.DefaultCellStyle.SelectionForeColor = Color.Black;
            grilla.AlternatingRowsDefaultCellStyle.SelectionBackColor = Seleccion;
            grilla.AlternatingRowsDefaultCellStyle.SelectionForeColor = Color.Black;

            grilla.EnableHeadersVisualStyles = false;
            grilla.ColumnHeadersDefaultCellStyle.BackColor = Primario;
            grilla.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            grilla.ColumnHeadersDefaultCellStyle.SelectionBackColor = Primario;
            grilla.ColumnHeadersDefaultCellStyle.SelectionForeColor = Color.White;
            grilla.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
        }

        /// <summary>Pinta de crema suave el campo donde esta escribiendo el usuario.</summary>
        private static void ResaltarAlEnfocar(Control campo)
        {
            if (campo.BackColor != SystemColors.Window && campo.BackColor != Color.White)
            {
                return;
            }

            Color original = campo.BackColor;

            campo.Enter += delegate
            {
                if (campo.Enabled && !EsSoloLectura(campo))
                {
                    campo.BackColor = CremaFoco;
                }
            };
            campo.Leave += delegate { campo.BackColor = original; };
        }

        private static bool EsSoloLectura(Control campo)
        {
            TextBox texto = campo as TextBox;
            return texto != null && texto.ReadOnly;
        }

        #endregion formularios

        #region menu y barra de estado

        /// <summary>Colores del menu principal y de la barra de estado.</summary>
        public static void AplicarMenu(MenuStrip menu, StatusStrip barra)
        {
            try
            {
                ToolStripProfessionalRenderer renderer = new ToolStripProfessionalRenderer(new ColoresMenu());
                renderer.RoundedEdges = false;

                if (menu != null)
                {
                    menu.Renderer = renderer;
                    menu.BackColor = Crema;
                }

                if (barra != null)
                {
                    barra.Renderer = renderer;
                    barra.BackColor = Primario;
                    foreach (ToolStripItem item in barra.Items)
                    {
                        item.ForeColor = Color.White;
                    }
                }
            }
            catch
            {
                // Si algo falla se mantiene el aspecto original.
            }
        }

        private class ColoresMenu : ProfessionalColorTable
        {
            public override Color MenuStripGradientBegin { get { return Crema; } }
            public override Color MenuStripGradientEnd { get { return Crema; } }

            public override Color MenuItemSelected { get { return Seleccion; } }
            public override Color MenuItemBorder { get { return Dorado; } }
            public override Color MenuItemSelectedGradientBegin { get { return Seleccion; } }
            public override Color MenuItemSelectedGradientEnd { get { return Seleccion; } }
            public override Color MenuItemPressedGradientBegin { get { return Crema; } }
            public override Color MenuItemPressedGradientMiddle { get { return Crema; } }
            public override Color MenuItemPressedGradientEnd { get { return Crema; } }

            public override Color ToolStripDropDownBackground { get { return Color.White; } }
            public override Color ImageMarginGradientBegin { get { return Crema; } }
            public override Color ImageMarginGradientMiddle { get { return Crema; } }
            public override Color ImageMarginGradientEnd { get { return Crema; } }
            public override Color MenuBorder { get { return Primario; } }
            public override Color SeparatorDark { get { return Dorado; } }
            public override Color SeparatorLight { get { return Crema; } }

            public override Color StatusStripGradientBegin { get { return Primario; } }
            public override Color StatusStripGradientEnd { get { return Primario; } }
        }

        #endregion menu y barra de estado
    }
}
