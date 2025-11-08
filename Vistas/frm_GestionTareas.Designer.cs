namespace GestionTareasPendientes.Vistas
{
    partial class frm_GestionTareas
    {
        /// <summary>
        /// Variable del diseñador necesaria.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpiar los recursos que se estén usando.
        /// </summary>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código generado por el Diseñador de Windows Forms

        private void InitializeComponent()
        {
            txtTarea = new TextBox();
            btnAgregarTarea = new Button();
            lstTareas = new ListBox();
            btnEliminarTarea = new Button();
            btnLimpiarLista = new Button();
            btn_salir1 = new Button();
            SuspendLayout();
            // 
            // txtTarea
            // 
            txtTarea.Location = new Point(30, 25);
            txtTarea.Name = "txtTarea";
            txtTarea.Size = new Size(400, 31);
            txtTarea.TabIndex = 0;
            // 
            // btnAgregarTarea
            // 
            btnAgregarTarea.Location = new Point(450, 25);
            btnAgregarTarea.Name = "btnAgregarTarea";
            btnAgregarTarea.Size = new Size(150, 35);
            btnAgregarTarea.TabIndex = 1;
            btnAgregarTarea.Text = "Agregar Tarea";
            btnAgregarTarea.UseVisualStyleBackColor = true;
            btnAgregarTarea.Click += btnAgregarTarea_Click;
            // 
            // lstTareas
            // 
            lstTareas.FormattingEnabled = true;
            lstTareas.ItemHeight = 25;
            lstTareas.Location = new Point(30, 75);
            lstTareas.Name = "lstTareas";
            lstTareas.Size = new Size(570, 254);
            lstTareas.TabIndex = 2;
            // 
            // btnEliminarTarea
            // 
            btnEliminarTarea.Location = new Point(30, 350);
            btnEliminarTarea.Name = "btnEliminarTarea";
            btnEliminarTarea.Size = new Size(150, 35);
            btnEliminarTarea.TabIndex = 3;
            btnEliminarTarea.Text = "Eliminar Tarea";
            btnEliminarTarea.UseVisualStyleBackColor = true;
            btnEliminarTarea.Click += btnEliminarTarea_Click;
            // 
            // btnLimpiarLista
            // 
            btnLimpiarLista.Location = new Point(200, 350);
            btnLimpiarLista.Name = "btnLimpiarLista";
            btnLimpiarLista.Size = new Size(150, 35);
            btnLimpiarLista.TabIndex = 4;
            btnLimpiarLista.Text = "Limpiar Lista";
            btnLimpiarLista.UseVisualStyleBackColor = true;
            btnLimpiarLista.Click += btnLimpiarLista_Click;
            // 
            // btn_salir1
            // 
            btn_salir1.Location = new Point(467, 350);
            btn_salir1.Name = "btn_salir1";
            btn_salir1.Size = new Size(150, 35);
            btn_salir1.TabIndex = 5;
            btn_salir1.Text = "Salir";
            btn_salir1.UseVisualStyleBackColor = true;
            btn_salir1.Click += btn_salir1_Click;
            // 
            // frm_GestionTareas
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(640, 410);
            Controls.Add(btn_salir1);
            Controls.Add(btnLimpiarLista);
            Controls.Add(btnEliminarTarea);
            Controls.Add(lstTareas);
            Controls.Add(btnAgregarTarea);
            Controls.Add(txtTarea);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            Name = "frm_GestionTareas";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Gestión de Tareas";
            Load += frm_GestionTareas_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.TextBox txtTarea;
        private System.Windows.Forms.Button btnAgregarTarea;
        private System.Windows.Forms.ListBox lstTareas;
        private System.Windows.Forms.Button btnEliminarTarea;
        private System.Windows.Forms.Button btnLimpiarLista;
        private Button btn_salir1;
    }
}
