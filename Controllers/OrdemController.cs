using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using SistemaPedidos.Data;
using SistemaPedidos.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;

namespace SistemaPedidos.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class OrdemController : ControllerBase
    {
        private readonly AppDbContext _db;
        public OrdemController(AppDbContext db) => _db = db;

        [HttpGet]
        public async Task<IActionResult> GetAll() => Ok(await _db.Ordem.Include(o => o.Items).ToListAsync());

        [HttpGet("{id}")]
        public async Task<IActionResult> Get(int id) => Ok(await _db.Ordem.Include(o => o.Items).FirstOrDefaultAsync(o => o.Id == id));

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] Ordem ordem)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);
            if (ordem.Items == null || ordem.Items.Count == 0) return BadRequest("O pedido deve conter pelo menos um item.");

            // Transactional check + update
            using var tx = await _db.Database.BeginTransactionAsync();
            try
            {
                // Validate stock for each item
                foreach (var item in ordem.Items)
                {
                    var produto = await _db.Produto.FirstOrDefaultAsync(p => p.Id == item.ProdutoId);
                    if (produto == null)
                        return BadRequest($"Produto {item.ProdutoId} não encontrado.");

                    if (produto.Estoque < item.Quantidade)
                        return BadRequest($"Produto {produto.Nome} tem apenas {produto.Estoque} unidades disponíveis.");
                }

                // Deduct stock
                foreach (var item in ordem.Items)
                {
                    var produto = await _db.Produto.FirstOrDefaultAsync(p => p.Id == item.ProdutoId);
                    produto.Estoque -= item.Quantidade;
                }

                ordem.Status = "Confirmado";
                _db.Ordem.Add(ordem);
                await _db.SaveChangesAsync();

                await tx.CommitAsync();

                return CreatedAtAction(nameof(Get), new { id = ordem.Id }, ordem);
            }
            catch (Exception ex)
            {
                await tx.RollbackAsync();
                return StatusCode(500, $"Erro ao criar pedido: {ex.Message}");
            }
        }
    }
}