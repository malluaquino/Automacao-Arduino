using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Arduino
{
    public partial class ArduinoIHM : Form
    {
        // Comunicação serial
        private readonly ComunicacaoSerial comunicacao =
            new ComunicacaoSerial();

        // efeitinho
        private bool efeitoExecutando = false;

        public ArduinoIHM()
        {
            InitializeComponent();
            Estilizar(this);
            AtualizarTela();
            lblStatusConexao.Text = "● Desconectado";
            lblStatusConexao.ForeColor = Color.Gray;
        }

        // Atualização das lampadas
        private void AtualizarLampada(int numero, bool ligada)
        {
            PictureBox pic = this.Controls.Find(
                "picLamp" + numero, true
            ).FirstOrDefault() as PictureBox;

            if (pic == null)
                return;

            pic.Image = ligada
                ? Properties.Resources.LampadaAcesa_png
                : Properties.Resources.LampadaApagada_png;
            Label status = this.Controls.Find(
        "lblStatus" + numero, true
    ).FirstOrDefault() as Label;

            if (status != null)
            {
                status.Text = ligada ? "Ligada" : "Desligada";

                if (ligada)
                {
                    status.BackColor = Color.FromArgb(255, 240, 191);
                    status.ForeColor = Color.FromArgb(153, 106, 18);
                }
                else
                {
                    status.BackColor = Color.FromArgb(240, 233, 249);
                    status.ForeColor = Color.FromArgb(121, 86, 155);
                }
            }
        }

        private void AtualizarTodasLampadas()
        {
            int estado = ArduinoBLL.getDisplay();

            for (int i = 1; i <= 8; i++)
            {
                bool ligada =
                    (estado & (1 << (i - 1))) != 0;

                AtualizarLampada(i, ligada);
            }
        }

        private void AtualizarTela()
        {
            AtualizarTodasLampadas();

            textBox1.Text = ArduinoBLL.mostraBits(
                ArduinoBLL.getDisplay()
            );

            for (int i = 1; i <= 8; i++)
            {
                Button botao = this.Controls.Find(
                    "button" + i, true
                ).FirstOrDefault() as Button;

                if (botao == null)
                    continue;

                bool ligada = (ArduinoBLL.getDisplay()
                    & (1 << (i - 1))) != 0;

                botao.Text = ligada ? "Desligar" : "Ligar";
                botao.BackColor = ligada
                    ? Color.PaleVioletRed
                    : Color.LightGray;
            }
        }
        // estado dos bytes e envia
        private bool AlterarEstado(int novoEstado)
        {
            if (novoEstado < 0 || novoEstado > 255)
                return false;

            try
            {
                // Envia um unico byte binario
                comunicacao.Enviar((byte)novoEstado);

                // Atualiza o estado armazenado na BLL
                ArduinoBLL.setDisplay(novoEstado);

                // Atualiza as imagens e os bits na tela
                AtualizarTela();

                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Erro ao enviar comando: " + ex.Message
                );

                return false;
            }
        }
        // clica na lampada e acende

        private void ClicarLampada(int numero)
        {
            if (efeitoExecutando)
                return;

            if (numero < 1 || numero > 8)
                return;

            int estado = ArduinoBLL.getDisplay();

            int mascara = 1 << (numero - 1);

            int novoEstado = estado ^ mascara;

            if (AlterarEstado(novoEstado))
            {
                string acao = (novoEstado & mascara) != 0
                    ? "LIGAR"
                    : "DESLIGAR";

                SalvarLog("LED " + numero, acao);
            }
        }


        private void pictureBox1_Click(object sender, EventArgs e)
        {
            ClicarLampada(1);
        }

        private void picLamp2_Click(object sender, EventArgs e)
        {
            ClicarLampada(2);
        }

        private void picLamp3_Click(object sender, EventArgs e)
        {
            ClicarLampada(3);
        }

        private void picLamp4_Click(object sender, EventArgs e)
        {
            ClicarLampada(4);
        }

        private void picLamp5_Click(object sender, EventArgs e)
        {
            ClicarLampada(5);
        }

        private void picLamp6_Click(object sender, EventArgs e)
        {
            ClicarLampada(6);
        }

        private void picLamp7_Click(object sender, EventArgs e)
        {
            ClicarLampada(7);
        }

        private void picLamp8_Click(object sender, EventArgs e)
        {
            ClicarLampada(8);
        }
        private void tratarBotoes(object sender, EventArgs e)
        {
            Button botao = sender as Button;

            if (botao == null || botao.Tag == null)
                return;

            int numero;

            if (int.TryParse(botao.Tag.ToString(), out numero))
            {
                ClicarLampada(numero);
            }
        }
        // liga tudo fi 
        private void button9_Click(object sender, EventArgs e)
        {
            if (efeitoExecutando)
                return;

            if (AlterarEstado(255))
            {
                SalvarLog("TODOS", "LIGAR TODOS");
            }
        }
        // desliga tudo
        private void btnDesliga_Click(object sender, EventArgs e)
        {
            if (efeitoExecutando)
                return;

            if (AlterarEstado(0))
            {
                SalvarLog("TODOS", "DESLIGAR TODOS");
            }

        }
        // alarme 
        private async void button10_Click(object sender, EventArgs e)
        {
            if (efeitoExecutando)
                return;

            efeitoExecutando = true;
            button10.Enabled = false;

            try
            {
                bool sucesso = true;

                for (int i = 0; i < 5; i++)
                {
                    if (!AlterarEstado(255))
                    {
                        sucesso = false;
                        break;
                    }

                    await Task.Delay(200);

                    if (!AlterarEstado(0))
                    {
                        sucesso = false;
                        break;
                    }

                    await Task.Delay(200);
                }

                if (sucesso)
                {
                    SalvarLog("TODOS", "ALARME");
                }
            }
            finally
            {
                efeitoExecutando = false;
                button10.Enabled = true;
            }
        }
      
        // conecta arduino
        private void btnConectar_Click(object sender, EventArgs e)
        {
            try
            {
                comunicacao.Conectar();

                comunicacao.Enviar(
                    (byte)ArduinoBLL.getDisplay()
                );

                lblStatusConexao.Text = "● COM5 conectada";
                lblStatusConexao.ForeColor = Color.SeaGreen;

                MessageBox.Show("Porta serial conectada!");
            }
            catch (Exception ex)
            {
                lblStatusConexao.Text = comunicacao.EstaConectado()
                    ? "● COM5 aberta — erro no envio"
                    : "● Desconectado";

                lblStatusConexao.ForeColor = Color.IndianRed;

                MessageBox.Show(
                    "Erro na conexão: " + ex.Message
                );
            }
        }
        // desconecta o arduino 
        private void btnDesconectar_Click(object sender, EventArgs e)
        {
            if (efeitoExecutando)
                return;

            try
            {
                comunicacao.Desconectar();

                lblStatusConexao.Text = "● Desconectado";
                lblStatusConexao.ForeColor = Color.Gray;

                MessageBox.Show("Porta serial desconectada!");
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Erro ao desconectar: " + ex.Message
                );
            }
        }
        protected override void OnFormClosed(
            FormClosedEventArgs e)
        {
            comunicacao.Dispose();

            base.OnFormClosed(e);
        }

        private async void btnSequencial_Click(object sender, EventArgs e)
        {
            if (efeitoExecutando)
                return;

            efeitoExecutando = true;

            try
            {
                bool sucesso = AlterarEstado(0);

                if (sucesso)
                {
                    await Task.Delay(300);

                    byte[] sequencia =
                    {
                1, 3, 7, 15, 31, 63, 127, 255
            };

                    foreach (byte estado in sequencia)
                    {
                        if (!AlterarEstado(estado))
                        {
                            sucesso = false;
                            break;
                        }

                        await Task.Delay(300);
                    }
                }

                if (sucesso)
                {
                    SalvarLog("TODOS", "SEQUENCIAL");
                }
            }
            finally
            {
                efeitoExecutando = false;
            }

        }
        // arredondar os bagulho do form
        private void Arredondar(Control controle, int raio)
        {
            if (controle.Width <= 0 || controle.Height <= 0)
                return;

            int d = Math.Min(
                raio * 2,
                Math.Min(controle.Width, controle.Height)
            );

            using (GraphicsPath caminho = new GraphicsPath())
            {
                caminho.AddArc(0, 0, d, d, 180, 90);
                caminho.AddArc(controle.Width - d, 0, d, d, 270, 90);
                caminho.AddArc(controle.Width - d,
                    controle.Height - d, d, d, 0, 90);
                caminho.AddArc(0, controle.Height - d,
                    d, d, 90, 90);

                caminho.CloseFigure();

                Region anterior = controle.Region;
                controle.Region = new Region(caminho);
                anterior?.Dispose();
            }
        }

        private void Estilizar(Control container)
        {
            foreach (Control controle in container.Controls)
            {
                if (controle is Panel)
                    Arredondar(controle, 18);

                if (controle is Button botao)
                {
                    botao.FlatStyle = FlatStyle.Flat;
                    botao.FlatAppearance.BorderSize = 0;
                    Arredondar(botao, 12);
                }

                if (controle.HasChildren)
                    Estilizar(controle);
            }
        }

        private void históricoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            using (HistoricoLogs historico = new HistoricoLogs())
            {
                historico.ShowDialog();
            }
        }
        private void SalvarLog(string dispositivo, string acao)
        {
            try
            {
                ArduinoDAL.RegistrarLog(dispositivo, acao);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Erro ao salvar no banco: " + ex.Message
                );
            }
        }

        
    }
}