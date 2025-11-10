namespace Proyect_Libros.Vistas
{
    using Proyect_Libros.Vistas.Dashboard;

    public partial class frm_login : Form
    {
        int contador = 3;
        public frm_login()
        {
            InitializeComponent();
        }

        private void frm_login_Load(object sender, EventArgs e)
        {

        }

        private void btn_Ingresar_Click(object sender, EventArgs e)
        {
            this.Close();

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            string usuarioCorrecto = "PDCD";          
            string contraseniaCorrecta = "123456";       

            string usuario = txt_Usuario.Text.Trim();
            string contrasenia = txt_Contrasenia.Text.Trim();

            // Validación
            if (usuario == usuarioCorrecto && contrasenia == contraseniaCorrecta)
            {
                MessageBox.Show("Ingreso correcto", "Bienvenido",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                frm_dashboard dashboard = new frm_dashboard();
                dashboard.Show();

                this.Hide(); // Oculta el login
            }
            else
            {
                contador--;

                if (contador > 0)
                {
                    MessageBox.Show(
                        $"Usuario o contraseña incorrectos.\nIntentos restantes: {contador}",
                        "Error",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );
                }
                else
                {
                    MessageBox.Show("Has agotado los 3 intentos.\nEl programa se cerrará.",
                        "Acceso denegado",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Stop);

                    Application.Exit();
                }
            }
        }

        private void txt_Contrasenia_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
