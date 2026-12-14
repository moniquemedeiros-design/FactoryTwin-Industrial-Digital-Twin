namespace FactoryTwin.API.DTOs
{
    public class SimulacaoDTO
    {
        public int Id { get; set; }
        public string Nome { get; set; } = string.Empty;
        public int LinhaProducaoId { get; set; }
        public string? NomeLinhaProducao { get; set; }
        public DateTime DataExecucao { get; set; }
        public string Status { get; set; } = string.Empty;
        public int QuantidadeProduzida { get; set; }
        public double DuracaoMinutos { get; set; }
        public string? Observacoes { get; set; }
        public List<int> ResultadosIds { get; set; } = new();
    }
}
