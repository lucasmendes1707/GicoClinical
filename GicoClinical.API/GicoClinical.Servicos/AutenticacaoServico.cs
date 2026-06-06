using GicoClinical.Aplicacao.DTOs;
using GicoClinical.Dominio.Enumeradores;
using GicoClinical.Dominio.Interfaces;

namespace GicoClinical.Servicos;

public class AutenticacaoServico
{
    private readonly IUsuarioRepositorio _usuarioRepositorio;
    private readonly ITecnicoRepositorio _tecnicoRepositorio;

    public AutenticacaoServico(
        IUsuarioRepositorio usuarioRepositorio,
        ITecnicoRepositorio tecnicoRepositorio)
    {
        _usuarioRepositorio = usuarioRepositorio;
        _tecnicoRepositorio = tecnicoRepositorio;
    }

    public async Task<LoginRespostaDto?> LoginAsync(LoginDto dto)
    {
        var usuario = await _usuarioRepositorio.ObterPorEmailAsync(dto.Email);

        if (usuario == null || usuario.SenhaHash != dto.Senha)
            return null;

        if (!usuario.Ativo)
            return null;

        int? tecnicoId = null;
        if (usuario.Perfil == PerfilUsuario.TecnicoEnfermagem)
        {
            var tecnico = await _tecnicoRepositorio.ObterPorUsuarioIdAsync(usuario.Id);
            tecnicoId = tecnico?.Id;
        }

        return new LoginRespostaDto
        {
            UsuarioId = usuario.Id,
            Nome = usuario.Nome,
            Email = usuario.Email,
            Perfil = usuario.Perfil.ToString(),
            TecnicoId = tecnicoId
        };
    }
}