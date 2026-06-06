using GicoClinical.Aplicacao.DTOs;
using GicoClinical.Servicos;
using Microsoft.AspNetCore.Mvc;

namespace GicoClinical.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TecnicoController : ControllerBase
{
    private readonly TecnicoServico _tecnicoServico;

    public TecnicoController(TecnicoServico tecnicoServico)
    {
        _tecnicoServico = tecnicoServico;
    }

    [HttpGet]
    public async Task<IActionResult> ObterTodos()
    {
        var tecnicos = await _tecnicoServico.ObterTodosAsync();
        return Ok(tecnicos);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> ObterPorId(int id)
    {
        var tecnico = await _tecnicoServico.ObterPorIdAsync(id);
        if (tecnico == null) return NotFound();
        return Ok(tecnico);
    }

    [HttpPost]
    public async Task<IActionResult> Criar([FromBody] CriarTecnicoDto dto)
    {
        var tecnico = await _tecnicoServico.CriarAsync(dto);
        return CreatedAtAction(nameof(ObterPorId), new { id = tecnico.Id }, tecnico);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Atualizar(int id, [FromBody] AtualizarTecnicoDto dto)
    {
        var resultado = await _tecnicoServico.AtualizarAsync(id, dto);
        if (!resultado) return NotFound();
        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Remover(int id)
    {
        var resultado = await _tecnicoServico.RemoverAsync(id);
        if (!resultado) return NotFound();
        return NoContent();
    }
}