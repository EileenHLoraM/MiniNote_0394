using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MiniNote_0394
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // Crear TextBox
            TextBox textBoxEditor = new TextBox();
            textBoxEditor.Multiline = true;           // Permite varias líneas
            textBoxEditor.ScrollBars = ScrollBars.Both; // Barras de desplazamiento
            textBoxEditor.Dock = DockStyle.Fill;      // Ocupar todo el formulario
            textBoxEditor.WordWrap = false;           // No cortar palabras al final de la línea

            // Agregar TextBox al formulario
            this.Controls.Add(textBoxEditor);
        }
    }
}
