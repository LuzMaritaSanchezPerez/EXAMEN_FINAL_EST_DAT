using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Clases
{
    //Vertice Nodo
    public class Vertice
    {
        public Area dato;
        public Vertice sig = null;
        public ListaAristas ls = new ListaAristas();
    }
}
