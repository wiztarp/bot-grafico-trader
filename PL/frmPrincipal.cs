using System;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Imaging;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using System.Diagnostics;
using System.IO;

namespace BotGraficoTrader
{
    public partial class frmPrincipal : Form
    {
        [DllImport("user32.dll", SetLastError = true)]
        static extern IntPtr FindWindow(string lpClassName, string lpWindowName);

        [DllImport("user32.dll")]
        static extern bool GetWindowRect(IntPtr hWnd, out RECT lpRect);

        [StructLayout(LayoutKind.Sequential)]
        public struct RECT
        {
            public int Left;
            public int Top;
            public int Right;
            public int Bottom;
        }

        public frmPrincipal()
        {
            InitializeComponent();
        }

        private void btnIniciar_Click(object sender, EventArgs e)
        {
            CapturaPrint();
            timerCaptura.Start();
            btnIniciar.Enabled = false;
            btnParar.Enabled = true;
        }

        private void timerCaptura_Tick(object sender, EventArgs e)
        {
            CapturaPrint();
        }

        private void CapturaPrint()
        {
            try
            {
                //int x = 1351;
                //int y = 620;
                //int width = 1544;
                //int height = 912;

                //using (Bitmap bmp = new Bitmap(width, height))
                //{
                //    using (Graphics g = Graphics.FromImage(bmp))
                //    {
                //        g.CopyFromScreen(x, y, 0, 0, new Size(width, height));
                //    }

                //    string pasta = @"C:\BotGrafico";
                //    if (!Directory.Exists(pasta))
                //        Directory.CreateDirectory(pasta);

                //    string caminhoImagem = Path.Combine(pasta, $"grafico {DateTime.Now:HH mm ss}.png");
                //    bmp.Save(caminhoImagem, ImageFormat.Png);
                //}

                using (Bitmap bmp = new Bitmap(1351, 620)) // Largura x Altura
                {
                    using (Graphics g = Graphics.FromImage(bmp))
                    {
                        g.CopyFromScreen(new Point(194, 293), Point.Empty, new Size(1351, 620)); // X e Y
                    }

                    string pasta = @"C:\BotGrafico";
                    if (!Directory.Exists(pasta))
                        Directory.CreateDirectory(pasta);

                    string caminhoImagem = Path.Combine(pasta, $"grafico {DateTime.Now:HH mm ss}.png");
                    bmp.Save(caminhoImagem, ImageFormat.Png);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao tirar print da área fixa: " + ex.Message);
            }
        }

        private void btnParar_Click(object sender, EventArgs e)
        {
            timerCaptura.Stop();
            timerFechamentoVela.Stop();
            btnIniciar.Enabled = true;
            btnFechamento.Enabled = true;
            btnParar.Enabled = false;
            MessageBox.Show("Captura parada.");
        }

        private void btnCapturaManual_Click(object sender, EventArgs e)
        {
            CapturaPrint();
        }

        private void btnFechamento_Click(object sender, EventArgs e)
        {
            CapturaPrint();
            timerFechamentoVela.Start();
            btnFechamento.Enabled = false;
            btnParar.Enabled = true;
        }

        private void timerFechamentoVela_Tick(object sender, EventArgs e)
        {
            CapturaPrint();
        }
    }
}
