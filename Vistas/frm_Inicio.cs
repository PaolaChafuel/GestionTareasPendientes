using System;
using System.Windows.Forms;

namespace GestionTareasPendientes.Vistas
{
    public partial class frm_Inicio : Form
    {
        public frm_Inicio()
        {
            InitializeComponent();
        }

        private void frm_Inicio_Load(object sender, EventArgs e)
        {

        }

        private void btn_ingresar_Click(object sender, EventArgs e)
        {
            // Crear instancia del nuevo formulario
            frm_GestionTareas gestionTareas = new frm_GestionTareas();

            // Mostrar el nuevo formulario
            gestionTareas.Show();

            // Ocultar el formulario actual (opcional)
            this.Hide();
        }

        private void btn_salir_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }
    }
}

