
using System;

namespace SimuladorDeTiempos
{
    internal class Program
    {

        //Cantidad de simulaciones. 
        const int simulaciones = 1000;

        //Realiza la simulación de entregas de paquetes. 
        static double GenerarSimulaciones(int paquetes)
        {
            double entregasRealizadas = 0;

            for(int i = 0; i <= simulaciones; i++)
            {
                entregasRealizadas += Math.Sin(paquetes) 
                    * Math.Cos(i); 
            }
            return entregasRealizadas; 
        }
        static void Main(string[] args)
        {
            // Tiempos base de cada tramo (segundos)
            const int T1_Tb = 480;
            const int T2_Tb = 720;
            const int T3_Tb = 300;


        }


    }
}
