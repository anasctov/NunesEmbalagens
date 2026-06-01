using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

using MySql.Data.MySqlClient;

namespace FormPrincipal
{
    public partial class UserControl1 : UserControl
    {
        string dataStr = "server=Localhost;uid=root;password=;database=db_nunesEmbalagens;";
        int id = -1;
        public UserControl1()
        {
            InitializeComponent();
        }

        private void txtNome_TextChanged(object sender, EventArgs e)
        {

        }
        private void AtualizarGrid()
        {
            MySqlConnection conexao = new MySqlConnection(dataStr);
            try
            {
                conexao.Open();
                string sql = "SELECT id, nome, endereco, contato, produto, quantidade, dataEntrega, _status FROM pedido";
                MySqlCommand adp = new MySqlCommand(sql, conexao);

                DataTable tabelaDePedido = new DataTable();
                MySqlDataAdapter adapter = new MySqlDataAdapter(adp);
                adapter.Fill(tabelaDePedido);

                dataGridView1.DataSource = tabelaDePedido;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}");
            }
            finally
            {
                conexao.Close();
            }
        }

        private void btnAdicionar_Click(object sender, EventArgs e)
        {
            MySqlConnection conexao = new MySqlConnection(dataStr);

            string sql = "INSERT INTO pedido (nome, endereco, contato, produto, quantidade, dataEntrega, _status)" +
                "VALUES (@nome,@endereco,@contato,@produto,@quantidade,@dataEntrega,@status)";

            MySqlCommand comando = new MySqlCommand(sql, conexao);
            try
            {
                comando.Parameters.AddWithValue("@nome", txtNome.Text);
                comando.Parameters.AddWithValue("@endereco", txtEndereco.Text);
                comando.Parameters.AddWithValue("@contato", txtContato.Text);
                comando.Parameters.AddWithValue("@produto", cmbProduto.Text);
                comando.Parameters.AddWithValue("@quantidade", nudQtde.Value);
                comando.Parameters.AddWithValue("@dataEntrega", dateTime.Value);
                comando.Parameters.AddWithValue("@status", cmbStatus.Text);

                conexao.Open();
                comando.ExecuteNonQuery();
                MessageBox.Show("Pedido cadastrado com sucesso!");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao cadastrar o pedido: " + ex.Message);
            }
            finally
            {
                conexao.Close();
            }

            AtualizarGrid();
        }

        private void btnAtualizar_Click(object sender, EventArgs e)
        {
            MySqlConnection conexao = new MySqlConnection(dataStr);

            string sql = "UPDATE pedido SET nome = @nome, endereco = @endereco, contato = @contato, produto = @produto," +
                " quantidade = @quantidade, dataEntrega = @dataEntrega, _status = @status WHERE id = @id;";

            MySqlCommand comando = new MySqlCommand(sql, conexao);

            try
            {
                comando.Parameters.AddWithValue("@id", id);
                comando.Parameters.AddWithValue("@nome", txtNome.Text);
                comando.Parameters.AddWithValue("@endereco", txtEndereco.Text);
                comando.Parameters.AddWithValue("@contato", txtContato.Text);
                comando.Parameters.AddWithValue("@produto", cmbProduto.Text);
                comando.Parameters.AddWithValue("@quantidade", nudQtde.Value);
                comando.Parameters.AddWithValue("@dataEntrega", dateTime.Value);
                comando.Parameters.AddWithValue("@status", cmbStatus.Text);

                conexao.Open();
                comando.ExecuteNonQuery();
                MessageBox.Show("Pedido atualizado com sucesso!");

            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao atualizar o pedido: " + ex.Message);
            }
            finally
            {
                conexao.Close();
            }

            AtualizarGrid();
        }

        private void UserControl1_Load(object sender, EventArgs e)
        {
            AtualizarGrid();
            CarregarProdutos();
            CarregarStatus();
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            id = Convert.ToInt32(dataGridView1.Rows[e.RowIndex].Cells["id"].Value);
            txtNome.Text = dataGridView1.Rows[e.RowIndex].Cells["nome"].Value.ToString();
            txtEndereco.Text = dataGridView1.Rows[e.RowIndex].Cells["endereco"].Value.ToString();
            txtContato.Text = dataGridView1.Rows[e.RowIndex].Cells["contato"].Value.ToString();
            cmbProduto.Text = dataGridView1.Rows[e.RowIndex].Cells["produto"].Value.ToString();
            /*nudQtde.Text = dataGridView1.Rows[e.RowIndex].Cells["quantidade"].Value.ToString();
            dateTime.Text = dataGridView1.Rows[e.RowIndex].Cells["dataEntrega"].Value.ToString();
            cmbStatus.Text = dataGridView1.Rows[e.RowIndex].Cells["_status"].Value.ToString();*/

            nudQtde.Value = Convert.ToDecimal(dataGridView1.Rows[e.RowIndex].Cells["quantidade"].Value);
            dateTime.Value = Convert.ToDateTime(dataGridView1.Rows[e.RowIndex].Cells["dataEntrega"].Value);
            cmbStatus.Text = dataGridView1.Rows[e.RowIndex].Cells["_status"].Value.ToString();

        }

        private void btnExcluir_Click(object sender, EventArgs e)
        {
            MySqlConnection conexao = new MySqlConnection(dataStr);

            string sql = "DELETE FROM pedido WHERE id = @id;";

            MySqlCommand comando = new MySqlCommand(sql, conexao);

            try
            {
                conexao.Open();
                comando.Parameters.AddWithValue("@id", id);
                comando.ExecuteNonQuery();
                MessageBox.Show("Pedido removido com sucesso!");

            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao remover o pedido: " + ex.Message);
            }
            finally
            {
                conexao.Close();
            }

            AtualizarGrid();
        }
        private void CarregarProdutos()
        {
            MySqlConnection conexao = new MySqlConnection(dataStr);

            try
            {
                conexao.Open();

                string sql = "SELECT id_produto, nome, preco FROM produto";
                MySqlCommand comando = new MySqlCommand(sql, conexao);

                MySqlDataReader reader = comando.ExecuteReader();

                DataTable dt = new DataTable();
                dt.Load(reader);

                cmbProduto.DataSource = dt;

                // O que aparece no ComboBox
                cmbProduto.DisplayMember = "nome";

                // Valor interno (id)
                cmbProduto.ValueMember = "id_produto";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao carregar produtos: " + ex.Message);
            }
            finally
            {
                conexao.Close();
            }
        }
        private void CarregarStatus()
        {
            MySqlConnection conexao = new MySqlConnection(dataStr);

            try
            {
                conexao.Open();

                string sql = "SELECT id, descricao FROM _status";
                MySqlCommand comando = new MySqlCommand(sql, conexao);

                MySqlDataReader reader = comando.ExecuteReader();

                DataTable dt = new DataTable();
                dt.Load(reader);

                cmbStatus.DataSource = dt;

                // O que aparece no ComboBox
                cmbStatus.DisplayMember = "descricao";

                // Valor interno (id)
                cmbStatus.ValueMember = "id";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao carregar produtos: " + ex.Message);
            }
            finally
            {
                conexao.Close();
            }
        }
    }
}
