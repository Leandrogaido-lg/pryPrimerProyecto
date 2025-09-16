namespace pryPrimerProyecto
{
    partial class frmlogo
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
            lblBienvenida = new Label();
            lblSinterpart = new Label();
            SuspendLayout();
            // 
            // lblBienvenida
            // 
            lblBienvenida.AutoSize = true;
            lblBienvenida.Font = new Font("Microsoft Sans Serif", 40F);
            lblBienvenida.Location = new Point(240, 86);
            lblBienvenida.Name = "lblBienvenida";
            lblBienvenida.Size = new Size(346, 63);
            lblBienvenida.TabIndex = 0;
            lblBienvenida.Text = "Bienvenido A";
            // 
            // lblSinterpart
            // 
            lblSinterpart.AutoSize = true;
            lblSinterpart.Font = new Font("SimSun-ExtG", 60F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblSinterpart.ForeColor = Color.Red;
            lblSinterpart.Location = new Point(130, 188);
            lblSinterpart.Name = "lblSinterpart";
            lblSinterpart.Size = new Size(594, 80);
            lblSinterpart.TabIndex = 1;
            lblSinterpart.Text = "Sinterpart SRL";
            // 
            // frmlogo
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(lblSinterpart);
            Controls.Add(lblBienvenida);
            Name = "frmlogo";
            Text = "frmlogo";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblBienvenida;
        private Label lblSinterpart;
    }
}