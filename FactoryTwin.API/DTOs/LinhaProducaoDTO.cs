namespace FactoryTwin.API.DTOs
{
    public class LinhaProducaoDTO
    {
        public int Id { get; set; }
        public string Nome { get; set; } = string.Empty;
        public string? Descricao { get; set; }
        public bool Ativa { get; set; }
        public DateTime DataCriacao { get; set; }
    }
}
