
using SimuladorDeTiempos.Conditions;
using SimuladorDeTiempos.Entity;
using SimuladorDeTiempos.Services;
using System;
using System.Diagnostics;

namespace SimuladorDeTiempos
{
    internal class Program 
    {

        //Cantidad de simulaciones. 
        const int simulaciones = 1000000;

        static void Main(string[] args) 
        {
            // Tiempos base de cada tramo (segundos)
            const int T1_Tb = 480;
            const int T2_Tb = 720;
            const int T3_Tb = 300;


            Console.WriteLine("==========================================");
            Console.WriteLine("   SIMULADOR DE TIEMPOS DE ENTREGA");
            Console.WriteLine("==========================================");

            Tramo[] tramos =
            {
                new("Centro de distribución - Avenida principal", T1_Tb),
                new("Avenida principal - Zona residencial", T2_Tb),
                new("Zona residencial - Destino", T3_Tb)
            };

            Console.WriteLine("\nTIEMPOS BASE");

            foreach (var tramo in tramos)
            {
                Console.WriteLine(
                    $"{tramo.Nombre}: " +
                    $"{tramo.TiempoBaseSegundos / 60} minutos");
            }

            Console.WriteLine(
                $"\nCantidad de simulaciones: {simulaciones:N0}");

            string? procesador = Environment.GetEnvironmentVariable("PROCESSOR_IDENTIFIER");
            Console.WriteLine(
                $"{procesador ?? "Procesador desconocido"}"); // Registrar el nombre del procesador

            Console.WriteLine(
                $"Núcleos lógicos: {Environment.ProcessorCount}");

            // Ejecutar una única prueba con la cantidad establecida.
            EjecutarPrueba(simulaciones, tramos);

            Console.WriteLine("\n==========================================");
            Console.WriteLine("          FIN DE LAS SIMULACIONES");
        }

        private static void EjecutarPrueba(
            int cantidad,
            Tramo[] tramos)
        {
            Console.WriteLine("\n------------------------------------------");
            Console.WriteLine($"SIMULACIONES: {cantidad:N0}");
            Console.WriteLine("------------------------------------------");

            // Generar los escenarios antes de medir el rendimiento.
            List<Escenarios> escenarios =
                GeneradorEscenarios.Generar(cantidad);

            Console.WriteLine("Escenarios generados correctamente.");

            // Calentamiento de ambas implementaciones.
            var calentamientoSecuencial =
                SolucionSecuencial.Ejecutar(escenarios, tramos);

            var calentamientoParalelo =
                SolucionParalela.Ejecutar(escenarios, tramos);


            if (!CompararResultados(
                calentamientoSecuencial,
                calentamientoParalelo))
            {
                throw new InvalidOperationException(
                    "Los resultados del calentamiento no coinciden.");
            }

            Console.WriteLine("Calentamiento completado.");

            var tiemposParalelos = new List<double>();
            var tiemposSecuenciales = new List<double>();

            Resultados_Ejecucion? resultadoSecuencial = null;
            Resultados_Ejecucion? resultadoParalelo = null;

            var reloj = new Stopwatch();

            // Realizar las mediciones de rendimiento.
            for (int i = 0; i < 5; i++)
            {
                // Alternar el orden de ejecución.
                if (i % 2 == 0)
                {
                    reloj.Restart();

                    resultadoSecuencial =
                        SolucionSecuencial.Ejecutar(escenarios, tramos);

                    reloj.Stop();

                    tiemposSecuenciales.Add(
                        reloj.Elapsed.TotalMilliseconds);

                    reloj.Restart();

                    resultadoParalelo =
                        SolucionParalela.Ejecutar(escenarios, tramos);

                    reloj.Stop();

                    tiemposParalelos.Add(
                        reloj.Elapsed.TotalMilliseconds);
                }
                else
                {
                    reloj.Restart();

                    resultadoParalelo =
                        SolucionParalela.Ejecutar(escenarios, tramos);

                    reloj.Stop();

                    tiemposParalelos.Add(
                        reloj.Elapsed.TotalMilliseconds);

                    reloj.Restart();

                    resultadoSecuencial =
                        SolucionSecuencial.Ejecutar(escenarios, tramos);

                    reloj.Stop();

                    tiemposSecuenciales.Add(
                        reloj.Elapsed.TotalMilliseconds);
                }

                Console.WriteLine($"Medición {i + 1} completada.");
            }

            // Calcular las medianas de los tiempos.
            double medianaSecuencial =
                CalcularMediana(tiemposSecuenciales);

            double medianaParalela =
                CalcularMediana(tiemposParalelos);

            // Calcular el speedup.
            double speedup = medianaParalela == 0
                ? 0
                : medianaSecuencial / medianaParalela;

            // Validar los resultados finales.
            bool coinciden = CompararResultados(
                resultadoSecuencial!,
                resultadoParalelo!);

            Console.WriteLine("\nVALIDACIÓN");

            Console.WriteLine(coinciden
                ? "Los resultados coinciden correctamente."
                : "ERROR: Los resultados son diferentes.");

            // Mostrar resultados de las entregas.
            MostrarEntregas(
                escenarios,
                resultadoSecuencial!.Entregas,
                10);

            // Mostrar estadísticas generales.
            MostrarEstadisticas(
                resultadoSecuencial.Estadisticas);

            // Mostrar rendimiento.
            MostrarRendimiento(
                tiemposSecuenciales,
                tiemposParalelos,
                medianaSecuencial,
                medianaParalela,
                speedup);
        }



        private static void MostrarRendimiento(
        List<double> secuenciales,
        List<double> paralelos,
        double medianaSecuencial,
        double medianaParalela,
        double speedup)
        {
            Console.WriteLine("\nRENDIMIENTO");

            Console.WriteLine("\nMediciones secuenciales:");

            for (int i = 0; i < secuenciales.Count; i++)
            {
                Console.WriteLine(
                    $"Medición {i + 1}: {secuenciales[i]:F3} ms");
            }

            Console.WriteLine("\nMediciones paralelas:");

            for (int i = 0; i < paralelos.Count; i++)
            {
                Console.WriteLine(
                    $"Medición {i + 1}: {paralelos[i]:F3} ms");
            }

            Console.WriteLine(
                $"\nMediana secuencial: {medianaSecuencial:F3} ms");

            Console.WriteLine(
                $"Mediana paralela: {medianaParalela:F3} ms");

            Console.WriteLine($"Speedup: {speedup:F2} veces");

            Console.WriteLine(speedup > 1
                ? "La versión paralela fue más rápida."
                : speedup < 1
                    ? "La versión secuencial fue más rápida."
                    : "Ambas versiones tuvieron el mismo rendimiento.");
        }


        private static void MostrarEstadisticas(
        Estadisticas e)
        {
            Console.WriteLine("\nESTADÍSTICAS GENERALES");

            Console.WriteLine(
                $"Cantidad de entregas: {e.CantidadEntregas:N0}");

            Console.WriteLine(
                $"Suma total: {e.SumaTotalSegundos:N0} segundos");

            Console.WriteLine(
                $"Tiempo promedio: {e.CalcularPromedioSegundos() / 60.0:F2} minutos");

            Console.WriteLine(
                $"Tiempo mínimo: {e.TiempoMinimo / 60.0:F2} minutos");

            Console.WriteLine(
                $"Tiempo máximo: {e.TiempoMaximo / 60.0:F2} minutos");

            Console.WriteLine(
                $"Entregas hasta 30 minutos: " +
                $"{e.EntregasHasta30Minutos:N0} " +
                $"({e.CalcularPorcentajeHasta30():F2} %)");

            Console.WriteLine(
                $"Entregas de más de 45 minutos: " +
                $"{e.EntregasMas45Minutos:N0} " +
                $"({e.CalcularPorcentajeMas45():F2} %)");
        }


        private static double CalcularMediana(
        List<double> tiempos)
        {
            var ordenados = new List<double>(tiempos);
            ordenados.Sort();

            int cantidad = ordenados.Count;

            if (cantidad == 0)
                return 0;

            if (cantidad % 2 != 0)
                return ordenados[cantidad / 2];

            return (
                ordenados[cantidad / 2 - 1] +
                ordenados[cantidad / 2]
            ) / 2.0;
        }

        private static void MostrarEntregas(
        List<Escenarios> escenarios,
        ResultadoEntrega[] resultados,
        int limite)
        {
            Console.WriteLine("\nDETALLE DE LAS PRIMERAS ENTREGAS");

            Console.WriteLine(
                "Aleatorios | Condiciones | Tiempos por tramo | Total");

            int cantidad = Math.Min(limite, resultados.Length);

            for (int i = 0; i < cantidad; i++)
            {
                var e = escenarios[i];
                var r = resultados[i];

                string condiciones =
                    $"{CalculadoraTrafico.ObtenerCondicion(e.EscenarioTramo1)}, " +
                    $"{CalculadoraTrafico.ObtenerCondicion(e.EscenarioTramo2)}, " +
                    $"{CalculadoraTrafico.ObtenerCondicion(e.EscenarioTramo3)}";

                Console.WriteLine(
                    $"{e.EscenarioTramo1}, " +
                    $"{e.EscenarioTramo2}, " +
                    $"{e.EscenarioTramo3} | " +
                    $"{condiciones} | " +
                    $"{r.TiempoTramo1 / 60.0:F1}, " +
                    $"{r.TiempoTramo2 / 60.0:F1}, " +
                    $"{r.TiempoTramo3 / 60.0:F1} min | " +
                    $"{r.TiempoTotal / 60.0:F1} min");
            }
        }


        private static bool CompararResultados(
            Resultados_Ejecucion secuencial,
            Resultados_Ejecucion paralelo)
        {
            var a = secuencial.Estadisticas;
            var b = paralelo.Estadisticas;

            if (a.CantidadEntregas != b.CantidadEntregas ||
                a.SumaTotalSegundos != b.SumaTotalSegundos ||
                a.TiempoMinimo != b.TiempoMinimo ||
                a.TiempoMaximo != b.TiempoMaximo ||
                a.EntregasHasta30Minutos != b.EntregasHasta30Minutos ||
                a.EntregasMas45Minutos != b.EntregasMas45Minutos)
            {
                return false;
            }

            for (int i = 0; i < secuencial.Entregas.Length; i++)
            {
                var x = secuencial.Entregas[i];
                var y = paralelo.Entregas[i];

                if (
                    x.Tramo1 != y.Tramo1 ||
                    x.Tramo2 != y.Tramo2 ||
                    x.Tramo3 != y.Tramo3 ||
                    x.TiempoTramo1 != y.TiempoTramo1 ||
                    x.TiempoTramo2 != y.TiempoTramo2 ||
                    x.TiempoTramo3 != y.TiempoTramo3)
                {
                    return false;
                }
            }

            return true;
        }
    }
}
