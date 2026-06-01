using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace EXAMEN
{
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            byte nota1 = byte.Parse(Textnota1.Text); // aquí estamos guardando una variedad utilizando nuestro TextBox
            byte nota2 = byte.Parse(Textnota2.Text); // aqui estamos guardando una variedad utilizando nuestro Textbox
            byte nota3 = byte.Parse(Textnota3.Text); // aqui estamos guardando una variedad utilizando nuestro TextBox
            float Promedio = ((nota1 + nota2 + nota3) / 3); // esta es la formula de nuestro promedio
 MessageBox.Show("El resultado es" + Promedio); // mostramos el resultado en pantalla 


        }
    }
}
