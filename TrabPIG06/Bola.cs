using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace TrabPIG06
{
    internal class Bola
    {
        //posição e dimensão da bola
        float x, y, raio;

        //velocidade da bola
        float vx, vy;


        public Bola(float x, float y, float raio)
        {
            this.x = x;
            this.y = y;
            this.raio = raio;

            vx = 0;
            vy = 0;
        }

        //métodos para alterar a posição da bola
        public float getX() { return x; }

        public float getY() { return y; }

        public float getRaio() { return raio; }

        //métodos para consultar a velocidade da bola
        public float getVX() { return vx; }
        public float getVY() { return vy; }

        //definir a velocidade da bola 
        public void DefinirVelocidade(float vx, float vy)
        {
            this.vx = vx;
            this.vy = vy;
        }

        public void DefinirPosicao(float x, float y)
        {
            this.x = x;
            this.y = y;
        }

        //atulizar a posição da bola
        public void Mover()
        {
            x += vx;
            y += vy;
        }

        //aplicar atrito à bola
        public void AplicarAtrito(float fator)
        {
            vx *= fator;
            vy *= fator;

            //evitar velocidades demasiado pequenas
            if (Math.Abs(vx) < 0.05f) vx = 0;

            if (Math.Abs(vy) < 0.05f) vy = 0;
        }

        //verificar se a bola está parada
        public bool EstaParada()
        {
            return vx == 0 && vy == 0;
        }
    }
}
