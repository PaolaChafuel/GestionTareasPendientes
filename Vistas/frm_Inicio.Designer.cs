namespace GestionTareasPendientes.Vistas
{
    partial class frm_Inicio
    {
        /// <summary>
        /// Variable del diseñador necesaria.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpiar los recursos que se estén usando.
        /// </summary>
        /// <param name="disposing">true si los recursos administrados se deben eliminar; false en caso contrario.</param>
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
            txt_bienvenida = new Label();
            btn_ingresar = new Button();
            btn_salir = new Button();
            pictureBox1 = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // txt_bienvenida
            // 
            txt_bienvenida.AutoSize = true;
            txt_bienvenida.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            txt_bienvenida.Location = new Point(62, 31);
            txt_bienvenida.Margin = new Padding(4, 0, 4, 0);
            txt_bienvenida.Name = "txt_bienvenida";
            txt_bienvenida.Size = new Size(425, 38);
            txt_bienvenida.TabIndex = 0;
            txt_bienvenida.Text = "Bienvenido a Gestión de Tareas";
            // 
            // btn_ingresar
            // 
            btn_ingresar.Font = new Font("Segoe UI", 12F);
            btn_ingresar.Location = new Point(25, 257);
            btn_ingresar.Margin = new Padding(4);
            btn_ingresar.Name = "btn_ingresar";
            btn_ingresar.Size = new Size(195, 64);
            btn_ingresar.TabIndex = 1;
            btn_ingresar.Text = "Ingresar";
            btn_ingresar.UseVisualStyleBackColor = true;
            btn_ingresar.Click += btn_ingresar_Click;
            // 
            // btn_salir
            // 
            btn_salir.Font = new Font("Segoe UI", 12F);
            btn_salir.Location = new Point(323, 257);
            btn_salir.Margin = new Padding(4);
            btn_salir.Name = "btn_salir";
            btn_salir.Size = new Size(195, 64);
            btn_salir.TabIndex = 2;
            btn_salir.Text = "Salir";
            btn_salir.UseVisualStyleBackColor = true;
            btn_salir.Click += btn_salir_Click;
            // 
            // pictureBox1
            // 
            pictureBox1.BorderStyle = BorderStyle.Fixed3D;
            pictureBox1.ErrorImage = null;
            pictureBox1.Image = Properties.Resources.task_document_paper_descending_priority_tasks_documents_icon_142254;
            pictureBox1.InitialImage = null;
            pictureBox1.Location = new Point(169, 73);
            pictureBox1.Margin = new Padding(4);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(200, 165);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 3;
            pictureBox1.TabStop = false;
            pictureBox1.Click += pictureBox1_Click;
            // 
            // frm_Inicio
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.GradientActiveCaption;
            ClientSize = new Size(531, 348);
            Controls.Add(pictureBox1);
            Controls.Add(btn_salir);
            Controls.Add(btn_ingresar);
            Controls.Add(txt_bienvenida);
            Font = new Font("Segoe UI", 12F);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            Margin = new Padding(4);
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "frm_Inicio";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Inicio - Gestión de Tareas";
            Load += frm_Inicio_Load;
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();

        }

        #endregion

        private Label txt_bienvenida;
        private Button btn_ingresar;
        private Button btn_salir;
        private PictureBox pictureBox1;
    }
}
