using Estacionamento.Classe;
using MySql.Data.MySqlClient;
using Org.BouncyCastle.Tls;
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
    public partial class FrmCarros : Form
    {
        int codigoVagas = 0;
        public FrmCarros()
        {
            InitializeComponent();
        }
        private class ComboBoxItem
        {
            public string Text { get; set; }
            public string Value { get; set; }
            public override string ToString()
            {
                return Text;
            }
        }
        private void CarregarVagasLivres()
        {

            conexao com = new conexao();
            com.getConexao();

            com.conexaoProjeto.Open();
            string sql = "SELECT id, numero_vaga FROM vagas WHERE status = FALSE";
            MySqlCommand cmd = new MySqlCommand(sql, com.conexaoProjeto);
            MySqlDataReader reader = cmd.ExecuteReader();

            cmbVagas.Items.Clear();

            while (reader.Read())
            {
                cmbVagas.Items.Add(new ComboBoxItem
                {
                    Text = reader["numero_vaga"].ToString(),
                    Value = reader["id"].ToString()
                });
            }

            if (cmbVagas.Items.Count > 0)
                cmbVagas.SelectedIndex = 0;
            else
                MessageBox.Show("Todas as vagas estão ocupadas.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }


        private void timer1_Tick(object sender, EventArgs e)
        {

        }

        private void FrmCarros_Load(object sender, EventArgs e)
        {
            timerHora.Start();
            CarregarVagasLivres();
        }
        

        private void btnCadastrar_Click(object sender, EventArgs e)
            {
            try
            {
                conexao con = new conexao();
                con.getConexao();
                string sql = "Insert into veiculos(modelo,placa,cor,data_entrada,vaga_id) values(@modelo,@placa,@cor,@data,@vaga)";
                MySqlCommand comando = new MySqlCommand(sql, con.conexaoProjeto);
                comando.Parameters.AddWithValue("@modelo", txtModelo.Text);
                comando.Parameters.AddWithValue("@placa", TxtPlaca.Text);
                comando.Parameters.AddWithValue("@cor", txtCor.Text);
                comando.Parameters.AddWithValue("@Data", label.Text);
                comando.Parameters.AddWithValue("@vaga", cmbVagas.Text);


                con.conexaoProjeto.Open();
                if (Convert.ToInt32(comando.ExecuteNonQuery()) == 1)
                {
                    string sqlUpdate = "UPDATE vagas SET status = 1 WHERE numero_vaga = @vaga";
                    MySqlCommand cmdUpdate = new MySqlCommand(sqlUpdate, con.conexaoProjeto);
                    cmdUpdate.Parameters.AddWithValue("@vaga", cmbVagas.Text);
                    cmdUpdate.ExecuteNonQuery();
                    MessageBox.Show("Veiculo cadastrado com sucesso!");
                }
                else
                {
                    MessageBox.Show("Erro no cadastro!");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro:" + ex.Message);
            }
        }

        private void btnFoto_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.Filter = "Arquivos de Imagem| *.jpg;*.jpeg;*.png;*.bmp";
            openFileDialog.Title = "Selecione a Imagem do veiculo";
            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                string caminhocompletofotooriginal = openFileDialog.FileName;
                string nomeArquivo = Path.GetFileName(caminhocompletofotooriginal);
                string pastaDestino = Path.Combine(Application.StartupPath, "veiculo");
                if (!Directory.Exists(pastaDestino))
                {
                    Directory.CreateDirectory(pastaDestino);

                }
                string caminhodestino = Path.Combine(pastaDestino, nomeArquivo);
                try
                {
                    File.Copy(caminhocompletofotooriginal, caminhodestino, true);
                    lblFoto.Text = Path.Combine("veiculo", nomeArquivo);
                    Foto.Image = System.Drawing.Image.FromFile(lblFoto.Text);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Erro ao copiar a imagem:{ex.Message}", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    lblFoto.Text = "";
                }
            }
        }

        private void timerHora_Tick(object sender, EventArgs e)
        {
            lblHora.Text = DateTime.Now.ToString("HH:mm:ss");
        }

        private void lbl_Click(object sender, EventArgs e)
        {

        }

        private void cmbVagas_SelectedIndexChanged(object sender, EventArgs e)
        {
            // codigoVagas = Convert.ToInt32(((DataRowView)cmbVagas.SelectedItem)[cmbVagas.]);
        }

        private void dgvEntrada_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
           
        }

        private void lblEntrada_Click(object sender, EventArgs e)
        {

        }
    }
}
