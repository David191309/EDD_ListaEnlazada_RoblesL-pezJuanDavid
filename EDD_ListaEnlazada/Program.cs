using System.Diagnostics;

namespace EDD_ListaEnlazada
{
    internal class Program
    {
        static void Main(string[] args)
        {
            MiListaEnlazada lista = new MiListaEnlazada();
            Stopwatch reloj = new Stopwatch();

            int opcion;

            do
            {


                Console.WriteLine("     MENU DE LISTA ENLAZADA    ");
                Console.WriteLine("1. Agregar");
                Console.WriteLine("2. Insertar");
                Console.WriteLine("3. Eliminar");
                Console.WriteLine("4. Cambiar");
                Console.WriteLine("5. Mostrar lista");
                Console.WriteLine("6. Llenar aleatoriamente");
                Console.WriteLine("7. Obtener Pares");
                Console.WriteLine("8. Obtener Primos");
                Console.WriteLine("9. Búsqueda Secuencial");
                Console.WriteLine("10. Búsqueda Mejorada");
                Console.WriteLine("11. Buscar Todos");
                Console.WriteLine("12. Ordenamiento Burbuja");
                Console.WriteLine("13. Ordenamiento Selección");
                Console.WriteLine("14. Ordenamiento Inserción");
                Console.WriteLine("15. Salir");

                Console.WriteLine("\nSeleccione una opcion:");

                opcion = int.Parse(Console.ReadLine());

                switch (opcion)
                {
                    case 1:

                        {
                            Console.Write("Ingrese el numero:");
                            int numero = int.Parse(Console.ReadLine());

                            lista.Agregar(numero);
                            Console.WriteLine("Elemento agregado");
                            break;
                        }
                    case 2:

                        {
                            Console.Write("Ingrese el numero:");
                            int numero = int.Parse(Console.ReadLine());
                            Console.Write("Ingrese la posicion:");
                            int posicion = int.Parse(Console.ReadLine());

                            lista.Insertar(numero, posicion);
                            Console.WriteLine("Elemento insertado");
                            break;
                        }

                    case 3:

                        {
                            Console.WriteLine("1.Eliminar por posicion");
                            Console.WriteLine("2.Eliminar por valor");
                            Console.WriteLine("Seleccione una opcion:");

                            int tipo = int.Parse(Console.ReadLine());

                            if (tipo == 1)
                            {
                                Console.Write("Ingrese la posicion:");
                                int posicion = int.Parse(Console.ReadLine());
                                lista.Eliminar(posicion);
                                Console.WriteLine("Elemento eliminado");
                            }
                            else if (tipo == 2)
                            {
                                Console.Write("Ingrese el valor:");

                                int valor = int.Parse(Console.ReadLine());

                                if (lista.EliminarValor(valor))
                                {
                                    Console.WriteLine("Elemento eliminado");
                                }
                                else
                                {
                                    Console.WriteLine("El valor no se encontro");
                                }
                            }
                            else
                            {
                                Console.WriteLine("Opcion no valida");
                            }

                            break;
                        }

                    case 4:

                        {
                            Console.Write("Ingrese el nuevo numero:");
                            int numero = int.Parse(Console.ReadLine());
                            Console.Write("Ingrese la posicion:");
                            int posicion = int.Parse(Console.ReadLine());
                            lista.Cambiar(numero, posicion);
                            Console.Write("Elemento cambiado:");

                            break;
                        }

                    case 5:

                        {
                            Console.WriteLine("Contenido de la lista:");
                            Console.WriteLine(lista);

                            break;
                        }

                    case 6:
                        {
                            Console.Write("Cantidad de numeros:");
                            int cantidad = int.Parse(Console.ReadLine());

                            Console.Write("Valor minimo:");
                            int minimo = int.Parse(Console.ReadLine());

                            Console.Write("Valor maximo:");
                            int maximo = int.Parse(Console.ReadLine());

                            lista.Llenar(cantidad, minimo, maximo);

                            break;
                        }

                    case 7:
                        {
                            Console.WriteLine("Numeros pares:");
                            Console.Write(lista.ObtenerPares());

                            break;
                        }

                    case 8:
                        {
                            Console.WriteLine("Numeros primos:");
                            Console.Write(lista.ObtenerPrimos());

                            break;
                        }

                    case 9:
                        {
                            Console.Write("Ingrese el numero que desea buscar:");
                            int valor = int.Parse(Console.ReadLine());

                            int posicion = lista.BusquedaSecuencial(valor);

                            if (posicion != -1)
                            {
                                Console.WriteLine("Encontrado en la posicion:" + posicion);
                            }
                            else
                            {
                                Console.WriteLine("El numero no se encontro");
                            }

                            break;
                        }

                    case 10:
                        {
                            Console.Write("Ingrese el numero que desea buscar:");
                            int valor = int.Parse(Console.ReadLine());

                            int comparaciones;

                            int posicion = lista.BusquedaSecuencialMejorada(valor, out comparaciones);

                            if (posicion != -1)
                            {
                                Console.WriteLine("Encontrado en la posicion:" + posicion);
                            }
                            else
                            {
                                Console.WriteLine("El numero no se encontro:");
                            }

                            Console.WriteLine("Comparaciones realizadas:" + comparaciones);
                            break;
                        }

                    case 11:
                        {
                            Console.WriteLine("Ingrese el numero que desea buscar:");
                            int valor = int.Parse(Console.ReadLine());

                            Console.WriteLine("Posiciones donde aparece:");

                            Console.WriteLine(lista.BuscarTodos(valor));

                            break;
                        }

                    case 12:
                        {
                            reloj.Restart();
                            lista.OrdenamientoBurbuja();
                            reloj.Stop();

                            Console.WriteLine("Lista Ordenada por burbuja:");
                            Console.WriteLine(lista);

                            Console.WriteLine(Medidor.Formatear(reloj));

                            break;
                        }

                    case 13:
                        {
                            reloj.Restart();
                            lista.OrdenamientoSeleccion();
                            reloj.Stop();

                            Console.WriteLine("Lista Ordenada por seleccion:");
                            Console.WriteLine(lista);

                            Console.WriteLine(Medidor.Formatear(reloj));

                            break;
                        }

                    case 14:
                        {
                            reloj.Restart();
                            lista.OrdenamientoInsercion();
                            reloj.Stop();

                            Console.WriteLine("Lista Ordenada por insercion:");
                            Console.WriteLine(lista);

                            Console.WriteLine(Medidor.Formatear(reloj));

                            break;
                        }

                    case 15:
                        {
                            Console.WriteLine("Programa finalizado");

                            break;
                        }
                    default:
                        {
                            Console.WriteLine("Opcion no valida");

                            break;
                        }
                }

                if (opcion != 15)
                {
                    Console.WriteLine("\nPresione una tecla para continuar");
                    Console.ReadKey();
                }
            } while (opcion != 15);
        }
    }
}
