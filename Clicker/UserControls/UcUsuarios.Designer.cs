namespace Clicker.UserControls
{
    partial class UcUsuarios
    {
        /// <summary> 
        /// Variable del diseñador necesaria.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Limpiar los recursos que se estén usando.
        /// </summary>
        /// <param name="disposing">true si los recursos administrados se deben desechar; false en caso contrario.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código generado por el Diseñador de componentes

        /// <summary> 
        /// Método necesario para admitir el Diseñador. No se puede modificar
        /// el contenido de este método con el editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            panel1 = new Panel();
            AnadirAlumnoButton = new Button();
            pictureBox1 = new PictureBox();
            panel2 = new Panel();
            dgvUsuarios = new DataGridView();
            label2 = new Label();
            label1 = new Label();
            EliminarUsuarioButton = new Button();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvUsuarios).BeginInit();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(240, 243, 249);
            panel1.Controls.Add(EliminarUsuarioButton);
            panel1.Controls.Add(AnadirAlumnoButton);
            panel1.Controls.Add(pictureBox1);
            panel1.Controls.Add(panel2);
            panel1.Controls.Add(label2);
            panel1.Controls.Add(label1);
            panel1.Dock = DockStyle.Fill;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(1786, 1191);
            panel1.TabIndex = 0;
            panel1.Paint += panel1_Paint;
            // 
            // AnadirAlumnoButton
            // 
            AnadirAlumnoButton.Location = new Point(1337, 91);
            AnadirAlumnoButton.Name = "AnadirAlumnoButton";
            AnadirAlumnoButton.Size = new Size(111, 23);
            AnadirAlumnoButton.TabIndex = 4;
            AnadirAlumnoButton.Text = "Añadir Usuario";
            AnadirAlumnoButton.UseVisualStyleBackColor = true;
            AnadirAlumnoButton.Click += AnadirAlumnoButton_Click;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Properties.Resources.alumnes;
            pictureBox1.InitialImage = Properties.Resources.alumnes;
            pictureBox1.Location = new Point(1454, 91);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(57, 55);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 3;
            pictureBox1.TabStop = false;
            pictureBox1.Click += pictureBox1_Click;
            // 
            // panel2
            // 
            panel2.Controls.Add(dgvUsuarios);
            panel2.Location = new Point(34, 155);
            panel2.Name = "panel2";
            panel2.Size = new Size(1477, 793);
            panel2.TabIndex = 2;
            // 
            // dgvUsuarios
            // 
            dgvUsuarios.AllowUserToAddRows = false;
            dgvUsuarios.AllowUserToDeleteRows = false;
            dgvUsuarios.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvUsuarios.BackgroundColor = Color.White;
            dgvUsuarios.Dock = DockStyle.Fill;
            dgvUsuarios.Location = new Point(0, 0);
            dgvUsuarios.MultiSelect = false;
            dgvUsuarios.Name = "dgvUsuarios";
            dgvUsuarios.ReadOnly = true;
            dgvUsuarios.RowHeadersVisible = false;
            dgvUsuarios.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvUsuarios.Size = new Size(1477, 793);
            dgvUsuarios.TabIndex = 0;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Comfortaa Light", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.Location = new Point(28, 75);
            label2.Name = "label2";
            label2.Size = new Size(418, 21);
            label2.TabIndex = 1;
            label2.Text = "Gestiona las cuentas y permisos de acceso a la plataforma.";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Comfortaa", 20.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(28, 21);
            label1.Name = "label1";
            label1.Size = new Size(147, 44);
            label1.TabIndex = 0;
            label1.Text = "Usuarios";
            label1.Click += label1_Click_1;
            // 
            // EliminarUsuarioButton
            // 
            EliminarUsuarioButton.Location = new Point(1337, 120);
            EliminarUsuarioButton.Name = "EliminarUsuarioButton";
            EliminarUsuarioButton.Size = new Size(111, 23);
            EliminarUsuarioButton.TabIndex = 5;
            EliminarUsuarioButton.Text = "Eliminar Usuarios";
            EliminarUsuarioButton.UseVisualStyleBackColor = true;
            EliminarUsuarioButton.Click += EliminarUsuarioButton_Click;
            // 
            // UcUsuarios
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(panel1);
            Name = "UcUsuarios";
            Size = new Size(1786, 1191);
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvUsuarios).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Label label1;
        private Panel panel2;
        private DataGridView dgvUsuarios;
        private Label label2;
        private PictureBox pictureBox1;
        private Button AnadirAlumnoButton;
        private Button EliminarUsuarioButton;
    }
}
