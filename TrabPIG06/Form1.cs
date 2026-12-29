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

        Bola bola = new Bola(60, 160, 10);
        Buraco buraco;
        List<Obstaculo> obstaculos = new List<Obstaculo>();
        private int larguraCampo;
        private int alturaCampo;
        private Timer temporizador;

        private readonly Random random = new Random();

        private bool aPrepararTacada = false;
        private PointF pontoInicialRato;
        private PointF pontoAtualRato;

        public Form1()
        {
            InitializeComponent();

            //criar e configurar o Timer
            temporizador = new Timer();
            temporizador.Interval = 16;
            temporizador.Tick += Temporizador_Tick;

            painelCampo.MouseDown += PainelCampo_MouseDown;
            painelCampo.MouseMove += PainelCampo_MouseMove;
            painelCampo.MouseUp += PainelCampo_MouseUp;
        }

        private void PainelCampo_MouseDown(object sender, MouseEventArgs e)
        {
            //so permite preparar a tacada se a bola estiver parada
            if (e.Button != MouseButtons.Left || !bola.EstaParada())
            {
                return;
            }

            //converter a posição do rato para as coordenadas do campo
            float escalaX = (float)painelCampo.ClientSize.Width / larguraCampo;
            float escalaY = (float)painelCampo.ClientSize.Height / alturaCampo;
            float escala = Math.Min(escalaX, escalaY);

            if (escala <= 0)
            {
                return;
            }

            PointF posicaoRato = new PointF(e.X / escala, e.Y / escala);

            //calcular a distância entre o rato e o centro da bola
            float dx = posicaoRato.X - bola.getX();
            float dy = posicaoRato.Y - bola.getY();

            float distancia = (float)Math.Sqrt(dx * dx + dy * dy);

            //só inicia a tacada se o jogador clicar na bola
            if (distancia <= bola.getRaio() + 5)
            {
                aPrepararTacada = true;
                pontoInicialRato = posicaoRato;
                pontoAtualRato = posicaoRato;
            }
        }

        private void PainelCampo_MouseMove(object sender, MouseEventArgs e)
        {
            if (!aPrepararTacada)
            {
                return;
            }

            float escalaX = (float)painelCampo.ClientSize.Width / larguraCampo;
            float escalaY = (float)painelCampo.ClientSize.Height / alturaCampo;
            float escala = Math.Min(escalaX, escalaY);

            if (escala <= 0)
            {
                return;
            }

            pontoAtualRato = new PointF(e.X / escala, e.Y / escala);

            //atualizar o painel para mostrar a linha da tacada 
            painelCampo.Invalidate();
        }

        private void PainelCampo_MouseUp(object sender, MouseEventArgs e)
        {
            if (!aPrepararTacada)
            {
                return;
            }

            float escalaX = (float)painelCampo.ClientSize.Width / larguraCampo;
            float escalaY = (float)painelCampo.ClientSize.Height / alturaCampo;
            float escala = Math.Min(escalaX, escalaY);

            if (escala <= 0)
            {
                return;
            }

            pontoAtualRato = new PointF(e.X / escala, e.Y / escala);

            //calcular a velocidade a partir do arrastamento
            float vx = (pontoInicialRato.X - pontoAtualRato.X) * 0.15f;
            float vy = (pontoInicialRato.Y - pontoAtualRato.Y) * 0.15f;

            //limitar a velocidade máxima
            float velocidadeMaxima = 12;
            float velocidade = (float)Math.Sqrt(vx * vx + vy * vy);

            if (velocidade > velocidadeMaxima)
            {
                vx = vx / velocidade * velocidadeMaxima;
                vy = vy / velocidade * velocidadeMaxima;
            }

            aPrepararTacada = false;

            //só lança a bola se o arrastamento tiver dimensão suficiente
            if (velocidade > 0.5f)
            {
                bola.DefinirVelocidade(vx, vy);
                temporizador.Start();
            }

            painelCampo.Invalidate();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            larguraCampo = painelCampo.ClientSize.Width;
            alturaCampo = painelCampo.ClientSize.Height;

            float raioBuraco = 15;
            float centroX = larguraCampo - 50 + raioBuraco;
            float centroY = alturaCampo - 100 + raioBuraco;

            buraco = new Buraco(centroX, centroY, raioBuraco);
            GerarObstaculos(3, 5);

            // TESTE TEMPORÁRIO DA ANIMAÇÃO
            /*bola.DefinirVelocidade(3, 2);
            temporizador.Start();*/

        }   

        private void sairToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

            if (larguraCampo <= 0 || alturaCampo <= 0 || buraco == null)
            {
                return;
            }

            float escalaX = (float)painelCampo.ClientSize.Width / larguraCampo;
            float escalaY = (float)painelCampo.ClientSize.Height / alturaCampo;
            float escala = Math.Min(escalaX, escalaY);

            if (escala <= 0)
            {
                return;
            }

            e.Graphics.ScaleTransform(escala, escala);

            int comprimentoPainel = painelCampo.ClientSize.Width;
            int alturaPainel = painelCampo.ClientSize.Height;

            SolidBrush sBrush = new SolidBrush(Color.Gray);
            SolidBrush sBrush2 = new SolidBrush(Color.Brown);

            float raioBola = bola.getRaio();


            //bola
            e.Graphics.FillEllipse(
                sBrush,
                bola.getX() - raioBola,
                bola.getY() - raioBola,
                raioBola * 2,
                raioBola * 2
             );


            //buraco
            float raioBuraco = buraco.getRaio();

            e.Graphics.FillEllipse(
                sBrush2,
                buraco.getX() - raioBuraco,
                buraco.getY() - raioBuraco,
                raioBuraco * 2,
                raioBuraco * 2);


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

            //desenhar a linha de indicação da tacada
            if (aPrepararTacada)
            {
                using (Pen pen = new Pen(Color.Red, 2))
                {
                    e.Graphics.DrawLine(
                        pen,
                        bola.getX(),
                        bola.getY(),
                        pontoAtualRato.X,
                        pontoAtualRato.Y
                    );
                }
            }

        }


        private void GerarObstaculos(int minimo, int maximo)
        {
            obstaculos.Clear();
            int quantidade = random.Next(minimo, maximo + 1);

            float folga = 25;
            float raioBola = bola.getRaio();
            float diametroBola = raioBola * 2;

            RectangleF zonaBola = new RectangleF(
                bola.getX() - raioBola,
                bola.getY() - raioBola,
                diametroBola,
                diametroBola);

            zonaBola.Inflate(folga, folga);

            float raioBuraco = buraco.getRaio();
            float diametroBuraco = raioBuraco * 2;

            RectangleF zonaBuraco = new RectangleF(
                buraco.getX() - raioBuraco,
                buraco.getY() - raioBuraco,
                diametroBuraco,
                diametroBuraco);

            zonaBuraco.Inflate(folga, folga);

            for (int i = 0; i < quantidade; i++)
            {

                bool ehCurvo = random.Next(2) == 1;

            int largura = ehCurvo ? 70 : 0;
            int altura = ehCurvo ? 70 : 40;
            int margem = 20;

            int xMaximo = larguraCampo - largura - margem;
            int yMaximo = alturaCampo - altura - margem;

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

        private void painelCampo_SizeChanged(object sender, EventArgs e)
        {
            painelCampo.Invalidate();
        }

        private void Temporizador_Tick(object sender, EventArgs e)
        {
            //se a bola estiver parada, não há nada para atualizar
            if (bola.EstaParada())
            {
                temporizador.Stop();
                return;
            }

            //atulizar a posição da bola
            bola.Mover();

            //aplicar atrito
            bola.AplicarAtrito(0.99f);

            //verificar se a bola já parou
            if (bola.EstaParada())
            {
                temporizador.Stop();
            }

            //pedir ao painel para ser redesenhado
            painelCampo.Invalidate();
        }
    }
}
