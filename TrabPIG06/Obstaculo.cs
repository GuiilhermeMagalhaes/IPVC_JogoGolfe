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

    

    public Obstaculo(PointF pInicial, PointF pFinal, float esp)
        {
            this.pInicial = pInicial;
            this.pFinal = pFinal;
            this.esp = esp;
        }

        public PointF getPInicial() { return pInicial; }

        public PointF getPFinal() { return pFinal; }

        public float getESP() { return esp; }

    }
}