using GicoClinical.Aplicacao.DTOs;
using GicoClinical.Servicos;
using Microsoft.AspNetCore.Mvc;

namespace GicoClinical.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class EscalaController : ControllerBase
{
    private readonly EscalaServico _escalaServico;

    public EscalaController(EscalaServico escalaServico)
    {
        _escalaServico = escalaServico;
    }

    [HttpGet("por-data")]
    public async Task<IActionResult> ObterPorData([FromQuery] DateTime data)
    {
        var escalas = await _escalaServico.ObterPorDataAsync(data);
        return Ok(escalas);
    }

    [HttpGet("por-tecnico/{tecnicoId}")]
    public async Task<IActionResult> ObterPorTecnico(int tecnicoId)
    {
        var escalas = await _escalaServico.ObterPorTecnicoAsync(tecnicoId);
        return Ok(escalas);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> ObterPorId(int id)
    {
        var escala = await _escalaServico.ObterPorIdAsync(id);
        if (escala == null) return NotFound();
        return Ok(escala);
    }

    [HttpPost]
    public async Task<IActionResult> Criar([FromBody] CriarEscalaDto dto)
    {
        var escala = await _escalaServico.CriarAsync(dto);
        return CreatedAtAction(nameof(ObterPorId), new { id = escala.Id }, escala);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Remover(int id)
    {
        var resultado = await _escalaServico.RemoverAsync(id);
        if (!resultado) return NotFound();
        return NoContent();
    }
}