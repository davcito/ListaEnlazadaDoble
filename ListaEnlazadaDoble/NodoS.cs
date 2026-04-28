using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ListaEnlazadaDoble
{
    internal class NodoS
    {
        public Carro dato { get; set; }

        public NodoS siguiente { get; set; }

        public NodoS anterior { get; set; }

        public NodoS (Carro Dato)
        {
            dato = Dato;

            siguiente = null;
            anterior = null;



        }






    }
}
