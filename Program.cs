using System;
using System.Collections.Generic;
using System.Linq;

namespace GestorTareas
{
    class Tarea
    {
        public string Nombre { get; set; } = string.Empty;
        public int Prioridad { get; set; }
        public bool Hecha { get; set; }
    }

    class Program
    {
        static void Main()
        {
            var tareas = new List<Tarea>();
            bool continuar = true;

            while (continuar)
            {
                Console.WriteLine("\n--- GESTOR DE TAREAS ---");
                Console.WriteLine("1. Agregar tarea");
                Console.WriteLine("2. Listar tareas");
                Console.WriteLine("3. Marcar como hecha");
                Console.WriteLine("4. Eliminar tarea");
                Console.WriteLine("5. Salir");
                Console.Write("Elija una opcion: ");

                string? opcion = Console.ReadLine();

                switch (opcion)
                {
                    case "1":
                        Console.Write("Nombre de la tarea: ");
                        string? nombre = Console.ReadLine();

                        int prioridad;
                        Console.Write("Prioridad (1 a 3): ");
                        while (!int.TryParse(Console.ReadLine(), out prioridad) || prioridad < 1 || prioridad > 3)
                        {
                            Console.Write("Ingrese un numero valido entre 1 y 3: ");
                        }

                        tareas.Add(new Tarea
                        {
                            Nombre = string.IsNullOrWhiteSpace(nombre) ? "Sin titulo" : nombre.Trim(),
                            Prioridad = prioridad,
                            Hecha = false
                        });
                        Console.WriteLine("Tarea agregada correctamente.");
                        break;
                        
                    case "2":
                        if (tareas.Count == 0)
                        {
                            Console.WriteLine("No hay tareas registradas.");
                        }
                        else
                        {
                            var ordenadas = tareas.OrderBy(t => t.Prioridad).ToList();
                            Console.WriteLine("\n--- TAREAS (ORDENADAS POR PRIORIDAD) ---");
                            for (int i = 0; i < ordenadas.Count; i++)
                            {
                                string estado = ordenadas[i].Hecha ? "[Hecha]" : "[Pendiente]";
                                Console.WriteLine($"{i + 1}. {estado} (Prioridad {ordenadas[i].Prioridad}) - {ordenadas[i].Nombre}");
                            }
                        }
                        break;

                    case "3":
                        if (tareas.Count == 0)
                        {
                            Console.WriteLine("No hay tareas para marcar.");
                        }
                        else
                        {
                            for (int i = 0; i < tareas.Count; i++)
                            {
                                string estado = tareas[i].Hecha ? "[Hecha]" : "[Pendiente]";
                                Console.WriteLine($"{i + 1}. {estado} (Prioridad {tareas[i].Prioridad}) - {tareas[i].Nombre}");
                            }
                            Console.Write("Numero de tarea a marcar como hecha: ");
                            if (int.TryParse(Console.ReadLine(), out int numHecha) && numHecha >= 1 && numHecha <= tareas.Count)
                            {
                                tareas[numHecha - 1].Hecha = true;
                                Console.WriteLine("Tarea marcada como hecha.");
                            }
                            else
                            {
                                Console.WriteLine("Numero de tarea invalido.");
                            }
                        }
                        break;

                    case "4":
                        if (tareas.Count == 0)
                        {
                            Console.WriteLine("No hay tareas para eliminar.");
                        }
                        else
                        {
                            for (int i = 0; i < tareas.Count; i++)
                            {
                                string estado = tareas[i].Hecha ? "[Hecha]" : "[Pendiente]";
                                Console.WriteLine($"{i + 1}. {estado} (Prioridad {tareas[i].Prioridad}) - {tareas[i].Nombre}");
                            }
                            Console.Write("Numero de tarea a eliminar: ");
                            if (int.TryParse(Console.ReadLine(), out int numEliminar) && numEliminar >= 1 && numEliminar <= tareas.Count)
                            {
                                tareas.RemoveAt(numEliminar - 1);
                                Console.WriteLine("Tarea eliminada.");
                            }
                            else
                            {
                                Console.WriteLine("Numero de tarea invalido.");
                            }
                        }
                        break;

                    case "5":
                        continuar = false;
                        Console.WriteLine("Saliendo del programa...");
                        break;

                    default:
                        Console.WriteLine("Opcion no disponible aun o invalida.");
                        break;
                }
            }
        }
    }
}