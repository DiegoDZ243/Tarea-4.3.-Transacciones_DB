namespace Tarea_3_Unidad_4.Frontend
{
    partial class frmMenu
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.btnRegistrar = new System.Windows.Forms.Button();
            this.btnVerProducto = new System.Windows.Forms.Button();
            this.btnDescontinuar = new System.Windows.Forms.Button();
            this.pcbVer = new System.Windows.Forms.PictureBox();
            this.pcbRegistrar = new System.Windows.Forms.PictureBox();
            this.pcbDescontinuar = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.pcbVer)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pcbRegistrar)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pcbDescontinuar)).BeginInit();
            this.SuspendLayout();
            // 
            // btnRegistrar
            // 
            this.btnRegistrar.Font = new System.Drawing.Font("Verdana", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnRegistrar.Location = new System.Drawing.Point(141, 226);
            this.btnRegistrar.Name = "btnRegistrar";
            this.btnRegistrar.Size = new System.Drawing.Size(231, 68);
            this.btnRegistrar.TabIndex = 0;
            this.btnRegistrar.Text = "Registrar Producto";
            this.btnRegistrar.UseVisualStyleBackColor = true;
            this.btnRegistrar.Click += new System.EventHandler(this.btnRegistrar_Click);
            // 
            // btnVerProducto
            // 
            this.btnVerProducto.Font = new System.Drawing.Font("Verdana", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnVerProducto.Location = new System.Drawing.Point(469, 226);
            this.btnVerProducto.Name = "btnVerProducto";
            this.btnVerProducto.Size = new System.Drawing.Size(231, 68);
            this.btnVerProducto.TabIndex = 1;
            this.btnVerProducto.Text = "Ver Productos";
            this.btnVerProducto.UseVisualStyleBackColor = true;
            this.btnVerProducto.Click += new System.EventHandler(this.btnVerProducto_Click);
            // 
            // btnDescontinuar
            // 
            this.btnDescontinuar.Font = new System.Drawing.Font("Verdana", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDescontinuar.Location = new System.Drawing.Point(311, 555);
            this.btnDescontinuar.Name = "btnDescontinuar";
            this.btnDescontinuar.Size = new System.Drawing.Size(231, 68);
            this.btnDescontinuar.TabIndex = 2;
            this.btnDescontinuar.Text = "Descontinuar Producto";
            this.btnDescontinuar.UseVisualStyleBackColor = true;
            this.btnDescontinuar.Click += new System.EventHandler(this.btnDescontinuar_Click);
            // 
            // pcbVer
            // 
            this.pcbVer.Image = global::Tarea_3_Unidad_4.Properties.Resources.ver_img;
            this.pcbVer.Location = new System.Drawing.Point(507, 42);
            this.pcbVer.Name = "pcbVer";
            this.pcbVer.Size = new System.Drawing.Size(193, 178);
            this.pcbVer.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pcbVer.TabIndex = 5;
            this.pcbVer.TabStop = false;
            // 
            // pcbRegistrar
            // 
            this.pcbRegistrar.Image = global::Tarea_3_Unidad_4.Properties.Resources.registrar_img;
            this.pcbRegistrar.Location = new System.Drawing.Point(189, 42);
            this.pcbRegistrar.Name = "pcbRegistrar";
            this.pcbRegistrar.Size = new System.Drawing.Size(193, 178);
            this.pcbRegistrar.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pcbRegistrar.TabIndex = 4;
            this.pcbRegistrar.TabStop = false;
            // 
            // pcbDescontinuar
            // 
            this.pcbDescontinuar.Image = global::Tarea_3_Unidad_4.Properties.Resources.descontinuar_img;
            this.pcbDescontinuar.Location = new System.Drawing.Point(349, 371);
            this.pcbDescontinuar.Name = "pcbDescontinuar";
            this.pcbDescontinuar.Size = new System.Drawing.Size(193, 178);
            this.pcbDescontinuar.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pcbDescontinuar.TabIndex = 3;
            this.pcbDescontinuar.TabStop = false;
            // 
            // frmMenu
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(860, 654);
            this.Controls.Add(this.pcbVer);
            this.Controls.Add(this.pcbRegistrar);
            this.Controls.Add(this.pcbDescontinuar);
            this.Controls.Add(this.btnDescontinuar);
            this.Controls.Add(this.btnVerProducto);
            this.Controls.Add(this.btnRegistrar);
            this.Name = "frmMenu";
            this.Text = "Menú";
            this.Load += new System.EventHandler(this.frmMenu_Load);
            ((System.ComponentModel.ISupportInitialize)(this.pcbVer)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pcbRegistrar)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pcbDescontinuar)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button btnRegistrar;
        private System.Windows.Forms.Button btnVerProducto;
        private System.Windows.Forms.Button btnDescontinuar;
        private System.Windows.Forms.PictureBox pcbDescontinuar;
        private System.Windows.Forms.PictureBox pcbRegistrar;
        private System.Windows.Forms.PictureBox pcbVer;
    }
}