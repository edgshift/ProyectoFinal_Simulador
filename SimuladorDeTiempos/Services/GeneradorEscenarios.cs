using SimuladorDeTiempos.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SimuladorDeTiempos.Services
{
    public class GeneradorEscenarios
    {
        public static List<Escenarios> Generar(int cantidad)
        {
            if (cantidad <= 0)
                throw new ArgumentException(
                    "La cantidad debe ser mayor que cero.");

            var escenarios = new List<Escenarios>(cantidad);
            var rnd = new Random(13); // Semilla fija para reproducibilidad.


            for (int i = 0; i < cantidad; i++)
            {
                escenarios.Add(new Escenarios
                {
                    EscenarioTramo1 = rnd.Next(0, 100),
                    EscenarioTramo2 = rnd.Next(0, 100),
                    EscenarioTramo3 = rnd.Next(0, 100)
                });
            }

            return escenarios;
        }
    }
}
