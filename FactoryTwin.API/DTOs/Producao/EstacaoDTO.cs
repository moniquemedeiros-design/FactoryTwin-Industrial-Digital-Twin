
using System.ComponentModel.DataAnnotations;

namespace FactoryTwin.API.DTOs.Producao
{
    public class EstacaoDTO
    {
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string Nome { get; set; } = string.Empty;

        [StringLength(300)]
        public string? Descricao { get; set; }

        [Required]
        public int LinhaProducaoId { get; set; }

        public bool Ativa { get; set; }
    }
}
