using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CLASEPROFEPRACTICA17092025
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
        Pila p = new Pila();
        private void button2_Click(object sender, EventArgs e) // apilar
        {
            
            if (p.buscar(int.Parse(textBox1.Text))) MessageBox.Show("Ya existe el dato");
            else
            {
                p.Apilar(int.Parse(textBox1.Text));
                textBox1.Clear();
                listBox1.Items.Clear();
                p.mostrar(listBox1);
                textBox1.Focus();
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            p.Desapilar();
            listBox1.Items.Clear();
            p.mostrar(listBox1);
        }

       
        private void button1_Click(object sender, EventArgs e)
        {
          
        }
        private void button4_Click(object sender, EventArgs e)
        {
            if (p.buscar(int.Parse(textBox1.Text))) MessageBox.Show("El dato existe");
            else MessageBox.Show("No existe");
                listBox1.Items.Clear();
            p.mostrar(listBox1);
        }

        private void button5_Click(object sender, EventArgs e)
        {
            p.Modificar(int.Parse(textBox1.Text),int.Parse(textBox2.Text));
            listBox1.Items.Clear();
            p.mostrar(listBox1);
        }

        private void button6_Click(object sender, EventArgs e)
        {
            p.contar(listBox1);
            listBox1.Items.Clear();
            p.mostrar(listBox1);
        }

        private void button7_Click(object sender, EventArgs e)
        {
            
            p.LimpiarPila();
            listBox1.Items.Clear();
            p.mostrar(listBox1);


        }
    }
}
