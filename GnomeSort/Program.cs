using System;
using System.Linq;

namespace GnomeSortDemo
{
    /// <summary>
    /// Clase principal del programa de demostración de Gnome Sort
    /// </summary>
    class Program
    {
        private static int[] arregloOriginal;
        private static int[] arregloTrabajo;
        private static bool estaOrdenado = false;

        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            InicializarPrograma();
            EjecutarMenuPrincipal();
        }

        #region Inicialización

        private static void InicializarPrograma()
        {
            MostrarEncabezado("PROGRAMA GNOME SORT OPTIMIZADO");
            int tamano = SolicitarTamanoArreglo();
            arregloOriginal = SolicitarDatosArreglo(tamano);
            arregloTrabajo = (int[])arregloOriginal.Clone();
            Console.Clear();
        }

        private static int SolicitarTamanoArreglo()
        {
            while (true)
            {
                Console.Write("Ingresa el tamaño del arreglo (1-100): ");
                if (int.TryParse(Console.ReadLine(), out int tamano) && tamano > 0 && tamano <= 100)
                    return tamano;

                MostrarError("Tamaño inválido. Debe ser un número entre 1 y 100.");
            }
        }

        private static int[] SolicitarDatosArreglo(int tamano)
        {
            int[] array = new int[tamano];
            Console.WriteLine($"\nIngresa {tamano} números enteros:\n");

            for (int i = 0; i < tamano; i++)
            {
                while (true)
                {
                    Console.Write($"  Posición [{i}]: ");
                    if (int.TryParse(Console.ReadLine(), out int valor))
                    {
                        array[i] = valor;
                        break;
                    }
                    MostrarError("Valor inválido. Ingresa un número entero.");
                }
            }

            return array;
        }

        #endregion

        #region Menú Principal

        private static void EjecutarMenuPrincipal()
        {
            bool continuar = true;

            while (continuar)
            {
                MostrarMenu();
                char opcion = LeerOpcion();
                Console.WriteLine();

                switch (opcion)
                {
                    case '1':
                        MostrarArregloOriginal();
                        break;
                    case '2':
                        MostrarArregloActual();
                        break;
                    case '3':
                        EjecutarGnomeSort();
                        break;
                    case '4':
                        ReiniciarArreglo();
                        break;
                    case '5':
                        CambiarTamanoArreglo();
                        break;
                    case '6':
                        continuar = false;
                        MostrarDespedida();
                        break;
                    default:
                        MostrarError("Opción inválida. Selecciona una opción del 1 al 6.");
                        break;
                }

                if (continuar && opcion != '6')
                    EsperarTecla();
            }
        }

        private static void MostrarMenu()
        {
            Console.Clear();
            MostrarEncabezado("MENÚ PRINCIPAL");
            Console.WriteLine("1. Mostrar arreglo original");
            Console.WriteLine("2. Mostrar arreglo actual");
            Console.WriteLine("3. Ejecutar Gnome Sort");
            Console.WriteLine("4. Reiniciar arreglo (mantener tamaño)");
            Console.WriteLine("5. Cambiar tamaño del arreglo");
            Console.WriteLine("6. Salir");
            Console.WriteLine(new string('─', 50));
        }

        private static char LeerOpcion()
        {
            Console.Write("\nSelecciona una opción: ");
            string input = Console.ReadLine();
            return string.IsNullOrEmpty(input) ? '\0' : input[0];
        }

        #endregion

        #region Operaciones del Arreglo

        private static void MostrarArregloOriginal()
        {
            MostrarEncabezado("ARREGLO ORIGINAL");
            Console.Write("Datos ingresados: ");
            ImprimirArreglo(arregloOriginal);
            Console.WriteLine($"\nTamaño: {arregloOriginal.Length} elementos");
        }

        private static void MostrarArregloActual()
        {
            MostrarEncabezado("ARREGLO ACTUAL");
            Console.Write("Estado actual: ");
            ImprimirArreglo(arregloTrabajo);
            Console.WriteLine($"\nEstado: {(estaOrdenado ? "✓ Ordenado" : "Sin ordenar")}");
        }

        private static void EjecutarGnomeSort()
        {
            if (estaOrdenado)
            {
                MostrarAdvertencia("El arreglo ya está ordenado. Usa la opción 4 para reiniciarlo.");
                return;
            }

            MostrarEncabezado("EJECUCIÓN DE GNOME SORT");
            Console.WriteLine("Presiona ENTER para iniciar el proceso paso a paso...");
            Console.ReadLine();

            GnomeSortArray(arregloTrabajo);
            estaOrdenado = true;

            Console.WriteLine("\n" + new string('═', 50));
            MostrarExito("Ordenamiento completado exitosamente");
        }

        private static void ReiniciarArreglo()
        {
            MostrarEncabezado("REINICIAR ARREGLO");

            if (!estaOrdenado)
            {
                Console.WriteLine("El arreglo no ha sido modificado.");
                Console.Write("¿Deseas ingresar nuevos valores? (S/N): ");
                if (!ConfirmarAccion())
                    return;
            }

            arregloOriginal = SolicitarDatosArreglo(arregloOriginal.Length);
            arregloTrabajo = (int[])arregloOriginal.Clone();
            estaOrdenado = false;
            MostrarExito("Arreglo reiniciado correctamente");
        }

        private static void CambiarTamanoArreglo()
        {
            MostrarEncabezado("CAMBIAR TAMAÑO");
            Console.WriteLine($"Tamaño actual: {arregloOriginal.Length} elementos");
            Console.Write("¿Continuar con el cambio? (S/N): ");

            if (!ConfirmarAccion())
                return;

            int nuevoTamano = SolicitarTamanoArreglo();
            arregloOriginal = SolicitarDatosArreglo(nuevoTamano);
            arregloTrabajo = (int[])arregloOriginal.Clone();
            estaOrdenado = false;
            MostrarExito("Arreglo redimensionado correctamente");
        }

        #endregion

        #region Algoritmo Gnome Sort

        public static void GnomeSortArray(int[] array)
        {
            MostrarEstadoInicial(array);

            int index = 0;
            int paso = 1;
            int comparaciones = 0;
            int intercambios = 0;

            while (index < array.Length)
            {
                Console.WriteLine($"\n{new string('─', 50)}");
                Console.WriteLine($"PASO {paso} | Posición del gnomo: {index}");

                if (index == 0 || array[index] >= array[index - 1])
                {
                    ProcesarAvance(array, index, ref comparaciones);
                    index++;
                }
                else
                {
                    ProcesarIntercambio(array, index, ref comparaciones, ref intercambios);
                    index--;
                }

                MostrarEstadoArreglo(array, index);
                paso++;
            }

            MostrarEstadisticas(paso - 1, comparaciones, intercambios);
        }

        private static void MostrarEstadoInicial(int[] array)
        {
            Console.WriteLine($"\n{new string('═', 50)}");
            Console.WriteLine("ESTADO INICIAL");
            Console.WriteLine($"{new string('═', 50)}");
            Console.Write("Arreglo: ");
            ImprimirArregloConMarcador(array, 0);
            Console.WriteLine();
        }

        private static void ProcesarAvance(int[] array, int index, ref int comparaciones)
        {
            Console.WriteLine("Acción: ➜ AVANZA");

            if (index > 0)
            {
                comparaciones++;
                Console.WriteLine($"Compara: {array[index]} >= {array[index - 1]} ✓");
                Console.WriteLine("Resultado: Las macetas están en orden");
            }
            else
            {
                Console.WriteLine("Resultado: Inicio del arreglo");
            }
        }

        private static void ProcesarIntercambio(int[] array, int index, ref int comparaciones, ref int intercambios)
        {
            comparaciones++;
            intercambios++;

            Console.WriteLine("Acción: ↔ INTERCAMBIA Y RETROCEDE");
            Console.WriteLine($"Compara: {array[index]} < {array[index - 1]} ✗");
            Console.WriteLine($"Intercambia: pos[{index}]({array[index]}) ↔ pos[{index - 1}]({array[index - 1]})");

            int temp = array[index];
            array[index] = array[index - 1];
            array[index - 1] = temp;
        }

        private static void MostrarEstadoArreglo(int[] array, int index)
        {
            Console.Write("Estado: ");
            ImprimirArregloConMarcador(array, index);
            Console.WriteLine();
        }

        private static void MostrarEstadisticas(int pasos, int comparaciones, int intercambios)
        {
            Console.WriteLine($"\n{new string('═', 50)}");
            Console.WriteLine("ESTADÍSTICAS DEL ALGORITMO");
            Console.WriteLine($"{new string('═', 50)}");
            Console.WriteLine($"Pasos totales:       {pasos}");
            Console.WriteLine($"Comparaciones:       {comparaciones}");
            Console.WriteLine($"Intercambios:        {intercambios}");
            Console.WriteLine($"Complejidad (peor):  O(n²)");
        }

        #endregion

        #region Métodos de Impresión

        private static void ImprimirArreglo(int[] array)
        {
            Console.Write("[");
            Console.Write(string.Join(", ", array));
            Console.Write("]");
        }

        private static void ImprimirArregloConMarcador(int[] array, int index)
        {
            Console.Write("[");
            for (int i = 0; i < array.Length; i++)
            {
                if (i == index && index < array.Length)
                    Console.Write($"►{array[i]}◄");
                else
                    Console.Write(array[i]);

                if (i < array.Length - 1)
                    Console.Write(", ");
            }
            Console.Write("]");

            if (index >= array.Length)
                Console.Write(" ✓");
        }

        #endregion

        #region Métodos de UI

        private static void MostrarEncabezado(string titulo)
        {
            Console.WriteLine($"\n{new string('═', 50)}");
            Console.WriteLine($"  {titulo}");
            Console.WriteLine($"{new string('═', 50)}\n");
        }

        private static void MostrarError(string mensaje)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"✗ {mensaje}");
            Console.ResetColor();
        }

        private static void MostrarExito(string mensaje)
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"✓ {mensaje}");
            Console.ResetColor();
        }

        private static void MostrarAdvertencia(string mensaje)
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine($"⚠ {mensaje}");
            Console.ResetColor();
        }

        private static void MostrarDespedida()
        {
            Console.Clear();
            MostrarEncabezado("GRACIAS POR USAR EL PROGRAMA");
            Console.WriteLine("Desarrollado para demostración de Gnome Sort");
            Console.WriteLine("\nPresiona cualquier tecla para salir...");
            Console.ReadKey();
        }

        private static bool ConfirmarAccion()
        {
            string respuesta = Console.ReadLine()?.Trim().ToUpper();
            return respuesta == "S" || respuesta == "SI" || respuesta == "SÍ";
        }

        private static void EsperarTecla()
        {
            Console.WriteLine("\nPresiona cualquier tecla para continuar...");
            Console.ReadKey();
        }

        #endregion
    }
}