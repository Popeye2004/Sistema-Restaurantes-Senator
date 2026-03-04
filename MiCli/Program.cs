using System;
using System.Collections.Generic;

namespace SistemaReservasSenator
{
    class Program
    {
        static string[] restaurantes = { "Ember", "Zao", "Grappa", "Larimar" };
        static int[] capacidades = { 3, 4, 2, 3 }; 

        static string[] turnos = { "6:00 PM - 8:00 PM", "8:00 PM - 10:00 PM" };

        static Dictionary<string, List<string>> reservas = new Dictionary<string, List<string>>();

        static void Main(string[] args)
        {
            InicializarReservas();

            int opcion;
            do
            {
                Console.WriteLine("\n=== SISTEMA DE RESERVAS SENATOR ===");
                Console.WriteLine("1. Realizar Reservación");
                Console.WriteLine("2. Eliminar Reserva");
                Console.WriteLine("3. Ver Disponibilidad");
                Console.WriteLine("4. Imprimir Listado");
                Console.WriteLine("5. Salir");
                Console.Write("Seleccione una opción: ");

                opcion = Convert.ToInt32(Console.ReadLine());

                switch (opcion)
                {
                    case 1:
                        RealizarReserva();
                        break;
                    case 2:
                        EliminarReserva();
                        break;
                    case 3:
                        VerDisponibilidad();
                        break;
                    case 4:
                        ImprimirListado();
                        break;
                    case 5:
                        Console.WriteLine("Saliendo del sistema...");
                        break;
                    default:
                        Console.WriteLine("Opción inválida.");
                        break;
                }

            } while (opcion != 5);
        }

        static void InicializarReservas()
        {
            foreach (var restaurante in restaurantes)
            {
                foreach (var turno in turnos)
                {
                    string clave = restaurante + "-" + turno;
                    reservas[clave] = new List<string>();
                }
            }
        }

        static void RealizarReserva()
        {
            Console.Write("Nombre del cliente: ");
            string nombre = Console.ReadLine().Trim();
            nombre = System.Globalization.CultureInfo.CurrentCulture.TextInfo.ToTitleCase(nombre.ToLower());

            Console.Write("Cantidad de personas: ");
            int personas = Convert.ToInt32(Console.ReadLine());

            int indiceRest = SeleccionarRestaurante();
            int indiceTurno = SeleccionarTurno();

            if (indiceRest == -1 || indiceTurno == -1) return;

            string clave = restaurantes[indiceRest] + "-" + turnos[indiceTurno];

            if (reservas[clave].Count < capacidades[indiceRest])
            {
                reservas[clave].Add(nombre + " (" + personas + " personas)");
                Console.WriteLine("Reserva confirmada.");
            }
            else
            {
                Console.WriteLine("FULL. No hay cupo disponible en ese turno.");
            }
        }

        static void EliminarReserva()
        {
            Console.Write("Ingrese nombre del cliente a eliminar: ");
            string nombre = Console.ReadLine().Trim();

            bool eliminado = false;

            foreach (var clave in reservas.Keys)
            {
                for (int i = 0; i < reservas[clave].Count; i++)
                {
                    if (reservas[clave][i].StartsWith(nombre, StringComparison.OrdinalIgnoreCase))
                    {
                        reservas[clave].RemoveAt(i);
                        eliminado = true;
                        Console.WriteLine("Reserva eliminada.");
                        break;
                    }
                }
                if (eliminado) break;
            }

            if (!eliminado)
                Console.WriteLine("No se encontró la reserva.");
        }

        static void VerDisponibilidad()
        {
            int indiceTurno = SeleccionarTurno();
            if (indiceTurno == -1) return;

            Console.WriteLine("\nDisponibilidad para el turno seleccionado:");

            for (int i = 0; i < restaurantes.Length; i++)
            {
                string clave = restaurantes[i] + "-" + turnos[indiceTurno];
                int disponibles = capacidades[i] - reservas[clave].Count;
                Console.WriteLine(restaurantes[i] + ": " + disponibles + " grupos disponibles.");
            }
        }

        static void ImprimirListado()
        {
            int indiceRest = SeleccionarRestaurante();
            int indiceTurno = SeleccionarTurno();

            if (indiceRest == -1 || indiceTurno == -1) return;

            string clave = restaurantes[indiceRest] + "-" + turnos[indiceTurno];

            Console.WriteLine("\nListado de Reservas:");
            if (reservas[clave].Count == 0)
            {
                Console.WriteLine("No hay reservas registradas.");
            }
            else
            {
                foreach (var cliente in reservas[clave])
                {
                    Console.WriteLine(cliente);
                }
            }
        }

        static int SeleccionarRestaurante()
        {
            Console.WriteLine("Seleccione Restaurante:");
            for (int i = 0; i < restaurantes.Length; i++)
            {
                Console.WriteLine((i + 1) + ". " + restaurantes[i]);
            }

            int opcion = Convert.ToInt32(Console.ReadLine()) - 1;
            if (opcion >= 0 && opcion < restaurantes.Length)
                return opcion;

            Console.WriteLine("Restaurante inválido.");
            return -1;
        }

        static int SeleccionarTurno()
        {
            Console.WriteLine("Seleccione Turno:");
            for (int i = 0; i < turnos.Length; i++)
            {
                Console.WriteLine((i + 1) + ". " + turnos[i]);
            }

            int opcion = Convert.ToInt32(Console.ReadLine()) - 1;
            if (opcion >= 0 && opcion < turnos.Length)
                return opcion;

            Console.WriteLine("Turno inválido.");
            return -1;
        }
    }
}
