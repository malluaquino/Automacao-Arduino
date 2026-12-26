using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Arduino
{
    public partial class HistoricoLogs : Form
    {
        public HistoricoLogs()
        {
            InitializeComponent();

            CarregarHistorico();
        }

        private void CarregarHistorico()
        {
            try
            {
                dgvHistorico.DataSource =
                    ArduinoDAL.ConsultarLogs();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Erro ao carregar histórico: " + ex.Message);
            }
        }

        private void HistoricoLogs_Load(object sender, EventArgs e)
        {

        }

        private void btnAtualizar_Click(object sender, EventArgs e)
        {
            CarregarHistorico();
        }

        private void lblTitulo_Click(object sender, EventArgs e)
        {

        }
    }
}
