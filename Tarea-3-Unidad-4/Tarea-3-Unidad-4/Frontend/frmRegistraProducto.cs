using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;
using Tarea_3_Unidad_4.Backend;
using Tarea_3_Unidad_4.Pojo;

namespace Tarea_3_Unidad_4.Frontend
{
    public partial class frmRegistraProducto : Form
    {
        public frmRegistraProducto()
        {
            InitializeComponent();
            aplicarEstilo();
            cmbCategoria.SelectedItem = "No especificada"; 
        }

        private void btnRegistrar_Click(object sender, EventArgs e)
        {
            if (!validaRegistro()) return;
            clsDaoProductos dao = new clsDaoProductos();
            clsProducto producto = new clsProducto();
            try
            {
                //Obtiene los datos del producto a registrar
                producto.codigoBar = txtCodigo.Text.Trim();
                producto.nombre = txtNombre.Text.Trim();
                producto.descripcion = String.IsNullOrEmpty(txtDescripcion.Text.Trim()) ? "" : txtDescripcion.Text.Trim();
                producto.fecha_cad = mtcCaducidad.SelectionEnd;
                producto.precio = nudPrecio.Value;
                producto.existencia = (int)nudExistencia.Value;
                producto.categoria = cmbCategoria.SelectedItem.ToString();

                //Se registra el producto y muestra un mensaje de registro exitoso
                if (dao.registrarProducto(producto))
                {
                    MessageBox.Show(
                        "El producto fue registrado correctamente.",
                        "Registro exitoso",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information
                    );
                    this.Close();
                    this.Dispose(); 
                }
                else
                {
                    //Si no se registra, se le notifica al usuario
                    MessageBox.Show(
                        "Hubo un error inesperado al registrar el producto.\nPor favor, inténtelo nuevamente.",
                        "Error",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error
                     );
                }
            }
            //Se maneja cualquier excepción que pudiera surgir por el uso del dao
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message + ".\nPor favor, inténtelo nuevamente.",
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );

            }
        }

        #region Validaciones
        private bool validaCodigoBarra()
        {
            string patron = "[0-9]+";
            if (String.IsNullOrEmpty(txtCodigo.Text.Trim()))
            {
                errCodigo.SetError(txtCodigo, "El producto debe tener un código de barra");
                return false;
            }
            else if (!Regex.IsMatch(txtCodigo.Text.Trim(), patron) && txtCodigo.Text.Trim().Length <= 13)
            {
                errCodigo.SetError(txtCodigo, "El código de barras debe estar compuesto solo de números");
                return false;
            }
            else if (Regex.IsMatch(txtCodigo.Text.Trim(), patron) && txtCodigo.Text.Trim().Length > 13)
            {
                errCodigo.SetError(txtCodigo, "El código de barras debe tener a lo sumo 13 digitos");
                return false;
            }
            errCodigo.Clear();
            return true;
        }

        private bool validaNombre()
        {
            if (String.IsNullOrEmpty(txtNombre.Text.Trim()))
            {
                errNombre.SetError(txtNombre, "El producto debe tener un nombre");
                return false;
            }
            else if (5 <= txtNombre.Text.Trim().Length && txtNombre.Text.Trim().Length <= 60)
            {
                errNombre.SetError(txtNombre, "El nombre debe tener entre 5 y 60 caracteres");
            }
            errNombre.Clear();
            return true;
        }

        private bool validaDescripcion()
        {
            if(!String.IsNullOrEmpty(txtDescripcion.Text.Trim()) && txtDescripcion.Text.Length>61)
            {
                errDescripcion.SetError(txtDescripcion, "La descripción debe tener menos de 60 caracteres"); 
                return false;
            }
            errDescripcion.Clear();
            return true; 
        }

        private bool validaRegistro()
        {
            return validaCodigoBarra() && validaNombre() && validaDescripcion();
        }



        #endregion


        private void frmRegistraProducto_Load(object sender, EventArgs e)
        {
            btnRegistrar.Location= new Point((this.ClientSize.Width-btnRegistrar.Width)/2,btnRegistrar.Location.Y);
        }

        //Función que ayuda a evitar que se ingresen existencias de productos no validas
        private void nudExistencia_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true; // Cancela el carácter
            }
        }

        //Función que ayuda evitar que se ingresen precios no validos 
        private void nudPrecio_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && e.KeyChar != '.')
            {
                e.Handled = true; // Cancela el carácter
            }

            if (e.KeyChar == '.' &&
                ((sender as NumericUpDown).Text.Contains('.') || String.IsNullOrEmpty((sender as NumericUpDown).Text)))
            {
                e.Handled = true;
            }
        }

        //Aplica estilo al formulario
        private void aplicarEstilo()
        {
            
            Color colorFondo = ColorTranslator.FromHtml("#E6EEF5");
            Color colorCampo = ColorTranslator.FromHtml("#F8FBFF");
            Color colorTexto = ColorTranslator.FromHtml("#1C2635");
            Color colorEtiqueta = ColorTranslator.FromHtml("#2F4059");
            Color colorBorde = ColorTranslator.FromHtml("#4B6EA8");
            Color colorBoton = ColorTranslator.FromHtml("#4B6EA8");
            Color colorBotonHover = ColorTranslator.FromHtml("#3C5885");
            Color colorCalendario = ColorTranslator.FromHtml("#D2DFEC");

            // Fondo 
            this.BackColor = colorFondo;

            // Labels
            foreach (Control ctrl in this.Controls)
            {
                if (ctrl is Label lbl)
                {
                    
                    lbl.ForeColor = colorEtiqueta;
                    if (lbl.Name != "lblTitulo") {
                        lbl.Font = new Font("Segoe UI", 12, FontStyle.Bold);
                    }
                    
                }
            }

            // Campos de texto
            foreach (Control ctrl in this.Controls)
            {
                if (ctrl is TextBox txt)
                {
                    txt.BackColor = colorCampo;
                    txt.ForeColor = colorTexto;
                    txt.BorderStyle = BorderStyle.FixedSingle;
                }
                else if (ctrl is RichTextBox rtxt)
                {
                    rtxt.BackColor = colorCampo;
                    rtxt.ForeColor = colorTexto;
                    rtxt.BorderStyle = BorderStyle.FixedSingle;
                }
                else if (ctrl is NumericUpDown nud)
                {
                    nud.BackColor = colorCampo;
                    nud.ForeColor = colorTexto;
                }
            }

            
            mtcCaducidad.BackColor = colorCalendario;
            mtcCaducidad.TitleBackColor = colorBorde;
            mtcCaducidad.TitleForeColor = Color.White;
            mtcCaducidad.TrailingForeColor = Color.Gray;

            // Botón principal
            btnRegistrar.BackColor = colorBoton;
            btnRegistrar.ForeColor = Color.White;
            btnRegistrar.FlatStyle = FlatStyle.Flat;
            btnRegistrar.FlatAppearance.BorderSize = 0;
            btnRegistrar.Font = new Font("Segoe UI", 12, FontStyle.Bold);

            pcbRegistrar.Location=new Point(lblTitulo.Location.X+lblTitulo.Width+5,pcbRegistrar.Location.Y);
        }
    }
}
