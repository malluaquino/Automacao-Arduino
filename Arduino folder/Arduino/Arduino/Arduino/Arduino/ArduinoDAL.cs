
using System;
using System.Data;
using System.Data.OleDb;
using System.IO;

namespace Arduino
{
    class ArduinoDAL
    {
        // Caminho do banco de dados
        private static string caminhoBanco =
            Path.Combine(AppDomain.CurrentDomain.BaseDirectory,
            "BDAutomacao.mdb");

        // String de conexão com o Access
        private static string strConexao =
            "Provider=Microsoft.ACE.OLEDB.16.0;Data Source=" +
            caminhoBanco + ";Persist Security Info=False;";

        private static OleDbConnection conn;

        private static OleDbCommand strSQL;


        public static void CriarBanco()
        {
            if (!File.Exists(caminhoBanco))
            {
                ADOX.Catalog catalogo = new ADOX.Catalog();

                catalogo.Create(
                    "Provider=Microsoft.ACE.OLEDB.16.0;" +
                    "Data Source=" + caminhoBanco + ";" +
                    "Jet OLEDB:Engine Type=5;"
                );

                System.Runtime.InteropServices.Marshal
                    .ReleaseComObject(catalogo);
            }
        }

        // Método para conectar ao banco
        public static void conecta()
        {
            if (!File.Exists(caminhoBanco))
            {
                throw new FileNotFoundException(
                    "Arquivo do banco de dados não encontrado.",
                    caminhoBanco);
            }

            conn = new OleDbConnection(strConexao);
            conn.Open();
        }

        // Método para criar a tabela de logs
        public static void CriarTabela()
        {
            using (OleDbConnection conexao =
                new OleDbConnection(strConexao))
            {
                conexao.Open();

                DataTable tabelas =
                    conexao.GetSchema("Tables");

                bool existe = false;

                foreach (DataRow tabela in tabelas.Rows)
                {
                    if (tabela["TABLE_NAME"].ToString()
                        == "LogsDispositivos")
                    {
                        existe = true;
                        break;
                    }
                }

                if (!existe)
                {
                    string sql = @"CREATE TABLE LogsDispositivos
                    (
                        Id COUNTER PRIMARY KEY,
                        DataHora DATETIME,
                        Dispositivo TEXT(20),
                        Acao TEXT(30)
                    )";

                    using (OleDbCommand comando =
                        new OleDbCommand(sql, conexao))
                    {
                        comando.ExecuteNonQuery();
                    }
                }
            }
        }


        public static int VerificarTabela()
        {
            using (OleDbConnection conexao =
                new OleDbConnection(strConexao))
            {
                conexao.Open();

                string sql =
                    "SELECT COUNT(*) FROM LogsDispositivos";

                using (OleDbCommand comando =
                    new OleDbCommand(sql, conexao))
                {
                    return Convert.ToInt32(
                        comando.ExecuteScalar());
                }
            }
        }



        // Método para registrar as ações
        public static void RegistrarLog(
            string dispositivo, string acao)
        {
            using (OleDbConnection conexao =
                new OleDbConnection(strConexao))
            {
                conexao.Open();

                string sql = @"INSERT INTO LogsDispositivos
                (DataHora, Dispositivo, Acao)
                VALUES (?, ?, ?)";

                using (OleDbCommand comando =
                    new OleDbCommand(sql, conexao))
                {
                    comando.Parameters.Add(
                        "DataHora", OleDbType.Date).Value =
                        DateTime.Now;

                    comando.Parameters.Add(
                        "Dispositivo", OleDbType.VarWChar, 20)
                        .Value = dispositivo;

                    comando.Parameters.Add(
                        "Acao", OleDbType.VarWChar, 30)
                        .Value = acao;

                    comando.ExecuteNonQuery();
                }
            }
        }


        public static DataTable ConsultarLogs()
        {
            using (OleDbConnection conexao =
                new OleDbConnection(strConexao))
            {
                conexao.Open();

                string sql = @"SELECT Id, DataHora,
                       Dispositivo, Acao
                       FROM LogsDispositivos
                       ORDER BY DataHora DESC, Id DESC";

                using (OleDbDataAdapter adaptador =
                    new OleDbDataAdapter(sql, conexao))
                {
                    DataTable tabela = new DataTable();

                    adaptador.Fill(tabela);

                    return tabela;
                }
            }
        }

    }
}
