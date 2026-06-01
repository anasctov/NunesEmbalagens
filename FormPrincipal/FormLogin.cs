using MySql.Data.MySqlClient;
using System;
using System.Windows.Forms;

namespace FormPrincipal
{
    public partial class FormLogin : Form
    {
        string dataStr = "server = Localhost; uid=root;password=;database=db_nunesEmbalagens;";

        public FormLogin()
        {
            InitializeComponent();
        }

        private void btnEntrar_Click(object sender, EventArgs e)
        {

        }

        private void btnEntrar_Click_1(object sender, EventArgs e)
        {
            MySqlConnection conexao = new MySqlConnection(dataStr);

            try
            {
                conexao.Open();

                string sql = "SELECT * FROM usuarios WHERE usuario=@usuario AND senha=@senha";

                MySqlCommand comando = new MySqlCommand(sql, conexao);

                comando.Parameters.AddWithValue("@usuario", txtUsuario.Text);
                comando.Parameters.AddWithValue("@senha", txtSenha.Text);

                MySqlDataReader dr = comando.ExecuteReader();

                if (dr.HasRows)
                {
                    MessageBox.Show("Login realizado com sucesso!");

                    FormMain tela = new FormMain();
                    tela.Show();

                    this.Hide();
                }
                else
                {
                    MessageBox.Show("Usuário ou senha inválidos!");
                }
            }
            catch (Exception erro)
            {
                MessageBox.Show("Erro: " + erro.Message);
            }
            finally
            {
                 conexao.Close();
            }

        }


        private void txtUsuario_TextChanged(object sender, EventArgs e)
        {

        }
    }
}