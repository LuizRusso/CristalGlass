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
    public partial class ServicosForm : Form
    {
        int idServico = 0;
        public ServicosForm()
        {
            InitializeComponent();
        }

        private void ServicosForm_Load(object sender, EventArgs e)
        {
            ListarServicos();


        }
        public void ListarServicos()
        {
            Conexao conexao = new Conexao();

            NpgsqlDataAdapter da =
                new(
                    "SELECT * FROM servicos",
                    conexao.AbrirConexao());

            DataTable dt = new DataTable();

            da.Fill(dt);

            servicosDataGridView.DataSource = dt;

            conexao.FecharConexao();
        }

        public void CalcularValor()
        {
            try
            {
                decimal largura =
                    decimal.Parse(larguraTextBox.Text);

                decimal altura =
                    decimal.Parse(alturaTextBox.Text);

                decimal area = largura * altura;

                decimal valorMetro = 0;

                switch (materialComboBox.Text)
                {
                    case "Vidro Temperado":
                        valorMetro = 250;
                        break;

                    case "Vidro Laminado":
                        valorMetro = 320;
                        break;

                    case "Vidro Comum":
                        valorMetro = 180;
                        break;

                    case "Espelho":
                        valorMetro = 200;
                        break;

                    case "Box":
                        valorMetro = 450;
                        break;

                    case "Janela":
                        valorMetro = 600;
                        break;

                    case "Porta":
                        valorMetro = 850;
                        break;

                    case "Esquadria":
                        valorMetro = 700;
                        break;

                    case "Alumínio":
                        valorMetro = 400;
                        break;

                    case "PVC":
                        valorMetro = 500;
                        break;

                    case "Guarda-Corpo":
                        valorMetro = 900;
                        break;

                    case "Cobertura":
                        valorMetro = 1200;
                        break;
                }

                decimal valorFinal = area * valorMetro;

                decimal margemLucro = valorFinal * 0.30m;

                valorFinal += margemLucro;

                valorTextBox.Text =
                    valorFinal.ToString("F2");
            }
            catch
            {

            }
        }

        private void salvarServicoButton_Click(object sender, EventArgs e)
        {
            try
            {
                Conexao conexao = new();

                NpgsqlCommand cmd = new();

                cmd.Connection = conexao.AbrirConexao();

                cmd.CommandText =
                    "INSERT INTO servicos(" +
                    "cliente, telefone, material, largura, altura," +
                    "rua, numero, bairro, cidade, estado," +
                    "data_pedido, data_entrega, status, valor, observacao)" +

                    "VALUES(" +
                    "@cliente, @telefone, @material, @largura, @altura," +
                    "@rua, @numero, @bairro, @cidade, @estado," +
                    "@data_pedido, @data_entrega, @status, @valor, @observacao)";

                cmd.Parameters.AddWithValue(
                    "@cliente",
                    ClienteTextBox.Text);

                cmd.Parameters.AddWithValue(
                    "@telefone",
                    telefoneTextBox.Text);

                cmd.Parameters.AddWithValue(
                    "@material",
                    materialComboBox.Text);

                cmd.Parameters.AddWithValue(
                    "@largura",
                    decimal.Parse(larguraTextBox.Text));

                cmd.Parameters.AddWithValue(
                    "@altura",
                    decimal.Parse(alturaTextBox.Text));

                cmd.Parameters.AddWithValue(
                    "@rua",
                    ruaTextBox.Text);

                cmd.Parameters.AddWithValue(
                    "@numero",
                    numeroTextBox.Text);

                cmd.Parameters.AddWithValue(
                    "@bairro",
                    bairroTextBox.Text);

                cmd.Parameters.AddWithValue(
                    "@cidade",
                    cidadeTextBox.Text);

                cmd.Parameters.AddWithValue(
                    "@estado",
                    estadoComboBox.Text);

                cmd.Parameters.AddWithValue(
                    "@data_pedido",
                    dateTimePicker1.Value);

                cmd.Parameters.AddWithValue(
                    "@data_entrega",
                    dateTimePicker2.Value);

                cmd.Parameters.AddWithValue(
                    "@status",
                    statusComboBox.Text);

                cmd.Parameters.AddWithValue(
                    "@valor",
                    decimal.Parse(valorTextBox.Text));

                cmd.Parameters.AddWithValue(
                    "@observacao",
                    valorTextBox.Text);

                cmd.ExecuteNonQuery();

                MessageBox.Show("Serviço cadastrado!");

                conexao.FecharConexao();

                ListarServicos();
            }
            catch (Exception erro)
            {
                MessageBox.Show("Erro: " + erro.Message);
            }
        }

        private void servicosDataGridView_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            idServico = Convert.ToInt32(
        servicosDataGridView.CurrentRow.Cells[0].Value);

            ClienteTextBox.Text =
                servicosDataGridView.CurrentRow.Cells[1].Value.ToString();

            telefoneTextBox.Text =
                servicosDataGridView.CurrentRow.Cells[2].Value.ToString();

            materialComboBox.Text =
                servicosDataGridView.CurrentRow.Cells[3].Value.ToString();

            larguraTextBox.Text =
                servicosDataGridView.CurrentRow.Cells[4].Value.ToString();

            alturaTextBox.Text =
                servicosDataGridView.CurrentRow.Cells[5].Value.ToString();

            ruaTextBox.Text =
                servicosDataGridView.CurrentRow.Cells[6].Value.ToString();

            numeroTextBox.Text =
                servicosDataGridView.CurrentRow.Cells[7].Value.ToString();

            bairroTextBox.Text =
                servicosDataGridView.CurrentRow.Cells[8].Value.ToString();

            cidadeTextBox.Text =
                servicosDataGridView.CurrentRow.Cells[9].Value.ToString();

            estadoComboBox.Text =
                servicosDataGridView.CurrentRow.Cells[10].Value.ToString();

            dateTimePicker1.Value =
                Convert.ToDateTime(
                    servicosDataGridView.CurrentRow.Cells[11].Value);

            dateTimePicker2.Value =
                Convert.ToDateTime(
                    servicosDataGridView.CurrentRow.Cells[12].Value);

            statusComboBox.Text =
                servicosDataGridView.CurrentRow.Cells[13].Value.ToString();

            valorLabel.Text =
                servicosDataGridView.CurrentRow.Cells[14].Value.ToString();

            valorTextBox.Text =
    servicosDataGridView.CurrentRow.Cells[15].Value.ToString();

        }

        private void editarServicoButton_Click(object sender, EventArgs e)
        {
            try
            {
                Conexao conexao = new Conexao();

                NpgsqlCommand cmd = new NpgsqlCommand();

                cmd.Connection = conexao.AbrirConexao();

                cmd.CommandText =
                    "UPDATE servicos SET " +
                    "cliente=@cliente, " +
                    "telefone=@telefone, " +
                    "material=@material, " +
                    "largura=@largura, " +
                    "altura=@altura, " +
                    "rua=@rua, " +
                    "numero=@numero, " +
                    "bairro=@bairro, " +
                    "cidade=@cidade, " +
                    "estado=@estado, " +
                    "data_pedido=@data_pedido, " +
                    "data_entrega=@data_entrega, " +
                    "status=@status, " +
                    "valor=@valor, " +
                    "observacao=@observacao " +
                    "WHERE id=@id";

                cmd.Parameters.AddWithValue("@cliente", ClienteTextBox.Text);
                cmd.Parameters.AddWithValue("@telefone", telefoneTextBox.Text);
                cmd.Parameters.AddWithValue("@material", materialComboBox.Text);
                cmd.Parameters.AddWithValue("@largura",
                    decimal.Parse(larguraTextBox.Text));
                cmd.Parameters.AddWithValue("@altura",
                    decimal.Parse(alturaTextBox.Text));
                cmd.Parameters.AddWithValue("@rua", ruaTextBox.Text);
                cmd.Parameters.AddWithValue("@numero", numeroTextBox.Text);
                cmd.Parameters.AddWithValue("@bairro", bairroTextBox.Text);
                cmd.Parameters.AddWithValue("@cidade", cidadeTextBox.Text);
                cmd.Parameters.AddWithValue("@estado", estadoComboBox.Text);
                cmd.Parameters.AddWithValue("@data_pedido",
                    dateTimePicker1.Value);
                cmd.Parameters.AddWithValue("@data_entrega",
                    dateTimePicker2.Value);
                cmd.Parameters.AddWithValue("@status", statusComboBox.Text);
                cmd.Parameters.AddWithValue("@valor",
                    decimal.Parse(valorTextBox.Text));
                cmd.Parameters.AddWithValue("@observacao",
                    valorTextBox.Text);

                cmd.Parameters.AddWithValue("@id", idServico);

                cmd.ExecuteNonQuery();

                MessageBox.Show("Serviço atualizado!");

                conexao.FecharConexao();

                ListarServicos();
            }
            catch (Exception erro)
            {
                MessageBox.Show("Erro: " + erro.Message);
            }
        }

        private void excluirServicoButton_Click(object sender, EventArgs e)
        {
            try
            {
                DialogResult resultado;

                resultado = MessageBox.Show(
                    "Deseja excluir o serviço?",
                    "Confirmação",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (resultado == DialogResult.Yes)
                {
                    Conexao conexao = new Conexao();

                    NpgsqlCommand cmd = new NpgsqlCommand();

                    cmd.Connection = conexao.AbrirConexao();

                    cmd.CommandText =
                        "DELETE FROM servicos WHERE id=@id";

                    cmd.Parameters.AddWithValue("@id", idServico);

                    cmd.ExecuteNonQuery();

                    MessageBox.Show("Serviço excluído!");

                    conexao.FecharConexao();

                    ListarServicos();
                }
            }
            catch (Exception erro)
            {
                MessageBox.Show("Erro: " + erro.Message);
            }
        }

        private void limparServicoButton_Click(object sender, EventArgs e)
        {
            ClienteTextBox.Clear();
            telefoneTextBox.Clear();

            materialComboBox.SelectedIndex = -1;

            larguraTextBox.Clear();
            alturaTextBox.Clear();

            ruaTextBox.Clear();
            numeroTextBox.Clear();
            bairroTextBox.Clear();
            cidadeTextBox.Clear();

            estadoComboBox.SelectedIndex = -1;

            statusComboBox.SelectedIndex = -1;


            valorTextBox.Clear();

            idServico = 0;

            ClienteTextBox.Focus();
        }

        private void larguraTextBox_TextChanged(object sender, EventArgs e)
        {
            CalcularValor();
        }

        private void alturaTextBox_TextChanged(object sender, EventArgs e)
        {
            CalcularValor();
        }

        private void materialComboBox_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}
