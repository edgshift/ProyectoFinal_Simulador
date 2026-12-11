using SimuladorDeTiempos.Conditions;
using SimuladorDeTiempos.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SimuladorDeTiempos.Services
{
    public static class SolucionSecuencial
    {
        public static Resultados_Ejecucion Ejecutar(
            IReadOnlyList<Escenarios> escenarios,
            IReadOnlyList<Tramo> tramos)
        {
            ValidarTramos(tramos);

            var resultados = new ResultadoEntrega[escenarios.Count];
            var estadisticas = new Estadisticas();

            for (int i = 0; i < escenarios.Count; i++)
            {
                var escenario = escenarios[i];
                var resultado = CrearResultado(escenario, tramos);

                resultados[i] = resultado;
                estadisticas.Agregar(resultado);
            }

            return new Resultados_Ejecucion
            {
                Entregas = resultados,
                Estadisticas = estadisticas
            };
        }

        internal static void ValidarTramos(IReadOnlyList<Tramo> tramos)
        {
            if (tramos.Count != 3)
                throw new ArgumentException(
                    "El recorrido debe contener exactamente tres tramos.");
        }

        internal static ResultadoEntrega CrearResultado(
            Escenarios escenario,
            IReadOnlyList<Tramo> tramos)
        {
            return new ResultadoEntrega
            {
                Tramo1 = escenario.EscenarioTramo1,
                Tramo2 = escenario.EscenarioTramo2,
                Tramo3 = escenario.EscenarioTramo3,
                TiempoTramo1 = CalculadoraTrafico.CalcularTiempo(
                    tramos[0].TiempoBaseSegundos, escenario.EscenarioTramo1),
                TiempoTramo2 = CalculadoraTrafico.CalcularTiempo(
                    tramos[1].TiempoBaseSegundos, escenario.EscenarioTramo2),
                TiempoTramo3 = CalculadoraTrafico.CalcularTiempo(
                    tramos[2].TiempoBaseSegundos, escenario.EscenarioTramo3)
            };
        }
    }
}
