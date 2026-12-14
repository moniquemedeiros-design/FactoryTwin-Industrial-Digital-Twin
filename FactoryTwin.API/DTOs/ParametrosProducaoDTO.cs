namespace FactoryTwin.API.DTOs
{
    public class ParametrosProducaoDTO
    {
        public int Id { get; set; }
        public int LinhaProducaoId { get; set; }
        public string? NomeLinhaProducao { get; set; }
        public int MetaProducao { get; set; }
        public int TempoDisponivelMinutos { get; set; }
        public double TaxaDefeitos { get; set; }
        public double Disponibilidade { get; set; }
        public DateTime DataAtualizacao { get; set; }
    }
}
