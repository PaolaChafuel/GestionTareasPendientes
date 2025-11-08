using System;
using System.Windows.Forms;

namespace GestionTareasPendientes.Vistas
{
    public partial class frm_GestionTareas : Form
    {
        public frm_GestionTareas()
        {
            InitializeComponent();
        }

        private void frm_GestionTareas_Load(object sender, EventArgs e)
        {
            this.Text = "Gestión de Tareas Pendientes";
        }

        // Agregar tarea
        private void btnAgregarTarea_Click(object sender, EventArgs e)
        {
            string tarea = txtTarea.Text.Trim();

            if (string.IsNullOrEmpty(tarea))
            {
                MessageBox.Show("Por favor ingresa una tarea.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            lstTareas.Items.Add(tarea);
            txtTarea.Clear();
            txtTarea.Focus();
        }

        // Eliminar tarea seleccionada
        private void btnEliminarTarea_Click(object sender, EventArgs e)
        {
            if (lstTareas.SelectedIndex == -1)
            {
                MessageBox.Show("Selecciona una tarea para eliminar.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            lstTareas.Items.RemoveAt(lstTareas.SelectedIndex);
        }

        // Limpiar toda la lista
        private void btnLimpiarLista_Click(object sender, EventArgs e)
        {
            if (lstTareas.Items.Count == 0)
            {
                MessageBox.Show("La lista ya está vacía.", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var confirmar = MessageBox.Show("¿Deseas limpiar toda la lista de tareas?", "Confirmación", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (confirmar == DialogResult.Yes)
            {
                lstTareas.Items.Clear();
            }
        }

        private void btn_salir1_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}

