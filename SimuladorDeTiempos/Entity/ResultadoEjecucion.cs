using SimuladorEntregas.Entity;

public class ResultadoEjecucion
{
    public ResultadoEntrega[] Entregas { get; set; } = [];
    public Estadisticas Estadisticas { get; set; } = new();
}