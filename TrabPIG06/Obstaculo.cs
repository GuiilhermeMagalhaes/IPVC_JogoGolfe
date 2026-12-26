using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TrabPIG06
{
    internal class Obstaculo
    {
        //pointF guarda o x e o y -> (x,y)
        PointF pInicial;
        PointF pFinal;

        //espessura
        float esp;

        // angulo inicial e angulo de deslocação
        float angInicial, angDeslo;
        bool ehCurvo;



        public Obstaculo(PointF pInicial, PointF pFinal, float esp, bool ehCurvo)
        {
            this.pInicial = pInicial;
            this.pFinal = pFinal;
            this.esp = esp;
            this.ehCurvo = ehCurvo;
        }

    public Obstaculo(PointF pInicial, PointF pFinal, float esp, float angInicial, float angDeslo, bool ehCurvo)
        {
            this.pInicial = pInicial;
            this.pFinal = pFinal;
            this.esp = esp;
            this.angInicial = angInicial;
            this.angDeslo = angDeslo;
            this.ehCurvo = ehCurvo;
        }

        public PointF getPInicial() { return pInicial; }

        public PointF getPFinal() { return pFinal; }

        public float getESP() { return esp; }

        public float getAngInicial() { return angInicial; }

        public float getAngDeslo() { return angDeslo; }

        public bool getEHCurvo() { return ehCurvo; }


    }
}