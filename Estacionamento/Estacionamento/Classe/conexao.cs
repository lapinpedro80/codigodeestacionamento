using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Estacionamento.Classe
{
    public class conexao
    {
        static private string servidor = "localhost";
        static private string banco = "estacionamento";
        public MySqlConnection conexaoProjeto = null;
        static private string conexaobd = "server=" + servidor +";database=" + banco + ";user id=root;password=''";
        public MySqlConnection getConexao()
        {
            conexaoProjeto = new MySqlConnection(conexaobd);
            return conexaoProjeto;
        }
    }
}


