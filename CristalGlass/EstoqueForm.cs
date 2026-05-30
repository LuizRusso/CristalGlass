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
using System.Data.SqlClient;

namespace CristalGlass
{
    public partial class EstoqueForm : Form
    {
        int idProduto = 0;
        public EstoqueForm()
        {
            InitializeComponent();
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }
        public void ListarProdutos()
        {
            if (nomeEstoqueTextBox.Text == "")
            {
                MessageBox.Show("Digite o nome!");

                nomeEstoqueTextBox.Focus();

                return;
            }

            if (quantidadeEstoqueTextBox.Text == "")
            {
                MessageBox.Show("Digite a quantidade!");

                quantidadeEstoqueTextBox.Focus();

                return;
            }

            if (precoEstoqueTextBox.Text == "")
            {
                MessageBox.Show("Digite o preço!");

                precoEstoqueTextBox.Focus();

                return;
            }

            Conexao conexao = new Conexao();

            NpgsqlDataAdapter da = new NpgsqlDataAdapter(
                "SELECT * FROM produtos",
                conexao.AbrirConexao());

            DataTable dt = new DataTable();

            da.Fill(dt);

            produtosDataGridView.DataSource = dt;

            produtosDataGridView.Columns[0].HeaderText = "Código";

            produtosDataGridView.Columns[1].HeaderText = "Nome";

            produtosDataGridView.Columns[2].HeaderText = "Quantidade";

            produtosDataGridView.Columns[3].HeaderText = "Preço";

            conexao.FecharConexao();

            ColorirEstoque();
        }

        private void EstoqueForm_Load(object sender, EventArgs e)
        {
            try
            {
                Conexao conexao = new Conexao();

                conexao.AbrirConexao();

                MessageBox.Show("Conexão realizada com sucesso!");

                conexao.FecharConexao();
            }
            catch (Exception erro)
            {
                MessageBox.Show("Erro: deu ruim kk" + erro.Message);
            }


        }

        private void salvarButton_Click(object sender, EventArgs e)
        {
            try
            {
                Conexao conexao = new Conexao();

                NpgsqlCommand cmd = new NpgsqlCommand();

                cmd.Connection = conexao.AbrirConexao();

                cmd.CommandText =
                    "INSERT INTO produtos(nome, quantidade, preco) " +
                    "VALUES(@nome, @quantidade, @preco)";

                cmd.Parameters.AddWithValue(
                    "@nome",
                    nomeEstoqueTextBox.Text);

                cmd.Parameters.AddWithValue(
                    "@quantidade",
                    int.Parse(quantidadeEstoqueTextBox.Text));

                cmd.Parameters.AddWithValue(
                    "@preco",
                    decimal.Parse(precoEstoqueTextBox.Text));

                cmd.ExecuteNonQuery();

                MessageBox.Show("Produto cadastrado!");

                conexao.FecharConexao();

                ListarProdutos();

                nomeEstoqueTextBox.Clear();
                quantidadeEstoqueTextBox.Clear();
                precoEstoqueTextBox.Clear();

                nomeEstoqueTextBox.Focus();
            }
            catch (Exception erro)
            {
                MessageBox.Show("Erro: deu ruim denovo" + erro.Message);
            }
        }

        private void produtosDataGridView_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            idProduto = Convert.ToInt32(
       produtosDataGridView.CurrentRow.Cells[0].Value);

            nomeEstoqueTextBox.Text =
                produtosDataGridView.CurrentRow.Cells[1].Value.ToString();

            quantidadeEstoqueTextBox.Text =
                produtosDataGridView.CurrentRow.Cells[2].Value.ToString();

            precoEstoqueTextBox.Text =
                produtosDataGridView.CurrentRow.Cells[3].Value.ToString();
        }

        private void editarButton_Click(object sender, EventArgs e)
        {
            try
            {
                Conexao conexao = new Conexao();

                NpgsqlCommand cmd = new NpgsqlCommand();

                cmd.Connection = conexao.AbrirConexao();

                cmd.CommandText =
                    "UPDATE produtos " +
                    "SET nome=@nome, quantidade=@quantidade, preco=@preco " +
                    "WHERE id=@id";

                cmd.Parameters.AddWithValue("@nome",
                    nomeEstoqueTextBox.Text);

                cmd.Parameters.AddWithValue("@quantidade",
                    int.Parse(quantidadeEstoqueTextBox.Text));

                cmd.Parameters.AddWithValue("@preco",
                    decimal.Parse(precoEstoqueTextBox.Text));

                cmd.Parameters.AddWithValue("@id", idProduto);

                cmd.ExecuteNonQuery();

                MessageBox.Show("Produto atualizado!");

                conexao.FecharConexao();

                ListarProdutos();
            }
            catch (Exception erro)
            {
                MessageBox.Show("Erro: " + erro.Message);
            }
        }

        private void excluirButton_Click(object sender, EventArgs e)
        {
            try
            {
                DialogResult resultado;

                resultado = MessageBox.Show(
                    "Deseja excluir o produto?",
                    "Confirmação",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (resultado == DialogResult.Yes)
                {
                    Conexao conexao = new Conexao();

                    NpgsqlCommand cmd = new NpgsqlCommand();

                    cmd.Connection = conexao.AbrirConexao();

                    cmd.CommandText =
                        "DELETE FROM produtos WHERE id=@id";

                    cmd.Parameters.AddWithValue("@id", idProduto);

                    cmd.ExecuteNonQuery();

                    MessageBox.Show("Produto excluído!");

                    conexao.FecharConexao();

                    ListarProdutos();
                }
            }
            catch (Exception erro)
            {
                MessageBox.Show("Erro: " + erro.Message);
            }
        }

        private void limparButton_Click(object sender, EventArgs e)
        {
            nomeEstoqueTextBox.Clear();

            quantidadeEstoqueTextBox.Clear();

            precoEstoqueTextBox.Clear();

            idProduto = 0;

            nomeEstoqueTextBox.Focus();
        }
        public void PesquisarProdutos()
        {
            try
            {
                Conexao conexao = new Conexao();

                NpgsqlDataAdapter da =
                    new NpgsqlDataAdapter(
                        "SELECT * FROM produtos " +
                        "WHERE nome ILIKE @nome",
                        conexao.AbrirConexao());

                NpgsqlParameter npgsqlParameter = da.SelectCommand.Parameters.AddWithValue(
                    "@nome",
                    "%" + pesquisaTextBox.Text + "%");

                DataTable dt = new DataTable();

                da.Fill(dt);

                produtosDataGridView.DataSource = dt;

                conexao.FecharConexao();
            }
            catch (Exception erro)
            {
                MessageBox.Show("Erro: " + erro.Message);
            }
        }

        private void pesquisaTextBox_TextChanged(object sender, EventArgs e)
        {
            PesquisarProdutos();
        }

        public void ColorirEstoque()
        {
            foreach (DataGridViewRow linha in produtosDataGridView.Rows)
            {
                if (linha.Cells[2].Value != null)
                {
                    int quantidade =
                        Convert.ToInt32(linha.Cells[2].Value);

                    if (quantidade <= 5)
                    {
                        linha.DefaultCellStyle.BackColor =
                            Color.LightCoral;
                    }
                }
            }
        }
    }

}
