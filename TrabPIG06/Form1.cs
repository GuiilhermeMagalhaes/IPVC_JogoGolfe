using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace TrabPIG06
{
    public partial class Form1 : Form
    {

        Bola bola = new Bola(20, 20, 10);
        Buraco buraco = new Buraco(200, 200, 15);
        List<Obstaculo> obstaculos = new List<Obstaculo>();

        private readonly Random random = new Random();

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            GerarObstaculos(3, 5);

        }

        private void sairToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

            int comprimentoPainel = painelCampo.ClientSize.Width;
            int alturaPainel = painelCampo.ClientSize.Height;

            SolidBrush sBrush = new SolidBrush(Color.Gray);
            SolidBrush sBrush2 = new SolidBrush(Color.Brown);

            e.Graphics.FillEllipse(sBrush, 50, 150, bola.getRaio() * 2, bola.getRaio() * 2);
            e.Graphics.FillEllipse(sBrush2, comprimentoPainel - 50, alturaPainel - 100, buraco.getRaio() * 2, buraco.getRaio() * 2);


            foreach (var obstaculo in obstaculos)
            {
                Pen pen = new Pen(Color.Brown, obstaculo.getESP());
                if (obstaculo.getEHCurvo() == false)
                {
                    e.Graphics.DrawLine(pen, obstaculo.getPInicial(), obstaculo.getPFinal());
                }
                else {
                    //para o obstaculo curvo
                    PointF cantoSuperiorEsquerdo = obstaculo.getPInicial();
                    PointF cantoInferiorDireito = obstaculo.getPFinal();

                    float largura = cantoInferiorDireito.X - cantoSuperiorEsquerdo.X;
                    float altura = cantoInferiorDireito.Y - cantoSuperiorEsquerdo.Y;

                    e.Graphics.DrawArc(pen, cantoSuperiorEsquerdo.X, cantoSuperiorEsquerdo.Y, largura, altura, obstaculo.getAngInicial(), obstaculo.getAngDeslo());
                }
            }

        }


        private void GerarObstaculos(int minimo, int maximo)
        {
            obstaculos.Clear();
            int quantidade = random.Next(minimo, maximo + 1);

            float folga = 25;
            float diametroBola = bola.getRaio() * 2;
            float diametroBuraco = buraco.getRaio() * 2;

            RectangleF zonaBola = new RectangleF(50, 150, diametroBola, diametroBola);
            zonaBola.Inflate(folga, folga);

            RectangleF zonaBuraco = new RectangleF(
                painelCampo.ClientSize.Width - 50,
                painelCampo.ClientSize.Height - 100,
                diametroBuraco,
                diametroBuraco);
            zonaBuraco.Inflate(folga, folga);

            for (int i = 0; i < quantidade; i++)
            {

                bool ehCurvo = random.Next(2) == 1;

            int largura = ehCurvo ? 70 : 0;
            int altura = ehCurvo ? 70 : 40;
            int margem = 20;

            int xMaximo = painelCampo.ClientSize.Width - largura - margem;
            int yMaximo = painelCampo.ClientSize.Height - altura - margem;

            if (xMaximo < margem || yMaximo < margem)
            {
                continue;
            }

                for (int tentativa = 0; tentativa < 30; tentativa++)
                {
                    int x = random.Next(margem, xMaximo + 1);
                    int y = random.Next(margem, yMaximo + 1);

                    RectangleF caixaObstaculo = new RectangleF(x, y, largura, altura);
                    caixaObstaculo.Inflate(2.5f, 2.5f);

                    if (caixaObstaculo.IntersectsWith(zonaBola) ||
                        caixaObstaculo.IntersectsWith(zonaBuraco))
                    {
                        continue;
                    }

                    float folgaEntreObstaculos = 20;
                    bool demasiadoPerto = false;

                    foreach (Obstaculo existente in obstaculos)
                    {
                        PointF inicioExistente = existente.getPInicial();
                        PointF fimExistente = existente.getPFinal();

                        RectangleF caixaExistente = RectangleF.FromLTRB(
                            inicioExistente.X,
                            inicioExistente.Y,
                            fimExistente.X,
                            fimExistente.Y);

                        float margemExistente = existente.getESP() / 2f + folgaEntreObstaculos;
                        caixaExistente.Inflate(margemExistente, margemExistente);

                        if (caixaObstaculo.IntersectsWith(caixaExistente))
                        {
                            demasiadoPerto = true;
                            break;
                        }
                    }

                    if (demasiadoPerto)
                    {
                        continue;
                    }

                    PointF inicio = new PointF(x, y);
                    PointF fim = new PointF(x + largura, y + altura);

                    if (ehCurvo)
                    {
                        obstaculos.Add(new Obstaculo(inicio, fim, 5, 60, 120, true));
                    }
                    else
                    {
                        obstaculos.Add(new Obstaculo(inicio, fim, 5, false));
                    }

                    break;
                }

            }
        }

        private void novoJogoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            using (FormNovoJogo janela = new FormNovoJogo())
            {
                if (janela.ShowDialog(this) == DialogResult.OK)
                {
                    GerarObstaculos(janela.Minimo, janela.Maximo);
                    painelCampo.Invalidate();
                }
            }
        }
    }
}
