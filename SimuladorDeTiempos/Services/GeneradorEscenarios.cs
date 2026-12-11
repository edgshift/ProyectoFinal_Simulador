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

            for (int i = 0; i < cantidad; i++)
            {
                var rnd = new Random();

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
