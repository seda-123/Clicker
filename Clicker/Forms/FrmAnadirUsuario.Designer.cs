namespace Clicker.Forms
{
    partial class FrmAnadirUsuario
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
            btnCancelar = new Button();
            btnCrearUsuario = new Button();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            txtContrasena = new TextBox();
            txtUsuario = new TextBox();
            SuspendLayout();
            // 
            // btnCancelar
            // 
            btnCancelar.Location = new Point(23, 279);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Size = new Size(263, 53);
            btnCancelar.TabIndex = 0;
            btnCancelar.Text = "Cancelar";
            btnCancelar.UseVisualStyleBackColor = true;
            btnCancelar.Click += btnCancelar_Click;
            // 
            // btnCrearUsuario
            // 
            btnCrearUsuario.Location = new Point(292, 279);
            btnCrearUsuario.Name = "btnCrearUsuario";
            btnCrearUsuario.Size = new Size(263, 53);
            btnCrearUsuario.TabIndex = 1;
            btnCrearUsuario.Text = "Crear alumno";
            btnCrearUsuario.UseVisualStyleBackColor = true;
            btnCrearUsuario.Click += btnCrearUsuario_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Comfortaa SemiBold", 23.9999962F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(159, 9);
            label1.Name = "label1";
            label1.Size = new Size(280, 52);
            label1.TabIndex = 2;
            label1.Text = "Añadir Usuario";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Comfortaa", 11.9999981F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.Location = new Point(123, 61);
            label2.Name = "label2";
            label2.Size = new Size(333, 26);
            label2.TabIndex = 3;
            label2.Text = "Introduce los datos del nuevo usuario";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Comfortaa", 11.9999981F);
            label3.Location = new Point(23, 109);
            label3.Name = "label3";
            label3.Size = new Size(174, 26);
            label3.TabIndex = 4;
            label3.Text = "Nombre de usuario";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Comfortaa", 11.9999981F);
            label4.Location = new Point(23, 176);
            label4.Name = "label4";
            label4.Size = new Size(109, 26);
            label4.TabIndex = 5;
            label4.Text = "Contraseña";
            // 
            // txtContrasena
            // 
            txtContrasena.Location = new Point(23, 205);
            txtContrasena.Name = "txtContrasena";
            txtContrasena.Size = new Size(376, 23);
            txtContrasena.TabIndex = 6;
            // 
            // txtUsuario
            // 
            txtUsuario.Location = new Point(23, 138);
            txtUsuario.Name = "txtUsuario";
            txtUsuario.Size = new Size(376, 23);
            txtUsuario.TabIndex = 7;
            // 
            // FrmAnadirUsuario
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(584, 361);
            Controls.Add(txtUsuario);
            Controls.Add(txtContrasena);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(btnCrearUsuario);
            Controls.Add(btnCancelar);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FrmAnadirUsuario";
            StartPosition = FormStartPosition.CenterParent;
            Text = "FrmAnadirUsuario";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnCancelar;
        private Button btnCrearUsuario;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private TextBox txtContrasena;
        private TextBox txtUsuario;
    }
}