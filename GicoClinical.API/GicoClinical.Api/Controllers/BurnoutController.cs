using GicoClinical.Aplicacao.DTOs;
using GicoClinical.Servicos;
using Microsoft.AspNetCore.Mvc;

namespace GicoClinical.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class BurnoutController : ControllerBase
{
    private readonly BurnoutServico _burnoutServico;

    public BurnoutController(BurnoutServico burnoutServico)
    {
        _burnoutServico = burnoutServico;
    }

    [HttpPost]
    public async Task<IActionResult> EnviarMensagem([FromBody] MensagemBurnoutDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Mensagem))
            return BadRequest(new { mensagem = "A mensagem não pode ser vazia." });

        var resposta = await _burnoutServico.EnviarMensagemAsync(dto);
        return Ok(resposta);
    }
}