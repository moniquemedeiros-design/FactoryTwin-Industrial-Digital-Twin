namespace FactoryTwin.API.DTOs
{
    public class EstacaoDTO
    {
        public int Id { get; set; }
        public string Nome { get; set; } = string.Empty;
        public string? Descricao { get; set; }
        public int LinhaProducaoId { get; set; }
        public string? NomeLinhaProducao { get; set; }
        public bool Ativa { get; set; }
    }
}
