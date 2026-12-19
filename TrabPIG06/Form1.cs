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

        Bola bola = new Bola(20, 20, 15);
        Obstaculo obstaculo = new Obstaculo(new PointF(40,40), new PointF(40,80), 5);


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
            SolidBrush sBrush = new SolidBrush(Color.Blue);
            e.Graphics.FillEllipse(sBrush, bola.getX() - bola.getRaio(), bola.getY() - bola.getRaio(), bola.getRaio() * 2, bola.getRaio() * 2);

            Pen pen = new Pen(Color.Brown, obstaculo.getESP());

            e.Graphics.DrawLine(pen, obstaculo.getPInicial(), obstaculo.getPFinal());

        }
    }
}
