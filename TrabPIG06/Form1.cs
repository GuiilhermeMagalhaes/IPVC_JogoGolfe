using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace TrabPIG06
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void sairToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {
            const int diametro = 15;
            int xBola = 25;
            int yBola = (painelCampo.ClientSize.Height - diametro) / 2;

            int xBuraco = (painelCampo.ClientSize.Width - diametro - 25);
            int yBuraco = yBola;

            e.Graphics.FillEllipse(Brushes.Blue, xBola, yBola, diametro, diametro);
            e.Graphics.FillEllipse(Brushes.Green, xBuraco, yBuraco, diametro, diametro);

        }
    }
}
