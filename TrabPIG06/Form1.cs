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

        private bool bolaNoBuraco = false;

        private int numeroTacadas = 0;
        private ToolStripLabel etiquetaTacadas;

        //guardar um minimo e máximo de jogagadas para ao reinicar ter um numero de obstáculos já definidos
        private int minimoObstaculos = 3;
        private int maximoObstaculos = 5;

        public Form1()
        {
            InitializeComponent();
            // Criar o contador de tacadas na barra de menus
            MenuStrip menu = this.Controls.OfType<MenuStrip>().FirstOrDefault();

            if (menu != null)
            {
                etiquetaTacadas = new ToolStripLabel("Tacadas: 0");
                etiquetaTacadas.Alignment = ToolStripItemAlignment.Right;

                menu.Items.Add(etiquetaTacadas);
            }

            painelCampo.BackColor = Color.FromArgb(57, 131, 74);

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
            if (e.Button != MouseButtons.Left || !bola.EstaParada() || bolaNoBuraco)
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

                numeroTacadas++;
                AtualizarContadorTacadas();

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

            SolidBrush sBrush = new SolidBrush(Color.White);
            SolidBrush sBrush2 = new SolidBrush(Color.Black);

            float raioBola = bola.getRaio();

            //buraco
            float raioBuraco = buraco.getRaio();

            e.Graphics.FillEllipse(
                sBrush2,
                buraco.getX() - raioBuraco,
                buraco.getY() - raioBuraco,
                raioBuraco * 2,
                raioBuraco * 2
            );

            // Bola
            if (!bolaNoBuraco)
            {
                e.Graphics.FillEllipse(
                    sBrush,
                    bola.getX() - raioBola,
                    bola.getY() - raioBola,
                    raioBola * 2,
                    raioBola * 2
                );
            }

            foreach (var obstaculo in obstaculos)
            {
                Pen pen = new Pen(Color.FromArgb(255, 69, 69), obstaculo.getESP());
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
                float bolaX = bola.getX();
                float bolaY = bola.getY();

                //linha vermelha - direção em que o rato está a ser puxado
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

                //calcular a direção oposta à linha, que será a direção do lançamento
                float dx = bolaX - pontoAtualRato.X;
                float dy = bolaY - pontoAtualRato.Y;

                float comprimento = (float)Math.Sqrt(dx * dx + dy * dy);

                if (comprimento > 0.1f)
                {
                    dx /= comprimento;
                    dy /= comprimento;

                    //definir o comprimento da seta
                    float comprimentoSeta = 40f;

                    float pontaX = bolaX + dx * comprimentoSeta;
                    float pontaY = bolaY + dy * comprimentoSeta;

                    // Desenhar a linha da seta
                    using (Pen penSeta = new Pen(Color.White, 3))
                    {
                        e.Graphics.DrawLine(
                            penSeta,
                            bolaX,
                            bolaY,
                            pontaX,
                            pontaY
                        );
                    }

                    // Calcular os pontos da ponta triangular da seta
                    float larguraSeta = 8f;

                    PointF ponta = new PointF(pontaX, pontaY);

                    PointF base1 = new PointF(
                        pontaX - dx * 12 - dy * larguraSeta,
                        pontaY - dy * 12 + dx * larguraSeta
                    );

                    PointF base2 = new PointF(
                        pontaX - dx * 12 + dy * larguraSeta,
                        pontaY - dy * 12 - dx * larguraSeta
                    );

                    // Desenhar a ponta da seta
                    using (SolidBrush pincelSeta = new SolidBrush(Color.White))
                    {
                        e.Graphics.FillPolygon(
                            pincelSeta,
                            new PointF[] { ponta, base1, base2 }
                        );
                    }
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

            int largura = ehCurvo ? 90 : 0;
            int altura = ehCurvo ? 90 : 55;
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
                    //reiniciar o jogo ao clicar no ok
                    minimoObstaculos = janela.Minimo;
                    maximoObstaculos = janela.Maximo;
                    ReiniciarJogo();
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

            VerificarColisoesLaterais();

            //verificar colisoes com os obstaculos
            VerificarColisoes();


            //verificar se a bola caiu no buraco
            float dx = bola.getX() - buraco.getX();
            float dy = bola.getY() - buraco.getY();


            float distancia = (float)Math.Sqrt(dx * dx + dy * dy);

            float limiteBuraco = buraco.getRaio() - bola.getRaio() / 2f;

            if (distancia <= limiteBuraco)
            {
                bolaNoBuraco = true;
                temporizador.Stop();
                painelCampo.Invalidate();
                MessageBox.Show(this, $"Acertaste no buraco!\nTacadas: {numeroTacadas}", "Fim de jogo");
                ReiniciarJogo();
                return;
            }

            bola.AplicarAtrito(0.98f);

            if (bola.EstaParada())
            {
                temporizador.Stop();
            }

            painelCampo.Invalidate();
        }

        private void VerificarColisoesLaterais()
        {
            float raio = bola.getRaio();

            float x = bola.getX();
            float y = bola.getY();

            float vx = bola.getVX();
            float vy = bola.getVY();

            //colisao lateral esquerda
            if (x < raio)
            {
                x = raio;
                if (vx < 0)
                {
                    vx = -vx;
                }
            }

            //colisao lateral direita
            if (x > larguraCampo - raio)
            {
                x = larguraCampo - raio;
                if (vx > 0)
                {
                    vx = -vx;
                }
            }

            //colisao lateral superior
            if (y < raio)
            {
                y = raio;
                if (vy < 0)
                {
                    vy = -vy;
                }
            }

            //colisao lateral inferior
            if (y > alturaCampo - raio)
            {
                y = alturaCampo - raio;
                if (vy > 0)
                {
                    vy = -vy;
                }
            }

            //atualizar a posição e velocidade da bola
            bola.DefinirPosicao(x, y);
            bola.DefinirVelocidade(vx, vy);
        }

        private void VerificarColisoes()
        {
            foreach (Obstaculo obstaculo in obstaculos)
            {
                //para já só veriicamos obstaculos retos
                if (obstaculo.getEHCurvo())
                {
                    VerificarColisaoCurva(obstaculo);
                    continue;
                }

                PointF inicio = obstaculo.getPInicial();
                PointF fim = obstaculo.getPFinal();

                //vetor que representa o segmento de reta
                float dx = fim.X - inicio.X;
                float dy = fim.Y - inicio.Y;

                //calcular o ponto mais próximo da bola no segmento
                float comprimentoQuadrado = dx * dx + dy * dy;

                if(comprimentoQuadrado == 0)
                {
                    continue;
                }

                float t = ((bola.getX() - inicio.X) * dx +
                    (bola.getY() - inicio.Y) * dy) / comprimentoQuadrado;

                //garantir que o ponto pertence ao segmento
                t = Math.Max(0, Math.Min(1, t));

                float pontoX = inicio.X + t * dx;
                float pontoY = inicio.Y + t * dy;

                //distancia entre centro da bola e o segmento
                float distanciaX = bola.getX() - pontoX;
                float distanciaY = bola.getY() - pontoY;

                float distancia = (float)Math.Sqrt(distanciaX * distanciaX + distanciaY * distanciaY);

                float distanciaMinima = bola.getRaio() + obstaculo.getESP() / 2f;

                //verificar se existe colisão
                if (distancia < distanciaMinima)
                {
                    float normalX;
                    float normalY;

                    if (distancia > 0.001f)
                    {
                        normalX = distanciaX / distancia;
                        normalY = distanciaY / distancia;
                    }
                    else
                    {
                        //caso a bola esteja exatamente sobre o obstáculo
                        float comprimento = (float)Math.Sqrt(comprimentoQuadrado);

                        normalX = -dy / comprimento;
                        normalY = dx / comprimento;
                    }

                    //calcular a reflexao da velocidade
                    float produtoEscalar = bola.getVX() * normalX + bola.getVY() * normalY;

                    if(produtoEscalar < 0)
                    {
                        float novaVX = bola.getVX() - 2 * produtoEscalar * normalX;
                        float novaVY = bola.getVY() - 2 * produtoEscalar * normalY;

                        bola.DefinirVelocidade(novaVX, novaVY);
                    }

                    //afastar ligeiramente a bola do obstaculo 
                    float margem = 0.5f;

                    float novaX = pontoX + normalX * (distanciaMinima + margem);
                    float novaY = pontoY + normalY * (distanciaMinima + margem);

                    bola.DefinirPosicao(novaX, novaY);
                }
            }
        }
    
        private void VerificarColisaoCurva(Obstaculo obstaculo)
        {
            PointF inicio = obstaculo.getPInicial();
            PointF fim = obstaculo.getPFinal();

            //calcular o centro e o raio do arco
            float centroX = (inicio.X + fim.X) / 2f;
            float centroY = (inicio.Y + fim.Y) / 2f;

            float raio = (fim.X - inicio.X) / 2f;

            //vetor entre o centro do arco e a bola
            float dx = bola.getX() - centroX;
            float dy = bola.getY() - centroY;

            float distancia = (float)Math.Sqrt(dx * dx + dy * dy);

            if (distancia < 0.001f)
            {
                return;
            }

            //calcular o ângulo da posição da bola
            float angulo = (float)(Math.Atan2(dy, dx) * 180 / Math.PI);

            if (angulo < 0)
            {
                angulo += 360;
            }

            float anguloInicial = obstaculo.getAngInicial();
            float anguloFinal = anguloInicial + obstaculo.getAngDeslo();

            //confimar se a bola está na zona angular do arco
            if (angulo < anguloInicial || angulo > anguloFinal)
            {
                return;
            }

            //distância mínima para existir colisão
            float distanciaColisao = bola.getRaio() + obstaculo.getESP() / 2f;

            //normal da colisão
            float normalX = dx / distancia;
            float normalY = dy / distancia;

            float produtoEscalar = bola.getVX() * normalX + bola.getVY() * normalY;

            //colisão pelo exterior
            if (distancia >= raio && distancia <= raio + distanciaColisao)
            {
                if (produtoEscalar < 0)
                {
                    float novaVX = bola.getVX() - 2 * produtoEscalar * normalX;
                    float novaVY = bola.getVY() - 2 * produtoEscalar * normalY;
                    bola.DefinirVelocidade(novaVX, novaVY);
                }

                //reposicionar a bola para o exterior do arco
                float novaDistancia = raio + distanciaColisao + 0.5f;

                bola.DefinirPosicao(
                    centroX + normalX * novaDistancia,
                    centroY + normalY * novaDistancia
                );
            }
            //colisao pelo interior
            else if (distancia < raio && distancia >= raio - distanciaColisao)
            {
                //calcular a componente tangencial da velocidade
                float componenteTangencial = bola.getVX() * -normalY + bola.getVY() * normalX;
                
                float velocidade = (float)Math.Sqrt(bola.getVX() * bola.getVX() + bola.getVY() * bola.getVY());
                float sentido;

                if (Math.Abs(componenteTangencial) > 0.1f)
                {
                    sentido = Math.Sign(componenteTangencial);
                }
                else
                {
                    sentido = Math.Sign(obstaculo.getAngDeslo());

                    if (sentido == 0)
                    {
                        sentido = 1;
                    }
                }

                //transformar a velocidade para a direção tangencial
                float novaVX = -normalY * velocidade * sentido;
                float novaVY = normalX * velocidade * sentido;

                bola.DefinirVelocidade(novaVX, novaVY);

                // Manter a bola junto à parede pelo interior
                float novaDistancia = raio - distanciaColisao - 0.5f;

                bola.DefinirPosicao(
                    centroX + normalX * novaDistancia,
                    centroY + normalY * novaDistancia
                );
            }
        }

        private void AtualizarContadorTacadas()
        {
            if (etiquetaTacadas != null)
            {
                etiquetaTacadas.Text = "Tacadas: " + numeroTacadas;
            }
        }

        private void ReiniciarJogo()
        {
            temporizador.Stop();
            aPrepararTacada = false;
            bolaNoBuraco = false;
            numeroTacadas = 0;
            AtualizarContadorTacadas();

            bola.DefinirPosicao(60, 160);
            bola.DefinirVelocidade(0, 0);

            GerarObstaculos(minimoObstaculos, maximoObstaculos);
            painelCampo.Invalidate();
        }
    }
}
