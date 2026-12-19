using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TrabPIG06
{
    internal class Bola
    {
        float x, y, raio;


    public Bola(float x, float y, float raio) {
            this.x = x;
            this.y = y;
            this.raio = raio;
    }

        public float getX() { return x; }

        public float getY() { return y; }

        public float getRaio() { return raio; }



    }
}
