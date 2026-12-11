using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SimuladorDeTiempos.Conditions
{
    public static class CalculadoraTrafico
    {
        public static string ObtenerCondicion(int numero)
        {
            if (numero is >= 0 and <= 59)
                return "Normal";

            if (numero is >= 60 and <= 89)
                return "Moderada";

            if (numero is >= 90 and <= 99)
                return "Congestionada";

            throw new ArgumentOutOfRangeException(
                nameof(numero), "El número debe estar entre 0 y 99.");
        }

        public static int CalcularTiempo(int tiempoBase, int numero)
        {
            if (tiempoBase < 0)
                throw new ArgumentOutOfRangeException(nameof(tiempoBase));

            if (numero is >= 0 and <= 59)
                return tiempoBase;

            if (numero is >= 60 and <= 89)
                return tiempoBase + tiempoBase / 2;

            if (numero is >= 90 and <= 99)
                return tiempoBase * 2;

            throw new ArgumentOutOfRangeException(
                nameof(numero), "El número debe estar entre 0 y 99.");
        }
    }

}
