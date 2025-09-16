namespace pryPrimerProyecto
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void txtUsuario_TextChanged(object sender, EventArgs e)
        {
            if (txtUsuario.Text == "")
            {
                txtContraseña.Enabled = false;
            }
            else
            {
                txtContraseña.Enabled = true;
            }
        }

        private void txtContraseña_TextChanged(object sender, EventArgs e)
        {
            if (txtContraseña.Text == "")
            {
                BtnAceptar.Enabled = false;
            }
            else
            {
                BtnAceptar.Enabled = true;
            }
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            txtUsuario.Text = "";
            txtContraseña.Text = "";
            cmbModulo.SelectedIndex = -1;
        }
        private void Calcular()
        {
            string usuario = txtUsuario.Text;
            string contraseña = txtContraseña.Text;
            string modulo = cmbModulo.SelectedItem.ToString();
            int IntentosFallidos = 0;

            bool acceso = false;

            if (usuario == "Marito" && contraseña == "marito2609" && modulo == "ADM")
            {
                acceso = true;
            }
            else if (usuario == "Juan" && contraseña == "juanes321" && modulo == "SIST")
            {
                acceso = true;
            }
            else if (usuario == "Jose" && contraseña == "josesito123" && modulo == "VTA")
            {
                acceso = true;
            }

            if (acceso)
            {
                IntentosFallidos = 0;
                this.Hide();
                frmlogo logo = new frmlogo();
                logo.ShowDialog();
                this.Show();
            }
            else
            {
                IntentosFallidos++;
                MessageBox.Show("Acceso Denegado", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                if (IntentosFallidos == 3)
                {
                    this.Close();
                }
            }




        }

        private void BtnAceptar_Click(object sender, EventArgs e)
        {
            Calcular();
        }
    }
}
