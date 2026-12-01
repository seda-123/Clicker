namespace Clicker
{
    partial class registre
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
            panel1 = new Panel();
            RepiteContra = new Label();
            textBoxNOM = new TextBox();
            textBoxContra = new TextBox();
            textBoxRepiteContra = new TextBox();
            inici_sessio = new Button();
            contra = new Label();
            Nom = new Label();
            titol = new Label();
            logo = new Label();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.White;
            panel1.Controls.Add(RepiteContra);
            panel1.Controls.Add(textBoxNOM);
            panel1.Controls.Add(textBoxContra);
            panel1.Controls.Add(textBoxRepiteContra);
            panel1.Controls.Add(inici_sessio);
            panel1.Controls.Add(contra);
            panel1.Controls.Add(Nom);
            panel1.Controls.Add(titol);
            panel1.Controls.Add(logo);
            panel1.Location = new Point(12, 12);
            panel1.Name = "panel1";
            panel1.Size = new Size(390, 452);
            panel1.TabIndex = 1;
            // 
            // RepiteContra
            // 
            RepiteContra.AutoSize = true;
            RepiteContra.Font = new Font("Comfortaa", 11.9999981F, FontStyle.Regular, GraphicsUnit.Point, 0);
            RepiteContra.ForeColor = Color.MidnightBlue;
            RepiteContra.Location = new Point(15, 223);
            RepiteContra.Name = "RepiteContra";
            RepiteContra.Size = new Size(186, 26);
            RepiteContra.TabIndex = 12;
            RepiteContra.Text = "Repite la contraseña";
            // 
            // textBoxNOM
            // 
            textBoxNOM.Location = new Point(207, 129);
            textBoxNOM.Name = "textBoxNOM";
            textBoxNOM.PasswordChar = '·';
            textBoxNOM.Size = new Size(158, 23);
            textBoxNOM.TabIndex = 11;
            // 
            // textBoxContra
            // 
            textBoxContra.Location = new Point(207, 178);
            textBoxContra.Name = "textBoxContra";
            textBoxContra.PasswordChar = '·';
            textBoxContra.Size = new Size(158, 23);
            textBoxContra.TabIndex = 10;
            // 
            // textBoxRepiteContra
            // 
            textBoxRepiteContra.Location = new Point(207, 223);
            textBoxRepiteContra.Name = "textBoxRepiteContra";
            textBoxRepiteContra.PasswordChar = '·';
            textBoxRepiteContra.Size = new Size(158, 23);
            textBoxRepiteContra.TabIndex = 9;
            // 
            // inici_sessio
            // 
            inici_sessio.BackColor = Color.Transparent;
            inici_sessio.Font = new Font("Comfortaa", 8.999999F, FontStyle.Regular, GraphicsUnit.Point, 0);
            inici_sessio.ForeColor = Color.MidnightBlue;
            inici_sessio.Location = new Point(255, 277);
            inici_sessio.Name = "inici_sessio";
            inici_sessio.Size = new Size(110, 37);
            inici_sessio.TabIndex = 8;
            inici_sessio.Text = "Registrate!";
            inici_sessio.UseVisualStyleBackColor = false;
            inici_sessio.Click += inici_sessio_Click;
            // 
            // contra
            // 
            contra.AutoSize = true;
            contra.Font = new Font("Comfortaa", 15.7499981F, FontStyle.Regular, GraphicsUnit.Point, 0);
            contra.ForeColor = Color.MidnightBlue;
            contra.Location = new Point(48, 167);
            contra.Name = "contra";
            contra.Size = new Size(141, 34);
            contra.TabIndex = 5;
            contra.Text = "Contraseña";
            // 
            // Nom
            // 
            Nom.AutoSize = true;
            Nom.Font = new Font("Comfortaa", 15.7499981F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Nom.ForeColor = Color.MidnightBlue;
            Nom.Location = new Point(81, 117);
            Nom.Name = "Nom";
            Nom.Size = new Size(103, 34);
            Nom.TabIndex = 4;
            Nom.Text = "Nombre";
            Nom.Click += Nom_Click;
            // 
            // titol
            // 
            titol.AutoSize = true;
            titol.BackColor = Color.White;
            titol.Font = new Font("Comfortaa", 26.2499962F, FontStyle.Regular, GraphicsUnit.Point, 0);
            titol.ForeColor = Color.MidnightBlue;
            titol.Location = new Point(201, 36);
            titol.Name = "titol";
            titol.Size = new Size(173, 57);
            titol.TabIndex = 1;
            titol.Text = "Registro";
            // 
            // logo
            // 
            logo.BackColor = Color.RoyalBlue;
            logo.Font = new Font("Segoe UI Emoji", 36F, FontStyle.Regular, GraphicsUnit.Point, 0);
            logo.ForeColor = Color.White;
            logo.Location = new Point(-1, -20);
            logo.Name = "logo";
            logo.Size = new Size(93, 102);
            logo.TabIndex = 0;
            logo.Text = "\t🎮";
            logo.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // registre
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(415, 476);
            Controls.Add(panel1);
            Name = "registre";
            Text = "Form2";
            Load += registre_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Button inici_sessio;
        private Label contra;
        private Label Nom;
        private TextBox textBox2;
        private TextBox textBox1;
        private Label titol;
        private Label logo;
        private Label RepiteContra;
        private TextBox textBoxRepiteContra;
        private TextBox textBoxNOM;
        private TextBox textBoxContra;
    }
}