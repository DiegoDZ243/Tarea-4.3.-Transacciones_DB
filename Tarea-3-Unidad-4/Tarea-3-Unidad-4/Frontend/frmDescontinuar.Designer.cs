namespace Tarea_3_Unidad_4.Frontend
{
    partial class frmDescontinuar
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            this.gridDescontinuar = new System.Windows.Forms.DataGridView();
            this.lblTitulo = new System.Windows.Forms.Label();
            this.txtCodigo = new System.Windows.Forms.TextBox();
            this.lblCodigo = new System.Windows.Forms.Label();
            this.btnDescontinuar = new System.Windows.Forms.Button();
            this.pcbDescontinuar = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.gridDescontinuar)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pcbDescontinuar)).BeginInit();
            this.SuspendLayout();
            // 
            // gridDescontinuar
            // 
            this.gridDescontinuar.AllowUserToAddRows = false;
            this.gridDescontinuar.AllowUserToDeleteRows = false;
            this.gridDescontinuar.AllowUserToResizeColumns = false;
            this.gridDescontinuar.AllowUserToResizeRows = false;
            this.gridDescontinuar.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.AllCells;
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle3.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Verdana", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle3.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.gridDescontinuar.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle3;
            this.gridDescontinuar.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle4.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle4.Font = new System.Drawing.Font("Arial Narrow", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle4.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle4.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle4.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle4.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.gridDescontinuar.DefaultCellStyle = dataGridViewCellStyle4;
            this.gridDescontinuar.Location = new System.Drawing.Point(47, 168);
            this.gridDescontinuar.MultiSelect = false;
            this.gridDescontinuar.Name = "gridDescontinuar";
            this.gridDescontinuar.ReadOnly = true;
            this.gridDescontinuar.RowHeadersVisible = false;
            this.gridDescontinuar.RowHeadersWidth = 51;
            this.gridDescontinuar.RowTemplate.Height = 24;
            this.gridDescontinuar.Size = new System.Drawing.Size(931, 402);
            this.gridDescontinuar.TabIndex = 0;
            // 
            // lblTitulo
            // 
            this.lblTitulo.AutoSize = true;
            this.lblTitulo.Font = new System.Drawing.Font("Verdana", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitulo.Location = new System.Drawing.Point(404, 117);
            this.lblTitulo.Name = "lblTitulo";
            this.lblTitulo.Size = new System.Drawing.Size(263, 25);
            this.lblTitulo.TabIndex = 1;
            this.lblTitulo.Text = "Productos escaneados";
            // 
            // txtCodigo
            // 
            this.txtCodigo.Font = new System.Drawing.Font("Arial Narrow", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtCodigo.Location = new System.Drawing.Point(425, 29);
            this.txtCodigo.Name = "txtCodigo";
            this.txtCodigo.Size = new System.Drawing.Size(313, 38);
            this.txtCodigo.TabIndex = 2;
            this.txtCodigo.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtCodigo_KeyPress);
            this.txtCodigo.KeyUp += new System.Windows.Forms.KeyEventHandler(this.txtCodigo_KeyUp);
            // 
            // lblCodigo
            // 
            this.lblCodigo.AutoSize = true;
            this.lblCodigo.Font = new System.Drawing.Font("Verdana", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCodigo.Location = new System.Drawing.Point(213, 36);
            this.lblCodigo.Name = "lblCodigo";
            this.lblCodigo.Size = new System.Drawing.Size(199, 25);
            this.lblCodigo.TabIndex = 3;
            this.lblCodigo.Text = "Código de Barra:";
            this.lblCodigo.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // btnDescontinuar
            // 
            this.btnDescontinuar.Font = new System.Drawing.Font("Verdana", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDescontinuar.Location = new System.Drawing.Point(425, 600);
            this.btnDescontinuar.Name = "btnDescontinuar";
            this.btnDescontinuar.Size = new System.Drawing.Size(206, 50);
            this.btnDescontinuar.TabIndex = 4;
            this.btnDescontinuar.Text = "Descontinuar";
            this.btnDescontinuar.UseVisualStyleBackColor = true;
            this.btnDescontinuar.Click += new System.EventHandler(this.btnDescontinuar_Click);
            // 
            // pcbDescontinuar
            // 
            this.pcbDescontinuar.Image = global::Tarea_3_Unidad_4.Properties.Resources.prohibir_2_img;
            this.pcbDescontinuar.Location = new System.Drawing.Point(761, 12);
            this.pcbDescontinuar.Name = "pcbDescontinuar";
            this.pcbDescontinuar.Size = new System.Drawing.Size(100, 89);
            this.pcbDescontinuar.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pcbDescontinuar.TabIndex = 5;
            this.pcbDescontinuar.TabStop = false;
            // 
            // frmDescontinuar
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1026, 671);
            this.Controls.Add(this.pcbDescontinuar);
            this.Controls.Add(this.btnDescontinuar);
            this.Controls.Add(this.lblCodigo);
            this.Controls.Add(this.txtCodigo);
            this.Controls.Add(this.lblTitulo);
            this.Controls.Add(this.gridDescontinuar);
            this.Name = "frmDescontinuar";
            this.Text = "Descontinuar Productos";
            this.Load += new System.EventHandler(this.frmDescontinuar_Load);
            ((System.ComponentModel.ISupportInitialize)(this.gridDescontinuar)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pcbDescontinuar)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView gridDescontinuar;
        private System.Windows.Forms.Label lblTitulo;
        private System.Windows.Forms.TextBox txtCodigo;
        private System.Windows.Forms.Label lblCodigo;
        private System.Windows.Forms.Button btnDescontinuar;
        private System.Windows.Forms.PictureBox pcbDescontinuar;
    }
}