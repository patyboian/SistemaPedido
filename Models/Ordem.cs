using System.ComponentModel.DataAnnotations;
using System;
using System.Collections.Generic;

namespace SistemaPedidos.Models
{
    public class Ordem
    {
        public int Id { get; set; }
        public DateTime Criacao { get; set; } = DateTime.UtcNow;
        public string Status { get; set; } = "Criado";

        [Required, MinLength(1)]
        public List<OrdemItem> Items { get; set; } = new();
    }
}