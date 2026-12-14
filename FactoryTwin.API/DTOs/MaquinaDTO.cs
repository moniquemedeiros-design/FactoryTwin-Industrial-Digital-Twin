namespace FactoryTwin.API.DTOs
{
    public class MaquinaDTO
    {
        public int Id { get; set; }
        public string Nome { get; set; } = string.Empty;
        public string? Modelo { get; set; }
        public string? Fabricante { get; set; }
        public string? Status { get; set; }
        public int EstacaoId { get; set; }
        public string? NomeEstacao { get; set; }
        public DateTime DataCadastro { get; set; }
    }
}
