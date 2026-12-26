using System;
using System.IO.Ports;

namespace Arduino
{
    public class ComunicacaoSerial : IDisposable
    {
        private readonly SerialPort portaSerial;

        public ComunicacaoSerial()
        {
            portaSerial = new SerialPort(
                "COM5",
                9600,
                Parity.None,
                8,
                StopBits.One
            );
        }

        public bool EstaConectado()
        {
            return portaSerial.IsOpen;
        }

        public void Conectar()
        {
            if (!portaSerial.IsOpen)
            {
                portaSerial.Open();
            }
        }

        public void Desconectar()
        {
            if (portaSerial.IsOpen)
            {
                portaSerial.Close();
            }
        }

        public void Enviar(byte estado)
        {
            if (!portaSerial.IsOpen)
            {
                throw new InvalidOperationException(
                    "A porta serial não está conectada."
                );
                
            }

            byte[] dados = { estado };

            portaSerial.Write(dados, 0, 1);
            System.Diagnostics.Debug.WriteLine(
        "Byte enviado pela COM5: " + estado
    );
        }

        public void Dispose()
        {
            portaSerial.Dispose();
        }
    }
}