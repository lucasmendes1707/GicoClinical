using GicoClinical.Aplicacao.DTOs;
using GicoClinical.Servicos;
using Microsoft.AspNetCore.Mvc;

namespace GicoClinical.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ObservacaoController : ControllerBase
{
    private readonly ObservacaoServico _observacaoServico;

    public ObservacaoController(ObservacaoServico observacaoServico)
    {
        _observacaoServico = observacaoServico;
    }

    [HttpGet]
    public async Task<IActionResult> ObterTodas()
    {
        var observacoes = await _observacaoServico.ObterTodasAsync();
        return Ok(observacoes);
    }

    [HttpGet("por-tecnico/{tecnicoId}")]
    public async Task<IActionResult> ObterPorTecnico(int tecnicoId)
    {
        var observacoes = await _observacaoServico.ObterPorTecnicoAsync(tecnicoId);
        return Ok(observacoes);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> ObterPorId(int id)
    {
        var observacao = await _observacaoServico.ObterPorIdAsync(id);
        if (observacao == null) return NotFound();
        return Ok(observacao);
    }

    [HttpPost]
    public async Task<IActionResult> Criar([FromBody] CriarObservacaoDto dto)
    {
        var observacao = await _observacaoServico.CriarAsync(dto);
        return CreatedAtAction(nameof(ObterPorId), new { id = observacao.Id }, observacao);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Atualizar(int id, [FromBody] AtualizarObservacaoDto dto)
    {
        var resultado = await _observacaoServico.AtualizarAsync(id, dto);
        if (!resultado) return NotFound();
        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Remover(int id)
    {
        var resultado = await _observacaoServico.RemoverAsync(id);
        if (!resultado) return NotFound();
        return NoContent();
    }
}