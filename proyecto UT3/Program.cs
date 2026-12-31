using System;
using System.Collections.Generic;

class Program
{
    const string CodigoPromocion = "APROBADO";

    static void Main()
    {
        // Catálogo principal 
        string[] modelos = { "Root Industries Type R", "Envy Prodigy S9", "Fuzion Z300", "Lucky Prospect", "Sin patinete (solo piezas)" };
        double[] preciosModelos = { 219.95, 249.95, 179.99, 199.95, 0 };

        // Complementos 
        string[] piezas = {
            "Tabla Root Industries Invictus 2", "Tabla Tilt Stage III", "Tabla Blunt Envy Deck", "Tabla Lucky Crew",
            "Manillar Root Industries Air", "Manillar Lucky Vulcan", "Manillar Fuzion Pro Bars", "Manillar Tilt Integrated",
            "Ruedas Root Industries Air 110mm", "Ruedas Lucky Pilot 110mm", "Ruedas Envy Hollowcore 110mm", "Ruedas Fuzion Hollow Core 100mm",
            "Rodamientos ABEC 9 (pack 4)", "Grip tape Lucky", "Abrazadera Tilt Sentry", "Horquilla Root Industries Type R" };
        double[] preciosPiezas = {
            139.95, 129.95, 119.95, 99.95,
            79.95, 59.95, 49.95, 74.95,
            29.95, 24.95, 32.95, 19.95,
            14.95, 12.95, 39.95, 49.95 };

        // Modalidades
        string[] modalidades = { "Recogida en tienda", "Envío a domicilio" };
        double[] costesModalidad = { 0, 9.99 };

        // Registros de la sesión
        List<string> clientes = new List<string>();
        List<double> totales = new List<double>();
        Dictionary<int, string> tickets = new Dictionary<int, string>();
        int[,] recuento = new int[modelos.Length, modalidades.Length];

        int opcion;
        do
        {
            MostrarMenu();
            opcion = LeerOpcion("Elige una opción: ", 0, 4);

            if (opcion == 1)
            {
                NuevaCompra(modelos, preciosModelos, piezas, preciosPiezas, modalidades, costesModalidad,
                            clientes, totales, tickets, recuento);
            }
            else if (opcion == 2)
            {
                MostrarResumen(clientes, totales);
            }
            else if (opcion == 3)
            {
                MostrarHistorial(clientes, totales, tickets);
            }
            else if (opcion == 4)
            {
                MostrarInforme(modelos, modalidades, recuento);
            }
        } while (opcion != 0);

        Console.WriteLine("¡Gracias por visitar ScootWorld! Hasta pronto.");
        Console.WriteLine("Operaciones: " + totales.Count + " | Ingresos: " + SumarTotales(totales).ToString("F2") + " EUR");
    }

    #region Menú y lectura
    static void MostrarMenu()
    {
        Console.WriteLine();
        Console.WriteLine("=== SCOOTWORLD ===");
        Console.WriteLine("1. Nueva compra");
        Console.WriteLine("2. Consultar caja");
        Console.WriteLine("3. Historial");
        Console.WriteLine("4. Informe de actividad");
        Console.WriteLine("0. Salir");
    }

    static int LeerOpcion(string mensaje, int minimo, int maximo)
    {
        int opcion;
        do
        {
            Console.Write(mensaje);
            opcion = int.Parse(Console.ReadLine()!);
            if (opcion < minimo || opcion > maximo)
            {
                Console.WriteLine("Opción no válida.");
            }
        } while (opcion < minimo || opcion > maximo);
        return opcion;
    }

    static string LeerTexto(string mensaje)
    {
        Console.Write(mensaje);
        return (Console.ReadLine() ?? "").Trim();
    }

    static string LeerTextoObligatorio(string mensaje)
    {
        string texto;
        do
        {
            texto = LeerTexto(mensaje);
            if (texto == "")
            {
                Console.WriteLine("Este dato no puede estar vacío.");
            }
        } while (texto == "");
        return texto;
    }

    static double LeerPago(double total)
    {
        double entregado;
        do
        {
            Console.Write("Dinero entregado: ");
            entregado = double.Parse(Console.ReadLine()!);
            if (entregado < total)
            {
                Console.WriteLine("Importe insuficiente. Introduce el importe completo.");
            }
        } while (entregado < total);
        return entregado;
    }
    #endregion

    #region Compra
    static void NuevaCompra(string[] modelos, double[] preciosModelos, string[] piezas, double[] preciosPiezas,
                            string[] modalidades, double[] costesModalidad, List<string> clientes,
                            List<double> totales, Dictionary<int, string> tickets, int[,] recuento)
    {
        string cliente = LeerTextoObligatorio("Nombre del cliente: ");
        int modelo = ElegirCatalogo("PATINETES", modelos, preciosModelos);
        List<int> seleccion = ElegirPiezas(piezas, preciosPiezas, preciosModelos[modelo]);

        if (seleccion == null)
        {
            Console.WriteLine("Compra cancelada.");
            return;
        }
        if (preciosModelos[modelo] == 0 && seleccion.Count == 0)
        {
            Console.WriteLine("No has elegido ningún producto. Compra cancelada.");
            return;
        }

        int modalidad = ElegirCatalogo("ENTREGA", modalidades, costesModalidad);
        string direccion = "";
        if (modalidad == 1)
        {
            direccion = LeerTextoObligatorio("Dirección de envío: ");
        }

        string codigo = LeerTexto("Código promocional (Intro si no tienes): ").ToUpper();
        bool conDescuento = codigo == CodigoPromocion;
        if (codigo != "" && !conDescuento)
        {
            Console.WriteLine("Código no válido.");
        }

        double subtotal = CalcularSubtotal(preciosModelos[modelo], seleccion, preciosPiezas);
        double descuento = CalcularDescuento(subtotal, conDescuento);
        double envio = costesModalidad[modalidad];
        double total = subtotal - descuento + envio;

        Console.WriteLine();
        Console.WriteLine("Subtotal: " + subtotal.ToString("F2") + " EUR");
        Console.WriteLine("Descuento: -" + descuento.ToString("F2") + " EUR");
        Console.WriteLine("Envío: " + envio.ToString("F2") + " EUR");
        Console.WriteLine("TOTAL A PAGAR: " + total.ToString("F2") + " EUR");

        double entregado = LeerPago(total);
        int numero = totales.Count + 1;
        string ticket = CrearTicket(numero, cliente, modelos[modelo], preciosModelos[modelo], seleccion, piezas, preciosPiezas,
                                    modalidades[modalidad], direccion, subtotal, descuento, envio, total, entregado);

        // Registro (
        clientes.Add(cliente);
        totales.Add(total);
        tickets.Add(numero, ticket);
        recuento[modelo, modalidad]++;

        Console.WriteLine(ticket);
    }

    // Devuelve el índice elegido
    static int ElegirCatalogo(string titulo, string[] nombres, double[] precios)
    {
        Console.WriteLine("--- " + titulo + " ---");
        for (int i = 0; i < nombres.Length; i++)
        {
            Console.WriteLine((i + 1) + ". " + nombres[i] + " - " + precios[i].ToString("F2") + " EUR");
        }
        return LeerOpcion("Elige: ", 1, nombres.Length) - 1;
    }

    // Devuelve los índices elegidos
    static List<int> ElegirPiezas(string[] piezas, double[] precios, double precioModelo)
    {
        List<int> seleccion = new List<int>();
        int opcion;
        do
        {
            Console.WriteLine("--- PIEZAS Y REPUESTOS ---");
            for (int i = 0; i < piezas.Length; i++)
            {
                string marca = seleccion.Contains(i) ? " [añadido]" : "";
                Console.WriteLine((i + 1) + ". " + piezas[i] + " - " + precios[i].ToString("F2") + " EUR" + marca);
            }
            Console.WriteLine("Elige una pieza para añadirla o quitarla.");
            Console.WriteLine("0. Continuar | -1. Cancelar compra");
            opcion = LeerOpcion("Elige: ", -1, piezas.Length);

            if (opcion == -1)
            {
                return null!;
            }
            if (opcion > 0)
            {
                int indice = opcion - 1;
                if (seleccion.Contains(indice))
                {
                    seleccion.Remove(indice);
                    Console.WriteLine("Quitado: " + piezas[indice]);
                }
                else
                {
                    seleccion.Add(indice);
                    Console.WriteLine("Añadido: " + piezas[indice]);
                }
                double provisional = CalcularSubtotal(precioModelo, seleccion, precios);
                Console.WriteLine("Piezas: " + seleccion.Count + " | Total provisional: " + provisional.ToString("F2") + " EUR");
            }
        } while (opcion != 0);
        return seleccion;
    }

    static double CalcularSubtotal(double precioModelo, List<int> seleccion, double[] precios)
    {
        double subtotal = precioModelo;
        foreach (int indice in seleccion)
        {
            subtotal += precios[indice];
        }
        return subtotal;
    }

    static double CalcularDescuento(double subtotal, bool conDescuento)
    {
        if (conDescuento)
        {
            return subtotal * 0.10;
        }
        return 0;
    }

    static string CrearTicket(int numero, string cliente, string modelo, double precioModelo, List<int> seleccion,
                              string[] piezas, double[] precios, string modalidad, string direccion,
                              double subtotal, double descuento, double envio, double total, double entregado)
    {
        string texto = "\n========== TICKET SCOOTWORLD ==========\n";
        texto += "Operación nº: " + numero + "\n";
        texto += "Cliente: " + cliente + "\n";
        texto += "Patinete: " + modelo + " - " + precioModelo.ToString("F2") + " EUR\n";
        texto += "Piezas:\n";
        if (seleccion.Count == 0)
        {
            texto += "  (ninguna)\n";
        }
        foreach (int indice in seleccion)
        {
            texto += "  - " + piezas[indice] + ": " + precios[indice].ToString("F2") + " EUR\n";
        }
        texto += "Entrega: " + modalidad + "\n";
        if (direccion != "")
        {
            texto += "Dirección: " + direccion + "\n";
        }
        texto += "Subtotal: " + subtotal.ToString("F2") + " EUR\n";
        texto += "Descuento: -" + descuento.ToString("F2") + " EUR\n";
        texto += "Envío: " + envio.ToString("F2") + " EUR\n";
        texto += "TOTAL: " + total.ToString("F2") + " EUR\n";
        texto += "Entregado: " + entregado.ToString("F2") + " EUR\n";
        texto += "Cambio: " + (entregado - total).ToString("F2") + " EUR\n";
        texto += "=======================================";
        return texto;
    }
    #endregion

    #region Consultas
    static double SumarTotales(List<double> totales)
    {
        double suma = 0;
        foreach (double total in totales)
        {
            suma += total;
        }
        return suma;
    }

    static void MostrarResumen(List<string> clientes, List<double> totales)
    {
        if (totales.Count == 0)
        {
            Console.WriteLine("Todavía no se ha cobrado nada.");
            return;
        }
        int maximo = 0;
        for (int i = 1; i < totales.Count; i++)
        {
            if (totales[i] > totales[maximo])
            {
                maximo = i;
            }
        }
        double suma = SumarTotales(totales);
        Console.WriteLine("Operaciones cobradas: " + totales.Count);
        Console.WriteLine("Recaudación: " + suma.ToString("F2") + " EUR");
        Console.WriteLine("Importe medio: " + (suma / totales.Count).ToString("F2") + " EUR");
        Console.WriteLine("Compra más cara: " + totales[maximo].ToString("F2") + " EUR (" + clientes[maximo] + ")");
    }

    static void MostrarHistorial(List<string> clientes, List<double> totales, Dictionary<int, string> tickets)
    {
        if (totales.Count == 0)
        {
            Console.WriteLine("No hay operaciones.");
            return;
        }
        for (int i = 0; i < totales.Count; i++)
        {
            Console.WriteLine("Nº " + (i + 1) + " | " + clientes[i] + " | " + totales[i].ToString("F2") + " EUR");
        }
        int numero = LeerOpcion("Número de ticket (0 para volver): ", 0, int.MaxValue);
        if (numero == 0)
        {
            return;
        }
        if (tickets.ContainsKey(numero))
        {
            Console.WriteLine(tickets[numero]);
        }
        else
        {
            Console.WriteLine("No existe esa operación.");
        }
    }

    static void MostrarInforme(string[] modelos, string[] modalidades, int[,] recuento)
    {
        int[] totalModalidad = new int[modalidades.Length];
        int totalSesion = 0;
        Console.WriteLine("--- INFORME DE ACTIVIDAD ---");
        for (int fila = 0; fila < modelos.Length; fila++)
        {
            int totalFila = 0;
            Console.WriteLine(modelos[fila]);
            for (int columna = 0; columna < modalidades.Length; columna++)
            {
                Console.WriteLine("  " + modalidades[columna] + ": " + recuento[fila, columna]);
                totalFila += recuento[fila, columna];
                totalModalidad[columna] += recuento[fila, columna];
            }
            Console.WriteLine("  Total: " + totalFila);
            totalSesion += totalFila;
        }
        for (int columna = 0; columna < modalidades.Length; columna++)
        {
            Console.WriteLine("Total " + modalidades[columna] + ": " + totalModalidad[columna]);
        }
        Console.WriteLine("Total de la sesión: " + totalSesion);
    }
    #endregion
} 