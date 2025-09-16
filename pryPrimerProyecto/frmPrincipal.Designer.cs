namespace pryPrimerProyecto
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            btnCancelar = new Button();
            lblUsuario = new Label();
            txtContraseña = new TextBox();
            BtnAceptar = new Button();
            lblContraseña = new Label();
            label2 = new Label();
            txtUsuario = new TextBox();
            cmbModulo = new ComboBox();
            SuspendLayout();
            // 
            // btnCancelar
            // 
            btnCancelar.Font = new Font("Segoe UI", 16F);
            btnCancelar.Location = new Point(290, 230);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Size = new Size(104, 39);
            btnCancelar.TabIndex = 0;
            btnCancelar.Text = "Cancelar";
            btnCancelar.UseVisualStyleBackColor = true;
            btnCancelar.Click += btnCancelar_Click;
            // 
            // lblUsuario
            // 
            lblUsuario.AutoSize = true;
            lblUsuario.Font = new Font("Segoe UI", 16F);
            lblUsuario.Location = new Point(48, 64);
            lblUsuario.Name = "lblUsuario";
            lblUsuario.Size = new Size(86, 30);
            lblUsuario.TabIndex = 1;
            lblUsuario.Text = "Usuario";
            // 
            // txtContraseña
            // 
            txtContraseña.Enabled = false;
            txtContraseña.Font = new Font("Segoe UI", 12F);
            txtContraseña.Location = new Point(176, 112);
            txtContraseña.Name = "txtContraseña";
            txtContraseña.PasswordChar = '•';
            txtContraseña.Size = new Size(163, 29);
            txtContraseña.TabIndex = 2;
            txtContraseña.TextChanged += txtContraseña_TextChanged;
            // 
            // BtnAceptar
            // 
            BtnAceptar.Font = new Font("Segoe UI", 16F);
            BtnAceptar.Location = new Point(146, 230);
            BtnAceptar.Name = "BtnAceptar";
            BtnAceptar.Size = new Size(110, 38);
            BtnAceptar.TabIndex = 3;
            BtnAceptar.Text = "Aceptar";
            BtnAceptar.UseVisualStyleBackColor = true;
            BtnAceptar.Click += BtnAceptar_Click;
            // 
            // lblContraseña
            // 
            lblContraseña.AutoSize = true;
            lblContraseña.Font = new Font("Segoe UI", 16F);
            lblContraseña.Location = new Point(48, 115);
            lblContraseña.Name = "lblContraseña";
            lblContraseña.Size = new Size(122, 30);
            lblContraseña.TabIndex = 1;
            lblContraseña.Text = "Contraseña";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 16F);
            label2.Location = new Point(48, 162);
            label2.Name = "label2";
            label2.Size = new Size(89, 30);
            label2.TabIndex = 1;
            label2.Text = "Módulo";
            // 
            // txtUsuario
            // 
            txtUsuario.Font = new Font("Segoe UI", 12F);
            txtUsuario.Location = new Point(172, 64);
            txtUsuario.Name = "txtUsuario";
            txtUsuario.Size = new Size(163, 29);
            txtUsuario.TabIndex = 2;
            txtUsuario.TextChanged += txtUsuario_TextChanged;
            // 
            // cmbModulo
            // 
            cmbModulo.FormattingEnabled = true;
            cmbModulo.Items.AddRange(new object[] { "ADM", "SIST", "COM ", "VTA" });
            cmbModulo.Location = new Point(172, 169);
            cmbModulo.Name = "cmbModulo";
            cmbModulo.Size = new Size(167, 23);
            cmbModulo.TabIndex = 4;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(450, 313);
            Controls.Add(cmbModulo);
            Controls.Add(BtnAceptar);
            Controls.Add(txtUsuario);
            Controls.Add(txtContraseña);
            Controls.Add(label2);
            Controls.Add(lblContraseña);
            Controls.Add(lblUsuario);
            Controls.Add(btnCancelar);
            Name = "Form1";
            Text = "Login";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnCancelar;
        private Label lblUsuario;
        private TextBox txtContraseña;
        private Button BtnAceptar;
        private Label lblContraseña;
        private Label label2;
        private TextBox txtUsuario;
        private ComboBox cmbModulo;
    }
}
