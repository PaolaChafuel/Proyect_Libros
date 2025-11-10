namespace Proyect_Libros.Vistas.Libros
{
    partial class frm_lista_libros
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
            btn_agregar = new Button();
            btn_editar = new Button();
            btn_eliminar = new Button();
            dgv_lista_libros = new DataGridView();
            label1 = new Label();
            btn_salir = new Button();
            ((System.ComponentModel.ISupportInitialize)dgv_lista_libros).BeginInit();
            SuspendLayout();
            // 
            // btn_agregar
            // 
            btn_agregar.Location = new Point(12, 68);
            btn_agregar.Name = "btn_agregar";
            btn_agregar.Size = new Size(123, 59);
            btn_agregar.TabIndex = 0;
            btn_agregar.Text = "Agregar";
            btn_agregar.UseVisualStyleBackColor = true;
            btn_agregar.Click += btn_agregar_Click;
            // 
            // btn_editar
            // 
            btn_editar.Location = new Point(12, 133);
            btn_editar.Name = "btn_editar";
            btn_editar.Size = new Size(123, 59);
            btn_editar.TabIndex = 1;
            btn_editar.Text = "Editar";
            btn_editar.UseVisualStyleBackColor = true;
            // 
            // btn_eliminar
            // 
            btn_eliminar.Location = new Point(12, 197);
            btn_eliminar.Name = "btn_eliminar";
            btn_eliminar.Size = new Size(123, 59);
            btn_eliminar.TabIndex = 2;
            btn_eliminar.Text = "Eliminar";
            btn_eliminar.UseVisualStyleBackColor = true;
            // 
            // dgv_lista_libros
            // 
            dgv_lista_libros.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgv_lista_libros.Location = new Point(147, 67);
            dgv_lista_libros.Name = "dgv_lista_libros";
            dgv_lista_libros.RowHeadersWidth = 62;
            dgv_lista_libros.Size = new Size(541, 398);
            dgv_lista_libros.TabIndex = 3;
            dgv_lista_libros.CellContentClick += dgv_lista_libros_CellContentClick;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Times New Roman", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(267, 9);
            label1.Name = "label1";
            label1.Size = new Size(155, 41);
            label1.TabIndex = 4;
            label1.Text = "LIBROS";
            // 
            // btn_salir
            // 
            btn_salir.Location = new Point(12, 262);
            btn_salir.Name = "btn_salir";
            btn_salir.Size = new Size(123, 59);
            btn_salir.TabIndex = 5;
            btn_salir.Text = "Salir";
            btn_salir.UseVisualStyleBackColor = true;
            btn_salir.Click += btn_salir_Click;
            // 
            // frm_lista_libros
            // 
            AutoScaleDimensions = new SizeF(13F, 27F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(700, 477);
            Controls.Add(btn_salir);
            Controls.Add(label1);
            Controls.Add(dgv_lista_libros);
            Controls.Add(btn_eliminar);
            Controls.Add(btn_editar);
            Controls.Add(btn_agregar);
            Font = new Font("Times New Roman", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Margin = new Padding(4, 3, 4, 3);
            MaximizeBox = false;
            Name = "frm_lista_libros";
            Text = "Libros";
            Load += frm_lista_libros_Load;
            ((System.ComponentModel.ISupportInitialize)dgv_lista_libros).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btn_agregar;
        private Button btn_editar;
        private Button btn_eliminar;
        private DataGridView dgv_lista_libros;
        private Label label1;
        private Button btn_salir;
    }
}