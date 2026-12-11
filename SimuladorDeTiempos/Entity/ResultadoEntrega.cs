namespace SimuladorDeTiempos.Entity
{
    public class ResultadoEntrega
    {
        //Para visualizar el tiempo de los recorridos a traves de los tramos 
        //Tramos de la entrega 
        public int Tramo1 { get; set; }
        public int Tramo2 { get; set; }
        public int Tramo3  { get; set; }


        //Tiempos de los tramos 
        public int TiempoTramo1 { get; set; }
        public int TiempoTramo2 { get; set; }
        public int TiempoTramo3 { get; set; }

        public int TiempoTotal =>
            TiempoTramo1 + TiempoTramo2 + TiempoTramo3;
    }
}