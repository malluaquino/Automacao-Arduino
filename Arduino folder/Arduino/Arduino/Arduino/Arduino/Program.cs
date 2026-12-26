using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Arduino
{
    static class Program
    {
        /// <summary>
        /// Ponto de entrada principal para o aplicativo.
        /// </summary>
        [STAThread]

        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // Cria o banco caso ainda não exista
            ArduinoDAL.CriarBanco();

            // Cria a tabela de registros
            ArduinoDAL.CriarTabela();

            // Abre a interface do Arduino
            Application.Run(new ArduinoIHM());
        }

    }
}
