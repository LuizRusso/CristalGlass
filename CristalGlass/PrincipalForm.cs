namespace CristalGlass
{
    public partial class PrincipalForm : Form
    {
        public PrincipalForm()
        {
            InitializeComponent();
        }

        private void PrincipalForm_Load(object sender, EventArgs e)
        {
            usuarioToolStripStatusLabel.Text = "Usuário: Admin";
            satusToolStripStatusLabel.Text = "Sistema Online";
            dataToolStripStatusLabel.Text = DateTime.Now.ToString();
        }

        private void AbrirForm(Form form)
        {
            principalPanel.Controls.Clear();

            form.TopLevel = false;

            form.FormBorderStyle = FormBorderStyle.None;

            form.Dock = DockStyle.Fill;

            principalPanel.Controls.Add(form);

            form.Show();
        }

        private void menuEstoqueToolStripMenuItem_Click(object sender, EventArgs e)
        {
            AbrirForm(new EstoqueForm());
        }

        private void sairToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void menuServiçosToolStripMenuItem_Click(object sender, EventArgs e)
        {
            AbrirForm(new ServicosForm());
        }

        private void menuComprasToolStripMenuItem_Click(object sender, EventArgs e)
        {
            AbrirForm(new ComprasForm());
        }

        private void gerenciaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            AbrirForm(new GerenciaForm());
        }
    }
}

