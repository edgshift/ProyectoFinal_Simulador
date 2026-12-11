using SimuladorDeTiempos.Conditions;
using SimuladorEntregas.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SimuladorDeTiempos.Entity
{
    public class Resultados_Ejecucion
    {
        //Permite agrupar los resultados de las entregas y las estadisticas de la ejecucion de la simulacion.
        public ResultadoEntrega[] Entregas { get; set; } = [];
        public Estadisticas Estadisticas { get; set; } = new();
    }
}
