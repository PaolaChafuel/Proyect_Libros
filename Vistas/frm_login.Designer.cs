namespace Proyect_Libros.Vistas
{
    partial class frm_login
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
            btn_Salir = new Button();
            button1 = new Button();
            pictureBox1 = new PictureBox();
            lbl_usuario = new Label();
            txt_Usuario = new TextBox();
            label1 = new Label();
            txt_Contrasenia = new TextBox();
            lbl_contrasenia = new Label();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // btn_Salir
            // 
            btn_Salir.BackColor = SystemColors.ControlLight;
            btn_Salir.Location = new Point(267, 354);
            btn_Salir.Name = "btn_Salir";
            btn_Salir.Size = new Size(143, 50);
            btn_Salir.TabIndex = 4;
            btn_Salir.Text = "Salir";
            btn_Salir.UseVisualStyleBackColor = false;
            btn_Salir.Click += btn_Ingresar_Click;
            // 
            // button1
            // 
            button1.BackColor = SystemColors.ControlLight;
            button1.Location = new Point(31, 354);
            button1.Name = "button1";
            button1.Size = new Size(143, 50);
            button1.TabIndex = 3;
            button1.Text = "Ingresar";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Properties.Resources.loginmanager_10029;
            pictureBox1.Location = new Point(149, 50);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(132, 130);
            pictureBox1.TabIndex = 2;
            pictureBox1.TabStop = false;
            // 
            // lbl_usuario
            // 
            lbl_usuario.AutoSize = true;
            lbl_usuario.FlatStyle = FlatStyle.Flat;
            lbl_usuario.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lbl_usuario.Location = new Point(42, 194);
            lbl_usuario.Name = "lbl_usuario";
            lbl_usuario.Size = new Size(98, 30);
            lbl_usuario.TabIndex = 3;
            lbl_usuario.Text = "Usuario:";
            // 
            // txt_Usuario
            // 
            txt_Usuario.Location = new Point(42, 227);
            txt_Usuario.Name = "txt_Usuario";
            txt_Usuario.Size = new Size(308, 31);
            txt_Usuario.TabIndex = 1;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI Black", 14F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(165, 9);
            label1.Name = "label1";
            label1.Size = new Size(106, 38);
            label1.TabIndex = 5;
            label1.Text = "LOGIN";
            label1.Click += label1_Click;
            // 
            // txt_Contrasenia
            // 
            txt_Contrasenia.Location = new Point(42, 292);
            txt_Contrasenia.Name = "txt_Contrasenia";
            txt_Contrasenia.PasswordChar = '*';
            txt_Contrasenia.Size = new Size(308, 31);
            txt_Contrasenia.TabIndex = 2;
            txt_Contrasenia.TextChanged += txt_Contrasenia_TextChanged;
            // 
            // lbl_contrasenia
            // 
            lbl_contrasenia.AutoSize = true;
            lbl_contrasenia.FlatStyle = FlatStyle.Flat;
            lbl_contrasenia.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lbl_contrasenia.Location = new Point(42, 259);
            lbl_contrasenia.Name = "lbl_contrasenia";
            lbl_contrasenia.Size = new Size(136, 30);
            lbl_contrasenia.TabIndex = 6;
            lbl_contrasenia.Text = "Contraseña:";
            // 
            // frm_login
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.InactiveCaption;
            ClientSize = new Size(444, 416);
            Controls.Add(txt_Contrasenia);
            Controls.Add(lbl_contrasenia);
            Controls.Add(label1);
            Controls.Add(txt_Usuario);
            Controls.Add(lbl_usuario);
            Controls.Add(pictureBox1);
            Controls.Add(button1);
            Controls.Add(btn_Salir);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "frm_login";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Inicio de Sesion";
            Load += frm_login_Load;
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btn_Salir;
        private Button button1;
        private PictureBox pictureBox1;
        private Label lbl_usuario;
        private TextBox txt_Usuario;
        private Label label1;
        private TextBox txt_Contrasenia;
        private Label lbl_contrasenia;
    }
}