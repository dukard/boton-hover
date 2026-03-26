using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace boton_hover
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_MouseHover(object sender, EventArgs e)
        {
            Button boton = (Button)sender;
            boton.BackgroundImage = Properties.Resources.boton03;
        }

        private void button1_MouseLeave(object sender, EventArgs e)
        {
            Button boton = (Button)sender;
            boton.BackgroundImage = Properties.Resources.boton02;
        }
        private void lista_imagenes()
        {
            List<Bitmap> lista = new List<Bitmap>();
            lista.Add(Properties.Resources.boton02);
            lista.Add(Properties.Resources.boton03);
            //boton.BackgroundImage = lista[0];
        }

    }
}
