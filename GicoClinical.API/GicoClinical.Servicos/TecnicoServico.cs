using GicoClinical.Aplicacao.DTOs;
using GicoClinical.Dominio.Entidades;
using GicoClinical.Dominio.Enumeradores;
using GicoClinical.Dominio.Interfaces;

namespace GicoClinical.Servicos;

public class TecnicoServico
{
    private readonly ITecnicoRepositorio _tecnicoRepositorio;
    private readonly IUsuarioRepositorio _usuarioRepositorio;

    public TecnicoServico(
        ITecnicoRepositorio tecnicoRepositorio,
        IUsuarioRepositorio usuarioRepositorio)
    {
        _tecnicoRepositorio = tecnicoRepositorio;
        _usuarioRepositorio = usuarioRepositorio;
    }

    public async Task<List<TecnicoRespostaDto>> ObterTodosAsync()
    {
        var tecnicos = await _tecnicoRepositorio.ObterTodosAsync();
        return tecnicos.Select(t => new TecnicoRespostaDto
        {
            Id = t.Id,
            UsuarioId = t.UsuarioId,
            Nome = t.Usuario.Nome,
            Email = t.Usuario.Email,
            Ativo = t.Usuario.Ativo,
            DataCadastro = t.Usuario.DataCadastro
        }).ToList();
    }

    public async Task<TecnicoRespostaDto?> ObterPorIdAsync(int id)
    {
        var tecnico = await _tecnicoRepositorio.ObterPorIdAsync(id);
        if (tecnico == null) return null;

        return new TecnicoRespostaDto
        {
            Id = tecnico.Id,
            UsuarioId = tecnico.UsuarioId,
            Nome = tecnico.Usuario.Nome,
            Email = tecnico.Usuario.Email,
            Ativo = tecnico.Usuario.Ativo,
            DataCadastro = tecnico.Usuario.DataCadastro
        };
    }

    public async Task<TecnicoRespostaDto> CriarAsync(CriarTecnicoDto dto)
    {
        var usuario = new Usuario
        {
            Nome = dto.Nome,
            Email = dto.Email,
            SenhaHash = dto.Senha,
            Perfil = PerfilUsuario.TecnicoEnfermagem,
            Ativo = dto.Ativo,
            DataCadastro = DateTime.UtcNow
        };

        await _usuarioRepositorio.AdicionarAsync(usuario);

        var tecnico = new TecnicoEnfermagem
        {
            UsuarioId = usuario.Id
        };

        await _tecnicoRepositorio.AdicionarAsync(tecnico);

        return new TecnicoRespostaDto
        {
            Id = tecnico.Id,
            UsuarioId = usuario.Id,
            Nome = usuario.Nome,
            Email = usuario.Email,
            Ativo = usuario.Ativo,
            DataCadastro = usuario.DataCadastro
        };
    }

    public async Task<bool> AtualizarAsync(int id, AtualizarTecnicoDto dto)
    {
        var tecnico = await _tecnicoRepositorio.ObterPorIdAsync(id);
        if (tecnico == null) return false;

        tecnico.Usuario.Nome = dto.Nome;
        tecnico.Usuario.Email = dto.Email;
        tecnico.Usuario.Ativo = dto.Ativo;

        await _usuarioRepositorio.AtualizarAsync(tecnico.Usuario);
        return true;
    }

    public async Task<bool> RemoverAsync(int id)
    {
        var tecnico = await _tecnicoRepositorio.ObterPorIdAsync(id);
        if (tecnico == null) return false;

        await _tecnicoRepositorio.RemoverAsync(tecnico);
        return true;
    }
}