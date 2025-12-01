using System.ComponentModel.DataAnnotations;

namespace SistemaPedidos.Models
{
    public class OrdemItem
    {
        public int Id { get; set; }

        [Required]
        public int IdOrdem { get; set; }

        [Required]
        public int ProdutoId { get; set; }

        [Range(1, int.MaxValue)]
        public int Quantidade { get; set; }
    }
}