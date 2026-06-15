// Gimnasio Solidarista
// Leonardo Morales A.

using System;

class program
{
    static void Main()
    {
        // Catalogo base de planes del gimnasio
        string[] planes = { "Pase diario", "Plan estudiante", "Plan basico", "Plan premium", "Plan black" };

        // Precios correspondientes a cada plan en $ USD
        double[] precios = { 10.0, 25.0, 30.0, 35.0, 46.0 };

        // Matriz de trasacciones
        int[,] registros = new int[50, 3];

        int contador = 0;
        int opcion = 0;

        do
        {
            Console.WriteLine("\n---- Bienvenido al Gimnasio Solidarista ---");
            Console.WriteLine("1. Registrar solicitud (Adquisición de plan / Renovación)");
            Console.WriteLine("2. Mostras registos realizados");
            Console.WriteLine("3. Calcular ingresos totales");
            Console.WriteLine("4. Salir");
            Console.WriteLine("Seleccione una opción por favor:");

            // Validacion de entrada de opciones para el menu
            if (int.TryParse(Console.ReadLine(), out opcion))
            {
                switch (opcion)
                {
                    case 1:
                        if (contador < 50)
                        {
                            registrarSolicitud(registros, planes, precios, contador);
                            contador++;
                        }
                        else
                        {
                            Console.WriteLine("Se ha alcanzado el limite de registros (50). No se pueden registrar mas solicitudes.");
                        }
                        break;

                    case 2:
                        mostrarRegistros(registros, contador, planes);
                        break;

                    case 3:
                        calcularTotal(registros, precios, contador);
                        break;

                    case 4:
                        Console.Write("Sakiendo del sistema");
                        break;

                    default:
                        Console.WriteLine("Opcion invalida");
                        break;
                }
            }
            else
            {
                Console.WriteLine("Por favor, ingrese un numero vaido");
                opcion = 0;
            }
        } while (opcion != 4);
    }

    static void registrarSolicitud(int[,] matriz, string[] planes, double[] precios, int contador)
    {
        int pos = -1;

        do
        {
            Console.WriteLine("\nPlanes disponibles en el gimnasio:");
            for (int i = 0; i < planes.Length; i++)
            {
                Console.WriteLine($"{i + 1}. {planes[i]} - ${precios[i]} USD");
            }
            Console.WriteLine("Ingrese el número del plan que desea adquirir o renovar:");

            if (int.TryParse(Console.ReadLine(), out int seleccion))
            {
                if (seleccion >= 1 && seleccion <= planes.Length)
                {
                    pos = seleccion - 1;
                }
            }

            if (pos == -1)
            {
                Console.WriteLine("Plan no encontrado. Por favor, ingrese un código válido.");
            }
        } while (pos == -1); // El ciclo se repetira de forma obligatoria hasta que se ingrese un codigo valido


        // Entrada de cantidad de membresias a adquirir o renovar
        Console.WriteLine($"Ingrese la cantidad de membresías para el plan '{planes[pos]}'a adquirir o renovar:");
        int cantidad;
        while (!int.TryParse(Console.ReadLine(), out cantidad) || cantidad <= 0)
        {
            Console.WriteLine("Por favor, ingrese un número válido para la cantidad de membresías (debe ser un numero mayor a 0):");
        }

        matriz[contador, 0] = pos; // Guardar el indice del plan seleccionado
        matriz[contador, 1] = cantidad; // Guardar la cantidad de membresias
        matriz[contador, 2] = 1; // Marcar la transacción como activa (1 para activa, 0 para inactiva)
        Console.WriteLine($"\nSolicitud registrada con éxito, se agregaron {cantidad} membresías al plan '{planes[pos]}'");
    }

    static void mostrarRegistros(int[,] matriz, int contador, string[] planes)
    {
        if (contador == 0)
        {
            Console.WriteLine("\nNo hay registros para mostrar.");
            return;
        }
        Console.WriteLine("\n---- Registros de solicitudes ----");
        for (int i = 0; i < contador; i++)
        {
            int idxplan = matriz[i, 0];
            int cantidad = matriz[i, 1];
            int estado = matriz[i, 2];

            string estadoTexto = estado == 1 ? "Activa" : "Inactiva";
            Console.WriteLine($"Registro {i + 1}: Plan '{planes[idxplan]}', Cantidad: {cantidad}, Estado: {estadoTexto}");
        }
    }

    static void calcularTotal(int[,] matriz, double[] precios, int contador)
    {
        if (contador == 0)
        {
            Console.WriteLine($"\nNohay ingresos que calcular. No existen registros de solicitudes.");
            return;
        }

        double totalIngresos = 0;

        for (int i = 0; i < contador; i++)
        {
            int idxplan = matriz[i, 0];
            int cantidad = matriz[i, 1];
            int estado = matriz[i, 2];

            // Solo suma el total de las transacciones activas / no toma en cuenta las transacciones inactivas
            if (estado != 0)
            {
                double preciounitario = precios[idxplan];// vinculacion directa entre el indice del plan y su precio correspondiente
                totalIngresos += preciounitario * cantidad; // Suma el ingreso
            }
        }
        Console.WriteLine($"\n===================================================");
        Console.WriteLine($"\nIngresos totales: ${totalIngresos:F2}");
        Console.WriteLine($"\n===================================================");
    }
}
