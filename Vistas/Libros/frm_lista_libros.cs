using Proyect_Libros.Controladores;

namespace Proyect_Libros.Vistas.Libros
{
    public partial class frm_lista_libros : Form
    {
        private readonly Libros_Controller _libros = new Libros_Controller();
        public frm_lista_libros()
        {
            InitializeComponent();
        }
        private void btn_agregar_Click(object sender, EventArgs e)
        {
            // Aquí va el código que quieres ejecutar al hacer clic
            MessageBox.Show("Botón Agregar presionado");
        }

        private void btn_salir_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void dgv_lista_libros_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void frm_lista_libros_Load(object sender, EventArgs e)
        {
            dgv_lista_libros.DataSource = _libros.todos_libros();
            dgv_lista_libros.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }
    }
}
