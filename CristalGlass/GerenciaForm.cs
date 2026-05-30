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
    public partial class GerenciaForm : Form
    {
        public GerenciaForm()
        {
            InitializeComponent();
        }

        private void GerenciaForm_Load(object sender, EventArgs e)
        {
            CarregarIndicadores();
        }
        public void CarregarIndicadores()
        {
            try
            {
                Conexao conexao = new Conexao();

                NpgsqlConnection conn =
                    conexao.AbrirConexao();

                // PRODUTOS
                NpgsqlCommand cmdProdutos =
                    new NpgsqlCommand(
                    "SELECT COUNT(*) FROM produtos",
                    conn);

                totalProdutosLabel.Text =
                    cmdProdutos.ExecuteScalar().ToString();

                // ESTOQUE
                NpgsqlCommand cmdEstoque =
                    new NpgsqlCommand(
                    "SELECT COALESCE(SUM(preco),0) FROM produtos",
                    conn);

                totalEstoqueLabel.Text =
                    Convert.ToDecimal(
                        cmdEstoque.ExecuteScalar())
                    .ToString("C");

                // SERVIÇOS
                NpgsqlCommand cmdServicos =
                    new NpgsqlCommand(
                    "SELECT COUNT(*) FROM servicos",
                    conn);

                totalServicosLabel.Text =
                    cmdServicos.ExecuteScalar().ToString();

                // VALOR SERVIÇOS
                NpgsqlCommand cmdValorServicos =
                    new NpgsqlCommand(
                    "SELECT COALESCE(SUM(valor),0) FROM servicos",
                    conn);

                valorServicosLabel.Text =
                    Convert.ToDecimal(
                        cmdValorServicos.ExecuteScalar())
                    .ToString("C");

                // COMPRAS
                NpgsqlCommand cmdCompras =
                    new NpgsqlCommand(
                    "SELECT COUNT(*) FROM compras",
                    conn);

                totalComprasLabel.Text =
                    cmdCompras.ExecuteScalar().ToString();

                // VALOR COMPRAS
                NpgsqlCommand cmdValorCompras =
                    new NpgsqlCommand(
                    "SELECT COALESCE(SUM(preco),0) FROM compras",
                    conn);

                valorComprasLabel.Text =
                    Convert.ToDecimal(
                        cmdValorCompras.ExecuteScalar())
                    .ToString("C");

                conexao.FecharConexao();
            }
            catch (Exception erro)
            {
                MessageBox.Show(
                    "Erro: " + erro.Message);
            }
        }

        private void gerarRelatorioButton_Click(
       object sender,
       EventArgs e)
        {
            relatorioRichTextBox.Clear();

            relatorioRichTextBox.AppendText(
                "===== CRISTALGLASS =====\n\n");

            relatorioRichTextBox.AppendText(
                "PRODUTOS CADASTRADOS: "
                + totalProdutosLabel.Text
                + "\n");

            relatorioRichTextBox.AppendText(
                "VALOR EM ESTOQUE: "
                + totalEstoqueLabel.Text
                + "\n\n");

            relatorioRichTextBox.AppendText(
                "SERVIÇOS CADASTRADOS: "
                + totalServicosLabel.Text
                + "\n");

            relatorioRichTextBox.AppendText(
                "VALOR DOS SERVIÇOS: "
                + valorServicosLabel.Text
                + "\n\n");

            relatorioRichTextBox.AppendText(
                "COMPRAS REALIZADAS: "
                + totalComprasLabel.Text
                + "\n");

            relatorioRichTextBox.AppendText(
                "GASTO TOTAL EM COMPRAS: "
                + valorComprasLabel.Text
                + "\n\n");

            relatorioRichTextBox.AppendText(
                "Relatório gerado em: "
                + DateTime.Now.ToString(
                    "dd/MM/yyyy HH:mm"));
        }
    }
}
