using GicoClinical.Dominio.Entidades;
using GicoClinical.Dominio.Interfaces;
using GicoClinical.Repositorio.Contexto;
using Microsoft.EntityFrameworkCore;
using Dapper;
using Microsoft.Data.SqlClient;

namespace GicoClinical.Repositorio.Repositorios;

public class TecnicoRepositorio : ITecnicoRepositorio
{
    private readonly AppDbContext _context;
    private readonly string _connectionString;

    public TecnicoRepositorio(AppDbContext context)
    {
        _context = context;
        _connectionString = context.Database.GetConnectionString()!;
    }

    public async Task<List<TecnicoEnfermagem>> ObterTodosAsync()
    {
        using var connection = new SqlConnection(_connectionString);
        var sql = @"SELECT t.Id, t.UsuarioId,
                           u.Id, u.Nome, u.Email, u.SenhaHash, u.Perfil, u.Ativo, u.DataCadastro
                    FROM TecnicosEnfermagem t
                    INNER JOIN Usuarios u ON t.UsuarioId = u.Id";

        var tecnicos = await connection.QueryAsync<TecnicoEnfermagem, Usuario, TecnicoEnfermagem>(
            sql,
            (tecnico, usuario) =>
            {
                tecnico.Usuario = usuario;
                return tecnico;
            },
            splitOn: "Id"
        );

        return tecnicos.ToList();
    }

    public async Task<TecnicoEnfermagem?> ObterPorIdAsync(int id)
    {
        using var connection = new SqlConnection(_connectionString);
        var sql = @"SELECT t.Id, t.UsuarioId,
                           u.Id, u.Nome, u.Email, u.SenhaHash, u.Perfil, u.Ativo, u.DataCadastro
                    FROM TecnicosEnfermagem t
                    INNER JOIN Usuarios u ON t.UsuarioId = u.Id
                    WHERE t.Id = @Id";

        var resultado = await connection.QueryAsync<TecnicoEnfermagem, Usuario, TecnicoEnfermagem>(
            sql,
            (tecnico, usuario) =>
            {
                tecnico.Usuario = usuario;
                return tecnico;
            },
            new { Id = id },
            splitOn: "Id"
        );

        return resultado.FirstOrDefault();
    }

    public async Task<TecnicoEnfermagem?> ObterPorUsuarioIdAsync(int usuarioId)
    {
        using var connection = new SqlConnection(_connectionString);
        var sql = @"SELECT t.Id, t.UsuarioId,
                           u.Id, u.Nome, u.Email, u.SenhaHash, u.Perfil, u.Ativo, u.DataCadastro
                    FROM TecnicosEnfermagem t
                    INNER JOIN Usuarios u ON t.UsuarioId = u.Id
                    WHERE t.UsuarioId = @UsuarioId";

        var resultado = await connection.QueryAsync<TecnicoEnfermagem, Usuario, TecnicoEnfermagem>(
            sql,
            (tecnico, usuario) =>
            {
                tecnico.Usuario = usuario;
                return tecnico;
            },
            new { UsuarioId = usuarioId },
            splitOn: "Id"
        );

        return resultado.FirstOrDefault();
    }

    public async Task AdicionarAsync(TecnicoEnfermagem tecnico)
    {
        await _context.TecnicosEnfermagem.AddAsync(tecnico);
        await _context.SaveChangesAsync();
    }

    public async Task AtualizarAsync(TecnicoEnfermagem tecnico)
    {
        _context.TecnicosEnfermagem.Update(tecnico);
        await _context.SaveChangesAsync();
    }

    public async Task RemoverAsync(TecnicoEnfermagem tecnico)
    {
        var observacoes = _context.Observacoes
            .Where(o => o.TecnicoEnfermagemId == tecnico.Id);
        _context.Observacoes.RemoveRange(observacoes);

        var escalaIds = _context.Escalas
            .Where(e => e.TecnicoEnfermagemId == tecnico.Id)
            .Select(e => e.Id);
        var escalasPacientes = _context.EscalasPacientes
            .Where(ep => escalaIds.Contains(ep.EscalaId));
        _context.EscalasPacientes.RemoveRange(escalasPacientes);

        var escalas = _context.Escalas
            .Where(e => e.TecnicoEnfermagemId == tecnico.Id);
        _context.Escalas.RemoveRange(escalas);

        _context.TecnicosEnfermagem.Remove(tecnico);
        _context.Usuarios.Remove(tecnico.Usuario);

        await _context.SaveChangesAsync();
    }
}