using GicoClinical.Aplicacao.DTOs;
using GicoClinical.Servicos;
using Microsoft.AspNetCore.Mvc;

namespace GicoClinical.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AutenticacaoController : ControllerBase
{
    private readonly AutenticacaoServico _autenticacaoServico;

    public AutenticacaoController(AutenticacaoServico autenticacaoServico)
    {
        _autenticacaoServico = autenticacaoServico;
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginDto dto)
    {
        var resultado = await _autenticacaoServico.LoginAsync(dto);

        if (resultado == null)
            return Unauthorized(new { mensagem = "Email ou senha inválidos." });

        return Ok(resultado);
    }
}