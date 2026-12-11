using SimuladorDeTiempos.Conditions;
using SimuladorDeTiempos.Entity;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace SimuladorDeTiempos.Services
{
    public static class SolucionParalela
    {

        public static Resultados_Ejecucion Ejecutar(
        IReadOnlyList<Escenarios> escenarios,
        IReadOnlyList<Tramo> tramos)
        {

            SolucionSecuencial.ValidarTramos(tramos);

            var resultados = new ResultadoEntrega[escenarios.Count];
            var estadisticasFinales = new Estadisticas();
            object bloqueo = new();


            Parallel.For(
                0,
                escenarios.Count,
                () => new Estadisticas(),
                (i, estado,estadisticasLocales) =>
                {


                    var resultado = SolucionSecuencial.CrearResultado(
                        escenarios[i], tramos);

                    // Cada iteración escribe en una posición exclusiva.
                    resultados[i] = resultado;
                    estadisticasLocales.Agregar(resultado);

                    return estadisticasLocales;
                },
                estadisticasLocales =>
                {
                    // Se sincroniza únicamente la combinación final.
                    lock (bloqueo)
                    {
                        estadisticasFinales.Combinar(estadisticasLocales);
                    }
                });

            return new Resultados_Ejecucion
            {
                Entregas = resultados,
                Estadisticas = estadisticasFinales
            };
        }
    }
}