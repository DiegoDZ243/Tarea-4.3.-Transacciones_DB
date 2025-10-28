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
    public partial class frmMostrarProducto : Form
    {
        public frmMostrarProducto()
        {
            InitializeComponent();
            agregarColor();

        }

        private void frmMostrarProducto_Load(object sender, EventArgs e)
        {
            //Personalizar grid para presentar los productos
            
            gridProductos.Rows.Clear();
            gridProductos.AllowUserToAddRows = false;
            gridProductos.AutoGenerateColumns = false;
            gridProductos.Columns.Add("codigo_barra", "Codigo de Barra");
            gridProductos.Columns.Add("nombre", "Nombre del Producto");
            gridProductos.Columns.Add("fecha_cad", "Fecha de Caducidad");
            gridProductos.Columns.Add("descripcion", "Descripción");
            gridProductos.Columns.Add("precio", "Precio");
            gridProductos.Columns.Add("categoria", "Categoría");
            gridProductos.Columns.Add("existencia", "Existencia");
            gridProductos.Columns.Add("estado", "Estado");

            //Obtener los productos registrados en la base de datos
            clsDaoProductos dao = new clsDaoProductos();
            List<clsProducto> productos= dao.obtenerProductos();

            foreach(clsProducto p in productos)
            {
                gridProductos.Rows.Add(
                        p.codigoBar,
                        p.nombre,
                        p.fecha_cad.ToString("dd/MM/yyyy"),
                        p.descripcion,
                        p.precio,
                        p.categoria,
                        p.existencia,
                        (p.descontinuado==true)?("Descontinuado"):("Disponible")
                    );
            }

            int ancho = 0;
            //Configurar el ancho del grid, en función de la longitud de los datos presentados
            foreach (DataGridViewColumn columna in gridProductos.Columns)
            {
                ancho += columna.Width;
            }
            if (this.ClientSize.Width <= 1800)
            {
                gridProductos.Width = ancho + 5;
                this.ClientSize = new Size(ancho + 30, this.ClientSize.Height);
            }
            gridProductos.Location = new Point((this.ClientSize.Width - gridProductos.Width) / 2, gridProductos.Location.Y);
            lblTitulo.Location = new Point((this.ClientSize.Width - lblTitulo.Width) / 2, lblTitulo.Location.Y);
            pcbProducto.Location=new Point(lblTitulo.Location.X+lblTitulo.Width+10, lblTitulo.Location.Y-30);
        }

        private void agregarColor()
        {

            Color colorFondo = ColorTranslator.FromHtml("#E6EEF5");     
            Color colorGrid = ColorTranslator.FromHtml("#D2DFEC");       
            Color colorEncabezado = ColorTranslator.FromHtml("#4B6EA8"); 
            Color colorTextoEncabezado = Color.White;                    
            Color colorFilaAlterna = ColorTranslator.FromHtml("#F4F7FA");
            Color colorTexto = ColorTranslator.FromHtml("#1C2635");      


            this.BackColor = colorFondo;


            gridProductos.BackgroundColor = colorGrid;
            gridProductos.BorderStyle = BorderStyle.None;

            gridProductos.EnableHeadersVisualStyles = false;
            gridProductos.ColumnHeadersDefaultCellStyle.BackColor = colorEncabezado;
            gridProductos.ColumnHeadersDefaultCellStyle.ForeColor = colorTextoEncabezado;
            gridProductos.ColumnHeadersDefaultCellStyle.Font = new Font("Arial", 14, FontStyle.Bold);

            gridProductos.DefaultCellStyle.BackColor = Color.White;
            gridProductos.DefaultCellStyle.ForeColor = colorTexto;
            gridProductos.AlternatingRowsDefaultCellStyle.BackColor = colorFilaAlterna;
            gridProductos.DefaultCellStyle.Font = new Font("Arial", 12);

            gridProductos.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            gridProductos.GridColor = ColorTranslator.FromHtml("#A8BBD1");
        }



    }

    


}
