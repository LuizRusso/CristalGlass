using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Npgsql;


namespace CristalGlass
{
    public partial class ComprasForm : Form
    {
        int linhaSelecionada = -1;
        int idCompra = 1;
        public ComprasForm()
        {
            InitializeComponent();
        }

        private void fornecedorComboBox_SelectedIndexChanged(
    object sender,
    EventArgs e)
        {
            compraComboBox.Items.Clear();

            switch (fornecedorComboBox.Text)
            {
                case "Vidros Brasil":

                    cnpjFornecedorTextBox.Text =
                        "11.111.111/0001-11";

                    telefoneFornecedorTextBox.Text =
                        "(47) 3333-1111";

                    emailFronecedorTextBox.Text =
                        "contato@vidrosbrasil.com";

                    compraComboBox.Items.Add("Vidro Temperado");
                    compraComboBox.Items.Add("Vidro Laminado");
                    compraComboBox.Items.Add("Espelho");

                    break;

                case "Alumix":

                    cnpjFornecedorTextBox.Text =
                        "22.222.222/0001-22";

                    telefoneFornecedorTextBox.Text =
                        "(47) 3333-2222";

                    emailFronecedorTextBox.Text =
                        "vendas@alumix.com";

                    compraComboBox.Items.Add("Alumínio");
                    compraComboBox.Items.Add("Esquadria");

                    break;

                case "Metal Forte":

                    cnpjFornecedorTextBox.Text =
                        "33.333.333/0001-33";

                    telefoneFornecedorTextBox.Text =
                        "(47) 3333-3333";

                    emailFronecedorTextBox.Text =
                        "comercial@metalforte.com";

                    compraComboBox.Items.Add("Ferro");
                    compraComboBox.Items.Add("Porta de Ferro");

                    break;
            }
        }
        private void compraComboBox_SelectedIndexChanged(
     object sender,
     EventArgs e)
        {
            if (compraComboBox.Text == "Vidro Temperado")
                precoTextBox.Text = "250,00";

            else if (compraComboBox.Text == "Vidro Laminado")
                precoTextBox.Text = "320,00";

            else if (compraComboBox.Text == "Espelho")
                precoTextBox.Text = "220,00";

            else if (compraComboBox.Text == "Alumínio")
                precoTextBox.Text = "180,00";

            else if (compraComboBox.Text == "Esquadria")
                precoTextBox.Text = "350,00";

            else if (compraComboBox.Text == "Ferro")
                precoTextBox.Text = "220,00";

            else if (compraComboBox.Text == "Porta de Ferro")
                precoTextBox.Text = "900,00";
        }
        public void ListarCompras()
        {
            Conexao conexao = new Conexao();

            NpgsqlDataAdapter da =
                new NpgsqlDataAdapter(
                    "SELECT * FROM compras",
                    conexao.AbrirConexao());

            DataTable dt = new DataTable();

            da.Fill(dt);

            dataGridView1.DataSource = dt;

            conexao.FecharConexao();
        }
        private void salvarFornecedorButton_Click(
    object sender,
    EventArgs e)
        {
            int idCompra = 1;

            dataGridView1.Rows.Add(
                idCompra,
                fornecedorComboBox.Text,
                cnpjFornecedorTextBox.Text,
                telefoneFornecedorTextBox.Text,
                emailFronecedorTextBox.Text,
                compraComboBox.Text,
                precoTextBox.Text);

            idCompra++;
        }

        private void ComprasForm_Load(
        object sender,
        EventArgs e)
        {
            dataGridView1.Columns.Clear();

            dataGridView1.Columns.Add("id", "ID");
            dataGridView1.Columns.Add("fornecedor", "Fornecedor");
            dataGridView1.Columns.Add("cnpj", "CNPJ");
            dataGridView1.Columns.Add("telefone", "Telefone");
            dataGridView1.Columns.Add("email", "Email");
            dataGridView1.Columns.Add("material", "Material");
            dataGridView1.Columns.Add("preco", "Preço");

            fornecedorComboBox.Items.Clear();

            fornecedorComboBox.Items.Add("Vidros Brasil");
            fornecedorComboBox.Items.Add("Alumix");
            fornecedorComboBox.Items.Add("Metal Forte");
        }
        private void dataGridView1_CellClick(
    object sender,
    DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                linhaSelecionada = e.RowIndex;

                fornecedorComboBox.Text =
                    dataGridView1.Rows[e.RowIndex].Cells[1].Value?.ToString();

                cnpjFornecedorTextBox.Text =
                    dataGridView1.Rows[e.RowIndex].Cells[2].Value?.ToString();

                telefoneFornecedorTextBox.Text =
                    dataGridView1.Rows[e.RowIndex].Cells[3].Value?.ToString();

                emailFronecedorTextBox.Text =
                    dataGridView1.Rows[e.RowIndex].Cells[4].Value?.ToString();

                compraComboBox.Text =
                    dataGridView1.Rows[e.RowIndex].Cells[5].Value?.ToString();

                precoTextBox.Text =
                    dataGridView1.Rows[e.RowIndex].Cells[6].Value?.ToString();
            }
        }
        private void limparFornecedorButton_Click(
    object sender,
    EventArgs e)
        {
            fornecedorComboBox.SelectedIndex = -1;

            cnpjFornecedorTextBox.Clear();

            telefoneFornecedorTextBox.Clear();

            emailFronecedorTextBox.Clear();

            compraComboBox.Items.Clear();

            precoTextBox.Clear();

            linhaSelecionada = -1;
        }
        private void excluirFornecedorButton_Click(
    object sender,
    EventArgs e)
        {
            if (linhaSelecionada >= 0)
            {
                DialogResult resposta =
                    MessageBox.Show(
                        "Deseja excluir esta compra?",
                        "Confirmação",
                        MessageBoxButtons.YesNo,
                        MessageBoxIcon.Question);

                if (resposta == DialogResult.Yes)
                {
                    dataGridView1.Rows.RemoveAt(
                        linhaSelecionada);

                    linhaSelecionada = -1;

                    limparFornecedorButton.PerformClick();
                }
            }
            else
            {
                MessageBox.Show(
                    "Selecione uma linha primeiro.");
            }
        }
        private void editarFornecedorButton_Click(
    object sender,
    EventArgs e)
        {
            if (linhaSelecionada >= 0)
            {
                dataGridView1.Rows[linhaSelecionada]
                    .Cells[1].Value =
                    fornecedorComboBox.Text;

                dataGridView1.Rows[linhaSelecionada]
                    .Cells[2].Value =
                    cnpjFornecedorTextBox.Text;

                dataGridView1.Rows[linhaSelecionada]
                    .Cells[3].Value =
                    telefoneFornecedorTextBox.Text;

                dataGridView1.Rows[linhaSelecionada]
                    .Cells[4].Value =
                    emailFronecedorTextBox.Text;

                dataGridView1.Rows[linhaSelecionada]
                    .Cells[5].Value =
                    compraComboBox.Text;

                dataGridView1.Rows[linhaSelecionada]
                    .Cells[6].Value =
                    precoTextBox.Text;

                MessageBox.Show(
                    "Compra atualizada com sucesso!");
            }
            else
            {
                MessageBox.Show(
                    "Selecione uma linha para editar.");
            }
        }
    }
}
