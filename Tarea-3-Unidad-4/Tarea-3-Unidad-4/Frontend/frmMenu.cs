using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Tarea_3_Unidad_4.Frontend
{
    public partial class frmMenu : Form
    {
        public frmMenu()
        {
            InitializeComponent();
            aplicarEstilo();
        }

        private void btnRegistrar_Click(object sender, EventArgs e)
        {
            frmRegistraProducto registrar = new frmRegistraProducto();
            registrar.ShowDialog();
            registrar.Dispose(); 
        }

        private void btnVerProducto_Click(object sender, EventArgs e)
        {
            frmMostrarProducto mostrar=new frmMostrarProducto();
            mostrar.ShowDialog();
            mostrar.Dispose();
        }

        private void btnDescontinuar_Click(object sender, EventArgs e)
        {
            frmDescontinuar descontinuar= new frmDescontinuar();
            descontinuar.ShowDialog();
            descontinuar.Dispose(); 
        }


        private void aplicarEstilo()
        {
            Color colorFondo = ColorTranslator.FromHtml("#E6EEF5");         
            Color colorPanel = ColorTranslator.FromHtml("#D2DFEC");        
            Color colorTexto = ColorTranslator.FromHtml("#1C2635");         
            Color colorBoton = ColorTranslator.FromHtml("#4B6EA8");         
            Color colorBotonHover = ColorTranslator.FromHtml("#3C5885");    
            Color colorBorde = ColorTranslator.FromHtml("#A8BBD1");         
            Color colorTitulo = ColorTranslator.FromHtml("#2F4059");        

            this.BackColor = colorFondo;

            foreach (Control ctrl in this.Controls)
            {
                if (ctrl is Label lbl)
                {
                    lbl.ForeColor = colorTitulo;
                    lbl.Font = new Font("Segoe UI", 16, FontStyle.Bold);
                }
            }

            foreach (Control ctrl in this.Controls)
            {
                if (ctrl is Button btn)
                {
                    btn.BackColor = colorBoton;
                    btn.ForeColor = Color.White;
                    btn.FlatStyle = FlatStyle.Flat;
                    btn.FlatAppearance.BorderColor = colorBorde;
                    btn.FlatAppearance.BorderSize = 0;
                    btn.Font = new Font("Segoe UI", 12, FontStyle.Bold);
                    btn.Padding = new Padding(5);
                    btn.Height = 30;
                    btn.Width = 200;

                }
            }

            this.Font = new Font("Segoe UI", 11, FontStyle.Regular);
        }

        private void frmMenu_Load(object sender, EventArgs e)
        {

        }
    }
}
