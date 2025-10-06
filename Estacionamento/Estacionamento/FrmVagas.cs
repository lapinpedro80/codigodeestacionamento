using Estacionamento.Classe;
using MySql.Data.MySqlClient;
using Org.BouncyCastle.Crypto.Generators;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Estacionamento
{
    public partial class FrmVagas : Form
    {
        public FrmVagas()
        {
            InitializeComponent();
        }

        private void btnCadastar_Click(object sender, EventArgs e)
        {
            try
            {
                conexao com = new conexao();
                com.getConexao();
                string sql = "insert into vagas(numero_vaga) values (@vaga)";
                MySqlCommand command = new MySqlCommand(sql, com.conexaoProjeto);
                command.Parameters.AddWithValue("vaga", txtVaga.Text);
                com.conexaoProjeto.Open();
                if (command.ExecuteNonQuery() == 1)
                {
                    MessageBox.Show("Cadastrado com sucesso");
                }
                else
                {
                    MessageBox.Show("Erro no cadastro");
                }
                com.conexaoProjeto.Close();
            }
            catch (Exception ex)

            {
                MessageBox.Show("Erro" + ex.Message);
            }
        }
    }    
}
