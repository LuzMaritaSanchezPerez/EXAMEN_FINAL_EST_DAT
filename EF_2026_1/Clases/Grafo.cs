using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Clases
{
    public class Grafo
    {
        ListaSimple l_vertices = new ListaSimple();//Almacena td las areas
        int[,] ma;
        //datos del edificio
        string[] nom_areas = { "Recepción", "Pasillo A", "Pasillo B", "Laboratorio", "Biblioteca", "Escaleras", "Salida Norte", "Salida Sur" };

        string[] tipo_area = { "Inicio", "Circulacion", "Circulacion", "Zona Critica", "Zona Comun", "Evacuacion", "Salida", "Salida" };

        int[] capacidad = { 20, 60, 60, 30, 40, 100, 500, 500 };

        public Grafo(int cant)
        {
            for (int i = 0; i < cant; i++)
            {
                Area a = new Area();
                a.nombre = nom_areas[i];
                a.tipo = tipo_area[i];
                a.capacidad = capacidad[i];
                l_vertices.Insertar(a);
            }
            ma = new int[cant, cant];
        }
        public Vertice GetInicio()
        {
            return l_vertices.primero;//devuelve la recepcion
        }
        //matriz
        public void GenerarMatriz()
        {
            //Recepción
            ma[0, 1] = 1;
            ma[0, 2] = 1;
            //Pasillo A
            ma[1, 3] = 1;//laboratorio
            ma[1, 5] = 1;
            //Pasillo B
            ma[2, 4] = 1;
            ma[2, 5] = 1;
            //Laboratorio
            ma[3, 6] = 1;
            //Biblioteca
            ma[4, 7] = 1;
            //Escaleras
            ma[5, 6] = 1;
            ma[5, 7] = 1;//salida sur
        }
        public void MostrarMatriz()
        {
            Console.WriteLine(":*:*:*:*:*:*:*:*:*::*:*:*:*:*:*:*:*:*:*:*:*:*:*:");
            Console.WriteLine("            MATRIZ DE ADYACENCIA");
            Console.WriteLine(":*:*:*:*:*:*:*:*:*::*:*:*:*:*:*:*:*:*:*:*:*:*:*:");
            Console.WriteLine();
            Console.Write("\t");
            // Encabezados
            for (int i = 0; i < ma.GetLength(0); i++)
            {
                Console.Write("A" + (i + 1) + "\t");
            }
            Console.WriteLine();
            // Matriz
            for (int i = 0; i < ma.GetLength(0); i++)
            {
                Console.Write("A" + (i + 1) + "\t");
                for (int j = 0; j < ma.GetLength(1); j++)
                {
                    Console.Write(ma[i, j] + "\t");
                }
                Console.WriteLine();
            }
        }
        public void CrearGrafo()//crea aristas
        {
            Random r = new Random();
            Vertice temp_i = l_vertices.primero;
            for (int i = 0; i < ma.GetLength(0); i++)
            {
                Vertice temp_j = l_vertices.primero;
                for (int j = 0; j < ma.GetLength(1); j++)
                {
                    if (ma[i, j] == 1)
                    {
                        temp_i.ls.Insertar(temp_j, r.Next(5, 21));
                    }
                    temp_j = temp_j.sig;
                }
                temp_i = temp_i.sig;
            }
        }
        public void MostrarGrafo()//muestra toda las areas y rutas
        {
            Vertice temp = l_vertices.primero;
            while (temp != null)
            {
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine(":*:*:*:*:*:*:*:*:*:*:*:*:*:*:*:*:*:*:");
                Console.WriteLine("AREA: " + temp.dato.nombre);
                Console.ResetColor();

                temp.ls.Mostrar();
                temp = temp.sig;
            }
        }
        public void Recorrer(Vertice v, ref float total)
        {
            Console.Clear();
            Console.WriteLine(":*:*:*:*:*:*:*:*:*:*:*:*:*:*:*:*:*:*:");
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("AREA ACTUAL");
            Console.WriteLine(v.dato);
            Console.ResetColor();
            Console.WriteLine(":*:*:*:*:*:*:*:*:*:*:*:*:*:*:*:*:*:*:");
            Console.WriteLine("Rutas disponibles:");
            v.ls.Mostrar();
            Console.WriteLine(":*:*:*:*:*:*:*:*:*:*:*:*:*:*:*:*:*:*:");
            Console.Write("Ingrese el numero de la ruta (0 para salir): ");
            int op = int.Parse(Console.ReadLine());
            if (op == 0) return;
            Arista temp = v.ls.primero;
            for (int i = 1; i < op && temp != null; i++)
            {
                temp = temp.sig;
            }
            if (temp == null)
            {
                Console.WriteLine("Ruta no valida.");
                Console.ReadKey();
                return;
            }
            total += temp.peso;
            Recorrer(temp.destino, ref total);
        }
        public void MostrarAreas()
        {
            Vertice temp = l_vertices.primero;
            int i = 0;
            Console.WriteLine(":*~:*~:*~: AREAS DEL EDIFICIO :*~:*~:*~:");
            while (temp != null)
            {
                Console.WriteLine(i + ". " + temp.dato.nombre);
                temp = temp.sig;
                i++;
            }
            Console.WriteLine();
        }
        public Vertice ObtenerVertice(int pos)
        {
            Vertice temp = l_vertices.primero;
            int i = 0;
            while (temp != null)
            {
                if (i == pos) return temp;
                temp = temp.sig;
                i++;
            }
            return null;
        }
        public int ObtenerPosicion(Vertice v)
        {
            Vertice temp = l_vertices.primero;
            int i = 0;
            while (temp != null)
            {
                if (temp == v) return i;
                temp = temp.sig;
                i++;
            }
            return -1;
        }
        public int CantidadVertices()
        {
            return ma.GetLength(0);
        }
        public void Dijkstra()
        {
            Console.Clear();
            Console.WriteLine(":*:*:*:*:*:*:RUTA OPTIMA DE EVACUACION :*:*:*:*:*:*:");
            Console.WriteLine();
            MostrarAreas();
            Console.Write("Ingrese area de inicio: ");
            int inicio = int.Parse(Console.ReadLine());
            Console.Write("Ingrese area destino: ");
            int fin = int.Parse(Console.ReadLine());
            int n = CantidadVertices();
            float[] distancia = new float[n];
            bool[] visitado = new bool[n];
            int[] anterior = new int[n];

            for (int i = 0; i < n; i++)
            {
                distancia[i] = 99999;//valor grande, represen q no existe conexion dos vertices infinito
                visitado[i] = false;
                anterior[i] = -1;
            }
            distancia[inicio] = 0;
            for (int k = 0; k < n; k++)
            {
                float menor = 99999;
                int u = -1;
                for (int i = 0; i < n; i++)
                {
                    if (!visitado[i] && distancia[i] < menor)
                    {
                        menor = distancia[i];
                        u = i;
                    }
                }
                if (u == -1)
                    break;
                visitado[u] = true;
                Vertice v = ObtenerVertice(u);
                Arista aux = v.ls.primero;
                while (aux != null)
                {
                    int pos = ObtenerPosicion(aux.destino);
                    if (!visitado[pos])//visitando quiere decir revisado
                    {
                        if (distancia[u] + aux.peso < distancia[pos])
                        {
                            distancia[pos] = distancia[u] + aux.peso;
                            anterior[pos] = u;
                        }
                    }
                    aux = aux.sig;
                }
            }
            if (distancia[fin] == 99999)
            {
                Console.WriteLine();
                Console.WriteLine("No existe una ruta disponible.");
                return;
            }
            Console.WriteLine();
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("Distancia minima: " + distancia[fin] + " metros");
            Console.ResetColor();
            int[] ruta = new int[n];
            int cant = 0;
            int actual = fin;
            while (actual != -1)
            {
                ruta[cant] = actual;
                cant++;
                actual = anterior[actual];
            }
            Console.WriteLine();
            Console.WriteLine("Ruta recomendada:");
            for (int i = cant - 1; i >= 0; i--)
            {
                Console.Write(ObtenerVertice(ruta[i]).dato.nombre);
                if (i != 0)
                    Console.Write(" -> ");
            }
            Console.WriteLine();
        }
    }
}

