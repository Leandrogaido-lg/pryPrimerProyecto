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
            btnLimpiar = new Button();
            lblNombre = new Label();
            txtCaja = new TextBox();
            BtnAgregar = new Button();
            label1 = new Label();
            label2 = new Label();
            SuspendLayout();
            // 
            // btnLimpiar
            // 
            btnLimpiar.Font = new Font("Segoe UI", 16F);
            btnLimpiar.Location = new Point(249, 181);
            btnLimpiar.Name = "btnLimpiar";
            btnLimpiar.Size = new Size(104, 39);
            btnLimpiar.TabIndex = 0;
            btnLimpiar.Text = "Limpiar";
            btnLimpiar.UseVisualStyleBackColor = true;
            // 
            // lblNombre
            // 
            lblNombre.AutoSize = true;
            lblNombre.Font = new Font("Segoe UI", 16F);
            lblNombre.Location = new Point(147, 73);
            lblNombre.Name = "lblNombre";
            lblNombre.Size = new Size(86, 30);
            lblNombre.TabIndex = 1;
            lblNombre.Text = "Usuario";
            // 
            // txtCaja
            // 
            txtCaja.Font = new Font("Segoe UI", 16F);
            txtCaja.Location = new Point(186, 122);
            txtCaja.Name = "txtCaja";
            txtCaja.Size = new Size(100, 36);
            txtCaja.TabIndex = 2;
            // 
            // BtnAgregar
            // 
            BtnAgregar.Font = new Font("Segoe UI", 16F);
            BtnAgregar.Location = new Point(115, 181);
            BtnAgregar.Name = "BtnAgregar";
            BtnAgregar.Size = new Size(110, 38);
            BtnAgregar.TabIndex = 3;
            BtnAgregar.Text = "Agregar";
            BtnAgregar.UseVisualStyleBackColor = true;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 16F);
            label1.Location = new Point(249, 64);
            label1.Name = "label1";
            label1.Size = new Size(86, 30);
            label1.TabIndex = 1;
            label1.Text = "Usuario";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 16F);
            label2.Location = new Point(362, 82);
            label2.Name = "label2";
            label2.Size = new Size(86, 30);
            label2.TabIndex = 1;
            label2.Text = "Usuario";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(548, 317);
            Controls.Add(BtnAgregar);
            Controls.Add(txtCaja);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(lblNombre);
            Controls.Add(btnLimpiar);
            Name = "Form1";
            Text = "Login";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnLimpiar;
        private Label lblNombre;
        private TextBox txtCaja;
        private Button BtnAgregar;
        private Label label1;
        private Label label2;
    }
}
