using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ListaEnlazadaDoble
{
    internal class ListaEnlazadaS
    {
        NodoS primero = null;
        NodoS ultimo = null;


        public void AgregaDosCarros(string marca1, int puertas1, double ccmotor1, string marca2, int puertas2, double ccmotor2)
        {
            NodoS nuevo1 = new NodoS(new Carro(marca1,puertas1,ccmotor1));
            NodoS nuevo2 = new NodoS(new Carro(marca2, puertas2, ccmotor2));


            //Si no hay nada en primer 
            if (primero == null)
            {


                primero = nuevo1;
                primero.siguiente = nuevo2;
                ultimo = nuevo2;
                ultimo.anterior = primero;


            }

            else
            {
                NodoS temporalprimero = primero;
                NodoS temporalultimo = ultimo;

                temporalprimero.anterior = nuevo1;
                primero = nuevo1;
                primero.siguiente = temporalprimero;

                temporalultimo.siguiente = nuevo2;
                ultimo = nuevo2;
                ultimo.anterior = temporalultimo;
            }

        }

        public void mostrar()
        {
            NodoS temporal = primero;

            while (temporal != null) {

                imprimir(temporal.dato+"");
                temporal = temporal.siguiente;

            
            }
        }


        //listo
        public void QuitaPenultimoCarro()
        {
            NodoS temporal = ultimo;
            //En caso no hay penultimo
            if(temporal.anterior.anterior == null)
            {
                primero = temporal;
            } else
            {
                NodoS penultimo = temporal.anterior;
                penultimo.anterior.siguiente = temporal;
                ultimo = temporal;
                imprimir("Fue eliminado penultimo: " + ultimo.dato+ "\nNueva lista");

            }

        }

        public void ListaSegunPuerta()
        {
            //en proceso
        }

        public void MezclaParImpar(ListaEnlazadaS segundaLista)
        {
            if (segundaLista == null)
            {
                Console.WriteLine("No hay una segunda lista.");
            }
            NodoS actual = segundaLista.primero;

            while (actual.dato.puertas % 2 != 0)
            {
                

            }
            //en proceso
        }





        
        public void imprimir(String S)
        {
            Console.WriteLine(S + "");
        }


    }
}
