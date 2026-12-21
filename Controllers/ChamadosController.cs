using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SistemaChamadosAPI.Data;
using SistemaChamadosAPI.Models;


namespace SistemaChamadosAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ChamadosController : ControllerBase
    {
        private readonly AppDbContext _appDbContext;

        public ChamadosController(AppDbContext appDbContext)
        {
            _appDbContext = appDbContext;
        }

        [HttpPost]
        public async Task<ActionResult> PostChamado([FromBody] Chamado chamado)
        {
            if(!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            _appDbContext.Chamados.Add(chamado);
            await _appDbContext.SaveChangesAsync();
            return Created("Personagem criado!",chamado);
        }
            
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Chamado>>> GetChamados()
        {
            
            var chamados = await _appDbContext.Chamados.ToListAsync();
            return Ok(chamados);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult> GetChamado(int id)
        {
            var existingChamado = await _appDbContext.Chamados.FindAsync(id);
            if (existingChamado == null)
            {
                return NotFound();
            }
            return Ok(existingChamado);
        }


        [HttpPut("{id}")]
        public async Task<ActionResult> UpdateChamado(int id, [FromBody] Chamado NewChamado)
        {
            var existingChamado = await _appDbContext.Chamados.FindAsync(id);
            if (existingChamado == null)
            {
                return NotFound();
            }
            
            _appDbContext.Entry(existingChamado).CurrentValues.SetValues(NewChamado);
            await _appDbContext.SaveChangesAsync();
            return StatusCode(201, existingChamado);
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult> DeleteChamado(int id)
        {
            var existingChamado = await _appDbContext.Chamados.FindAsync(id);
            if (existingChamado == null)
            {
                return NotFound();
            }

            _appDbContext.Chamados.Remove(existingChamado);
            await _appDbContext.SaveChangesAsync();
            return NoContent();
        }
    }
}