using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CLASEPROFEPRACTICA17092025
{
    internal class Pila
    {
        Nodo Ulti;
        public Pila()
        {

            Ulti = null;
        }

        public void Apilar(int valor)
        {

            Nodo nuevo = new Nodo();
            nuevo.Dato = valor;
            if (valor >= 100 || valor <= 0)
            {
                MessageBox.Show("solo 2 digitos");
            }
            else { 

             nuevo.Sgte = Ulti;
             Ulti = nuevo;
            }

        }
        public void Desapilar()
        {

            if (Ulti == null)
            {

                MessageBox.Show("Pila vacia");
            }
            else
            {

                Ulti = Ulti.Sgte;

            }

        }
        public void mostrar(ListBox list)
        {

            Nodo Actualizar = Ulti;

            while (Actualizar != null)
            {

                list.Items.Add(Actualizar.Dato);
                Actualizar = Actualizar.Sgte;
            }

        }

        public bool buscar(int valor)
        {
            Nodo actual = Ulti;
            while (actual != null)
            {

                if (actual.Dato == valor) return true;


                actual = actual.Sgte;



            }
            return false;

        }

        public void Modificar(int v, int m)
        {
            Nodo actual = Ulti;

            while (actual != null)
            {

                if (actual.Dato == v)
                {
                    actual.Dato = m;


                }
                actual = actual.Sgte;

            }

        }

        public void contar(ListBox list)
        {

            Nodo actual = Ulti;
            int cont = 0;
            while (actual != null)
            {

                cont++;
                actual = actual.Sgte;


            }
            MessageBox.Show("Valores contados: " + cont);

        }

        public void LimpiarPila()
        {



            while (Ulti != null)
            {

                Ulti = Ulti.Sgte;
                


            }
            MessageBox.Show("limpio");
        }
    }
}
