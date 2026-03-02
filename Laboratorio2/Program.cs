int opciones = 0;

int ventas = 0;
int totalAcumalado = 0;
int ventaMayor = 0; 

while (opciones != 5)
{
    Console.WriteLine("Menú: \n1. Registrar ventas del día \n2. Mostrar resumen del día \n3. Clasificar el desempeño del día \n4. Reiniciar datos \n5. Salir \n");
    opciones = int.Parse(Console.ReadLine());


    switch (opciones)
    {
        case 1:
            Console.Clear();
            Console.WriteLine("Cuentas ventas desea agregar: ");
            int seleccion = int.Parse(Console.ReadLine());

            for (int i = 1; i <= seleccion; i++)
            {
                Console.WriteLine("Ingrese monto de la venta: ");
                int montoVenta = int.Parse(Console.ReadLine());

                if (montoVenta >= 0)
                {
                    if (montoVenta > ventaMayor)
                    {
                        ventaMayor = montoVenta;
                    }

                    ventas++;
                    totalAcumalado += montoVenta;
                }
                else
                {
                    Console.WriteLine("Monto no valido");
                }
            }
            Console.Clear();
            break;


        case 2:
            Console.Clear();
            Console.WriteLine();
            Console.WriteLine("Resumen del día ");
            Console.WriteLine($"Total de ventas: {ventas}");
            Console.WriteLine($"Total acoumulado: Q{totalAcumalado}");
            double promedio = totalAcumalado / ventas;
            Console.WriteLine($"Promedio de ventas: {promedio}");
            Console.WriteLine($"Venta mayor: {ventaMayor} \n");
            break;

        case 3:

            Console.WriteLine("Desempeño del día: ...");
            if (totalAcumalado < 2500)
            {
                Console.WriteLine("Desemepeño malo\n");
            }
            else if (totalAcumalado < 5000)
            {
                Console.WriteLine("Desempeño aceptable\n");
            }
            else
            {
                Console.WriteLine("Desempeño excelente\n");
            }
            break;

        case 4:
            Console.Clear();
            Console.WriteLine("Datos reiniciados.\n");
            ventas = 0;
            totalAcumalado = 0;
            ventaMayor = 0;

            break;
        case 5:
            Console.WriteLine("Saliendo del programa...");
            break;
        default:
            Console.Clear();
            Console.WriteLine("Opción no válida. Por favor, ingrese una opción del 1 al 5.");
            break;
    }
}