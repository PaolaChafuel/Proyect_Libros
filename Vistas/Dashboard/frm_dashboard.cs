namespace Proyect_Libros.Vistas.Dashboard
{
    using Proyect_Libros.Vistas.Libros;
    public partial class frm_dashboard : Form
    {
        public frm_dashboard()
        {
            InitializeComponent();
        }

        private void listaDeLibrosToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var frm_lista_libros = new frm_lista_libros();
            frm_lista_libros.ShowDialog();
        }
    }
}
