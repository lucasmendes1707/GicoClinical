using GicoClinical.Dominio.Entidades;
using GicoClinical.Dominio.Interfaces;
using GicoClinical.Repositorio.Contexto;
using Microsoft.EntityFrameworkCore;
using Dapper;
using Microsoft.Data.SqlClient;

namespace GicoClinical.Repositorio.Repositorios;

public class ObservacaoRepositorio : IObservacaoRepositorio
{
    private readonly AppDbContext _context;
    private readonly string _connectionString;

    public ObservacaoRepositorio(AppDbContext context)
    {
        _context = context;
        _connectionString = context.Database.GetConnectionString()!;
    }

    public async Task<List<Observacao>> ObterTodasAsync()
    {
        using var connection = new SqlConnection(_connectionString);
        var sql = @"SELECT o.Id, o.TecnicoEnfermagemId, o.PacienteId, o.Conteudo, o.Prioridade, o.DataHora,
                           t.Id, t.UsuarioId,
                           u.Id, u.Nome, u.Email, u.Perfil, u.Ativo, u.DataCadastro,
                           p.Id, p.Nome, p.Quarto, p.Condicao
                    FROM Observacoes o
                    INNER JOIN TecnicosEnfermagem t ON o.TecnicoEnfermagemId = t.Id
                    INNER JOIN Usuarios u ON t.UsuarioId = u.Id
                    INNER JOIN Pacientes p ON o.PacienteId = p.Id
                    ORDER BY o.DataHora DESC";

        var resultado = await connection.QueryAsync<Observacao, TecnicoEnfermagem, Usuario, Paciente, Observacao>(
            sql,
            (observacao, tecnico, usuario, paciente) =>
            {
                tecnico.Usuario = usuario;
                observacao.TecnicoEnfermagem = tecnico;
                observacao.Paciente = paciente;
                return observacao;
            },
            splitOn: "Id,Id,Id"
        );

        return resultado.ToList();
    }

    public async Task<List<Observacao>> ObterPorTecnicoAsync(int tecnicoId)
    {
        using var connection = new SqlConnection(_connectionString);
        var sql = @"SELECT o.Id, o.TecnicoEnfermagemId, o.PacienteId, o.Conteudo, o.Prioridade, o.DataHora,
                           t.Id, t.UsuarioId,
                           u.Id, u.Nome, u.Email, u.Perfil, u.Ativo, u.DataCadastro,
                           p.Id, p.Nome, p.Quarto, p.Condicao
                    FROM Observacoes o
                    INNER JOIN TecnicosEnfermagem t ON o.TecnicoEnfermagemId = t.Id
                    INNER JOIN Usuarios u ON t.UsuarioId = u.Id
                    INNER JOIN Pacientes p ON o.PacienteId = p.Id
                    WHERE o.TecnicoEnfermagemId = @TecnicoId
                    ORDER BY o.DataHora DESC";

        var resultado = await connection.QueryAsync<Observacao, TecnicoEnfermagem, Usuario, Paciente, Observacao>(
            sql,
            (observacao, tecnico, usuario, paciente) =>
            {
                tecnico.Usuario = usuario;
                observacao.TecnicoEnfermagem = tecnico;
                observacao.Paciente = paciente;
                return observacao;
            },
            new { TecnicoId = tecnicoId },
            splitOn: "Id,Id,Id"
        );

        return resultado.ToList();
    }

    public async Task<Observacao?> ObterPorIdAsync(int id)
    {
        using var connection = new SqlConnection(_connectionString);
        var sql = @"SELECT o.Id, o.TecnicoEnfermagemId, o.PacienteId, o.Conteudo, o.Prioridade, o.DataHora,
                           t.Id, t.UsuarioId,
                           u.Id, u.Nome, u.Email, u.Perfil, u.Ativo, u.DataCadastro,
                           p.Id, p.Nome, p.Quarto, p.Condicao
                    FROM Observacoes o
                    INNER JOIN TecnicosEnfermagem t ON o.TecnicoEnfermagemId = t.Id
                    INNER JOIN Usuarios u ON t.UsuarioId = u.Id
                    INNER JOIN Pacientes p ON o.PacienteId = p.Id
                    WHERE o.Id = @Id";

        var resultado = await connection.QueryAsync<Observacao, TecnicoEnfermagem, Usuario, Paciente, Observacao>(
            sql,
            (observacao, tecnico, usuario, paciente) =>
            {
                tecnico.Usuario = usuario;
                observacao.TecnicoEnfermagem = tecnico;
                observacao.Paciente = paciente;
                return observacao;
            },
            new { Id = id },
            splitOn: "Id,Id,Id"
        );

        return resultado.FirstOrDefault();
    }

    public async Task AdicionarAsync(Observacao observacao)
    {
        await _context.Observacoes.AddAsync(observacao);
        await _context.SaveChangesAsync();
    }

    public async Task AtualizarAsync(Observacao observacao)
    {
        _context.Observacoes.Update(observacao);
        await _context.SaveChangesAsync();
    }

    public async Task RemoverAsync(Observacao observacao)
    {
        _context.Observacoes.Remove(observacao);
        await _context.SaveChangesAsync();
    }
}