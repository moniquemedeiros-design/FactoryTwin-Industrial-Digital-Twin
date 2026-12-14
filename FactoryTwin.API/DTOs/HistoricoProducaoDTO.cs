namespace FactoryTwin.API.DTOs
{
    public class HistoricoProducaoDTO
    {
        public int Id { get; set; }
        public int LinhaProducaoId { get; set; }
        public string? NomeLinhaProducao { get; set; }
        public int QuantidadeProduzida { get; set; }
        public int QuantidadeDefeituosa { get; set; }
        public double TempoProducaoMinutos { get; set; }
        public DateTime DataRegistro { get; set; }
        public string? Observacoes { get; set; }
    }
}
