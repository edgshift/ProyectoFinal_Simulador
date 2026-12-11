using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SimuladorDeTiempos.Conditions
{
    public class Estadisticas
    {
        //Nos permite conocer los calculos en cuanto las entregas y tiempos realizados de las entregas.

        public int CantidadEntregas { get; private set; }
        public long SumaTotalSegundos { get; private set; }
        public int TiempoMinimo { get; private set; } = int.MaxValue;
        public int TiempoMaximo { get; private set; } = int.MinValue;
        public int EntregasHasta30Minutos { get; private set; }
        public int EntregasMas45Minutos { get; private set; }
    }
}
