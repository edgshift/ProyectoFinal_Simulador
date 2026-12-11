using SimuladorDeTiempos.Entity;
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

        public double CalcularPromedioSegundos()
        {
            if (CantidadEntregas == 0)
                return 0;

            return (double)SumaTotalSegundos / CantidadEntregas;
        }

        public double CalcularPorcentajeHasta30()
        {
            if (CantidadEntregas == 0)
                return 0;

            return (double)EntregasHasta30Minutos
                / CantidadEntregas * 100;
        }

        public double CalcularPorcentajeMas45()
        {
            if (CantidadEntregas == 0)
                return 0;

            return (double)EntregasMas45Minutos
                / CantidadEntregas * 100;
        }


        public void Agregar(ResultadoEntrega resultado)
        {
            int tiempo = resultado.TiempoTotal;
            CantidadEntregas++;
            SumaTotalSegundos += tiempo;
            TiempoMinimo = Math.Min(TiempoMinimo, tiempo);
            TiempoMaximo = Math.Max(TiempoMaximo, tiempo);

            if (tiempo <= 30 * 60)
                EntregasHasta30Minutos++;

            if (tiempo > 45 * 60)
                EntregasMas45Minutos++;
        }


        //Permite combinar las estadisticas obtenidas en la SimulacionParalela
        public void Combinar(Estadisticas otra)
        {
            if (otra.CantidadEntregas == 0)
                return;

            CantidadEntregas += otra.CantidadEntregas;
            SumaTotalSegundos += otra.SumaTotalSegundos;
            TiempoMinimo = Math.Min(TiempoMinimo, otra.TiempoMinimo);
            TiempoMaximo = Math.Max(TiempoMaximo, otra.TiempoMaximo);
            EntregasHasta30Minutos += otra.EntregasHasta30Minutos;
            EntregasMas45Minutos += otra.EntregasMas45Minutos;
        }
    }
}
