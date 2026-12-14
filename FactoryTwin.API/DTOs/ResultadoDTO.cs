namespace FactoryTwin.API.DTOs
{
    public class ResultadoDTO
    {
        public int Id { get; set; }
        public int SimulacaoId { get; set; }
        public string? NomeSimulacao { get; set; }
        public double Produtividade { get; set; }
        public double Eficiencia { get; set; }
        public double TempoMedioProducao { get; set; }
        public int TotalProduzido { get; set; }
        public DateTime DataRegistro { get; set; }
        public string? Observacoes { get; set; }
    }
}
