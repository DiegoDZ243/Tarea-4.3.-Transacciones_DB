using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Tarea_3_Unidad_4.Backend;
using Tarea_3_Unidad_4.Pojo;

namespace Tarea_3_Unidad_4.Frontend
{
    public partial class frmDescontinuar : Form
    {
        private List<clsProducto> productosEscaneados=new List<clsProducto>(); 
        public frmDescontinuar()
        {
            InitializeComponent();
            agregarColor();
        }

        private void frmDescontinuar_Load(object sender, EventArgs e)
        {
            //Aplica un formato personalizado para mostrar los productos que se desean descontinuar
            gridDescontinuar.Rows.Clear();
            gridDescontinuar.AllowUserToAddRows = false;
            gridDescontinuar.AutoGenerateColumns = false;
            gridDescontinuar.Columns.Add("codigo_barra", "Codigo de Barra");
            gridDescontinuar.Columns.Add("nombre", "Nombre del Producto");
            gridDescontinuar.Columns.Add("fecha_cad", "Fecha de Caducidad");
            gridDescontinuar.Columns.Add("descripcion", "Descripción");
            gridDescontinuar.Columns.Add("precio", "Precio");
            gridDescontinuar.Columns.Add("categoria", "Categoría");
            gridDescontinuar.Columns.Add("existencia", "Existencia");

            //Configuración del formato del grid
            int ancho = 0;

            foreach (DataGridViewColumn columna in gridDescontinuar.Columns)
            {
                ancho += columna.Width;
            }
            gridDescontinuar.Width = ancho + 5;
            this.ClientSize = new Size(ancho + 30, this.ClientSize.Height);
            gridDescontinuar.Location = new Point((this.ClientSize.Width - gridDescontinuar.Width) / 2, gridDescontinuar.Location.Y);
            lblTitulo.Location = new Point((this.ClientSize.Width - lblTitulo.Width) / 2, lblTitulo.Location.Y);
            btnDescontinuar.Location=new Point((this.ClientSize.Width - btnDescontinuar.Width) /2, btnDescontinuar.Location.Y);
            txtCodigo.Location=new Point((this.ClientSize.Width -txtCodigo.Width) / 2, txtCodigo.Location.Y);
            lblCodigo.Location = new Point((txtCodigo.Location.X - lblCodigo.Width - 10), txtCodigo.Location.Y+5);
            pcbDescontinuar.Location=new Point(txtCodigo.Location.X+txtCodigo.Width+15, txtCodigo.Location.Y-15); 
        }

        private void txtCodigo_KeyPress(object sender, KeyPressEventArgs e)
        {
        }

        //Función que maneja la entrada de códigos de barras
        private void txtCodigo_KeyUp(object sender, KeyEventArgs e)
        {
            
            //Si se presiona enter y el text box no está vacío, se busca el código en la base de datos
            if (e.KeyCode == Keys.Enter && !String.IsNullOrEmpty(txtCodigo.Text.Trim()))
            {
                try
                {
                    clsDaoProductos dao = new clsDaoProductos();
                    clsProducto p = dao.obtenerProducto(txtCodigo.Text.Trim());
                    //Se asegura que el producto no haya sido escaneado previamente
                    if (productosEscaneados.Contains(p))
                    {

                        MessageBox.Show(
                            "El producto ya fue escaneado.",
                            "Error",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Error
                        );
                        return; 
                    }
                    //Se asegura que el producto no ha sido descontinuado anteriormente
                    if (p.descontinuado)
                    {

                        MessageBox.Show(
                            "El producto ya fue descontinuado.",
                            "Error",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Error
                        );
                        return;
                    }
                    //Se añade el producto a la lista de productos escaneados
                    productosEscaneados.Add(p);


                    //Y sus datos al grid para mostrarse al usuario
                    gridDescontinuar.Rows.Add(
                        p.codigoBar,
                        p.nombre,
                        p.fecha_cad.ToString("dd/MM/yyyy"),
                        p.descripcion,
                        p.precio,
                        p.categoria,
                        p.existencia
                        );

                    //Se actualiza el ancho del grid
                    int ancho = 0;

                    foreach (DataGridViewColumn columna in gridDescontinuar.Columns)
                    {
                        ancho += columna.Width;
                    }
                    gridDescontinuar.Width = ancho + 5;
                    this.ClientSize = new Size(ancho + 30, this.ClientSize.Height);
                    gridDescontinuar.Location = new Point((this.ClientSize.Width - gridDescontinuar.Width) / 2, gridDescontinuar.Location.Y);
                    lblTitulo.Location = new Point((this.ClientSize.Width - lblTitulo.Width) / 2, lblTitulo.Location.Y);
                    btnDescontinuar.Location = new Point((this.ClientSize.Width - btnDescontinuar.Width) / 2, btnDescontinuar.Location.Y);
                    txtCodigo.Location = new Point((this.ClientSize.Width - txtCodigo.Width) / 2, txtCodigo.Location.Y);
                    lblCodigo.Location = new Point((txtCodigo.Location.X - lblCodigo.Width - 10), txtCodigo.Location.Y + 5);
                    pcbDescontinuar.Location = new Point(txtCodigo.Location.X + txtCodigo.Width + 15, txtCodigo.Location.Y - 15);

                }
                catch (Exception ex)
                {
                    MessageBox.Show(
                        ex.Message + ".\nPor favor, inténtelo nuevamente.",
                        "Error",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error
                    );
                }
                finally
                {
                    txtCodigo.Text = "";
                }

            }   
        }

        private void btnDescontinuar_Click(object sender, EventArgs e)
        {
            try
            {
                //Evita que se intente descontinuar una lista de productos vacía
                clsDaoProductos dao= new clsDaoProductos();
                if (productosEscaneados.Count == 0)
                {
                    MessageBox.Show(
                        "No ha escaneado ningún producto.",
                        "Error",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error
                    );
                    return;
                }

                //Se descontinua la lista de productos escaneados
                if (dao.discontinuar(productosEscaneados))
                {
                    MessageBox.Show(
                        "Los producto se descontinuaron exitosamente.",
                        "Registro exitoso",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information
                    );
                    this.Close();
                    this.Dispose();
                }
            }
            catch(Exception ex)
            {
                MessageBox.Show(
                        ex.Message + ".\nPor favor, inténtelo nuevamente.",
                        "Error",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error
                    );
            }
        }
    
        private void agregarColor()
        {
            Color colorFondo = ColorTranslator.FromHtml("#E6EEF5");      
            Color colorGrid = ColorTranslator.FromHtml("#D2DFEC");       
            Color colorEncabezado = ColorTranslator.FromHtml("#4B6EA8"); 
            Color colorTextoEncabezado = Color.White;                    
            Color colorFilaAlterna = ColorTranslator.FromHtml("#F4F7FA");
            Color colorTexto = ColorTranslator.FromHtml("#1C2635");      
            Color colorBorde = ColorTranslator.FromHtml("#A8BBD1");      
            Color colorBoton = ColorTranslator.FromHtml("#4B6EA8");

            this.BackColor = colorFondo;

            gridDescontinuar.BackgroundColor = colorGrid;
            gridDescontinuar.BorderStyle = BorderStyle.None;

            gridDescontinuar.EnableHeadersVisualStyles = false;
            gridDescontinuar.ColumnHeadersDefaultCellStyle.BackColor = colorEncabezado;
            gridDescontinuar.ColumnHeadersDefaultCellStyle.ForeColor = colorTextoEncabezado;
            gridDescontinuar.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 14, FontStyle.Bold);

            gridDescontinuar.DefaultCellStyle.BackColor = Color.White;
            gridDescontinuar.DefaultCellStyle.ForeColor = colorTexto;
            gridDescontinuar.AlternatingRowsDefaultCellStyle.BackColor = colorFilaAlterna;
            gridDescontinuar.DefaultCellStyle.Font = new Font("Segoe UI", 12);

            gridDescontinuar.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            gridDescontinuar.GridColor = colorBorde;

            btnDescontinuar.BackColor = colorBoton;
            btnDescontinuar.ForeColor = Color.White;
            btnDescontinuar.FlatStyle = FlatStyle.Flat;
            btnDescontinuar.FlatAppearance.BorderSize = 0;
            btnDescontinuar.Font = new Font("Segoe UI", 12, FontStyle.Bold);
        }
    
    }
}
