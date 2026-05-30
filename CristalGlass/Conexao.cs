using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Npgsql;
using System.Data;

namespace CristalGlass
{
    public class Conexao
    {
        private NpgsqlConnection con = new NpgsqlConnection(
     "Host=localhost;" +
     "Port=5433;" +
     "Database=vidracaria;" +
     "Username=postgres;" +
     "Password=1227");

        public NpgsqlConnection AbrirConexao()
        {
            if (con.State == ConnectionState.Closed)
            {
                con.Open();
            }

            return con;
        }

        public void FecharConexao()
        {
            if (con.State == ConnectionState.Open)
            {
                con.Close();
            }
        }
    }
}
