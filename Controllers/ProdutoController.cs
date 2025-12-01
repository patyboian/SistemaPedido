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
    public class ProdutoController : ControllerBase
    {
        private readonly AppDbContext _db;
        public ProdutoController(AppDbContext db) => _db = db;

        [HttpGet]
        public async Task<IActionResult> GetAll() => Ok(await _db.Produto.ToListAsync());

        [HttpGet("{id}")]
        public async Task<IActionResult> Get(int id)
        {
            var p = await _db.Produto.FindAsync(id);
            if (p == null) return NotFound();
            return Ok(p);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] Produto produto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            _db.Produto.Add(produto);
            await _db.SaveChangesAsync();
            return CreatedAtAction(nameof(Get), new { id = produto.Id }, produto);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] Produto updated)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var p = await _db.Produto.FindAsync(id);
            if (p == null) return NotFound();

            p.Nome = updated.Nome;
            p.Descricao = updated.Descricao;
            p.Preco = updated.Preco;
            p.Estoque = updated.Estoque;

            await _db.SaveChangesAsync();
            return NoContent();
        }

        [HttpPut("{id}/estoque")]
        public async Task<IActionResult> UpdateStock(int id, [FromBody] int newStock)
        {
            var p = await _db.Produto.FindAsync(id);
            if (p == null) return NotFound();
            p.Estoque = newStock;
            await _db.SaveChangesAsync();
            return NoContent();
        }
    }
}