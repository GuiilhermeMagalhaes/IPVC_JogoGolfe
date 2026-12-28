using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


using System.Windows.Forms;

namespace TrabPIG06
{
    internal class PainelDuploBuffer : Panel
    {
        public PainelDuploBuffer()
        {
            // Ativar Double Buffering
            this.DoubleBuffered = true;

            // Otimizar o desenho
            this.SetStyle(
                ControlStyles.UserPaint |
                ControlStyles.AllPaintingInWmPaint |
                ControlStyles.OptimizedDoubleBuffer,
                true
            );

            this.UpdateStyles();
        }
    }
}

