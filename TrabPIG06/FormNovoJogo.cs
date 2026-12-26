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
    public partial class FormNovoJogo : Form
    {

        public int Minimo => (int)nudMinimo.Value;
        public int Maximo => (int)nudMaximo.Value;

        public FormNovoJogo()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void btnCriarJogo_Click(object sender, EventArgs e)
        {
            if (nudMinimo.Value > nudMaximo.Value)
            {
                MessageBox.Show(this, "O mínimo tem de ser menor ou igual ao máximo.");
                return;
            }

            DialogResult = DialogResult.OK;
        }
    }
}
