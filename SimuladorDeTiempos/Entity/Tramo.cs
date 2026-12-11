using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SimuladorDeTiempos.Entity
{
    public class Tramo
    {
        public string Nombre { get; set; }
        public int TiempoBaseSegundos { get; set; }

        public Tramo(string nombre, int tiempoBaseSegundos)
        {
            Nombre = nombre;
            TiempoBaseSegundos = tiempoBaseSegundos;
        }
    }
}
