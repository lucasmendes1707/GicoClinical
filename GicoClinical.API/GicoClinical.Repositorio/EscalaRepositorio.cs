using GicoClinical.Dominio.Entidades;
using GicoClinical.Dominio.Interfaces;
using GicoClinical.Repositorio.Contexto;
using Microsoft.EntityFrameworkCore;
using Dapper;
using Microsoft.Data.SqlClient;

namespace GicoClinical.Repositorio.Repositorios;

public class EscalaRepositorio : IEscalaRepositorio
{
    private readonly AppDbContext _context;
    private readonly string _connectionString;

    public EscalaRepositorio(AppDbContext context)
    {
        _context = context;
        _connectionString = context.Database.GetConnectionString()!;
    }

    public async Task<List<Escala>> ObterPorDataAsync(DateTime data)
    {
        using var connection = new SqlConnection(_connectionString);
        var sql = @"SELECT e.Id, e.TecnicoEnfermagemId, e.Bloco, e.Data, e.DataCriacao,
                           t.Id, t.UsuarioId,
                           u.Id, u.Nome, u.Email, u.Perfil, u.Ativo, u.DataCadastro,
                           ep.Id, ep.EscalaId, ep.PacienteId,
                           p.Id, p.Nome, p.Quarto, p.Condicao
                    FROM Escalas e
                    INNER JOIN TecnicosEnfermagem t ON e.TecnicoEnfermagemId = t.Id
                    INNER JOIN Usuarios u ON t.UsuarioId = u.Id
                    LEFT JOIN EscalasPacientes ep ON ep.EscalaId = e.Id
                    LEFT JOIN Pacientes p ON ep.PacienteId = p.Id
                    WHERE CAST(e.Data AS DATE) = @Data";

        var escalasDict = new Dictionary<int, Escala>();

        await connection.QueryAsync<Escala, TecnicoEnfermagem, Usuario, EscalaPaciente, Paciente, Escala>(
            sql,
            (escala, tecnico, usuario, escalaPaciente, paciente) =>
            {
                if (!escalasDict.TryGetValue(escala.Id, out var escalaExistente))
                {
                    tecnico.Usuario = usuario;
                    escala.TecnicoEnfermagem = tecnico;
                    escala.EscalasPacientes = new List<EscalaPaciente>();
                    escalasDict[escala.Id] = escala;
                    escalaExistente = escala;
                }

                if (escalaPaciente != null && paciente != null)
                {
                    escalaPaciente.Paciente = paciente;
                    escalaExistente.EscalasPacientes.Add(escalaPaciente);
                }

                return escalaExistente;
            },
            new { Data = data.Date },
            splitOn: "Id,Id,Id,Id"
        );

        return escalasDict.Values.ToList();
    }

    public async Task<List<Escala>> ObterPorTecnicoAsync(int tecnicoId)
    {
        using var connection = new SqlConnection(_connectionString);
        var sql = @"SELECT e.Id, e.TecnicoEnfermagemId, e.Bloco, e.Data, e.DataCriacao,
                           t.Id, t.UsuarioId,
                           u.Id, u.Nome, u.Email, u.Perfil, u.Ativo, u.DataCadastro,
                           ep.Id, ep.EscalaId, ep.PacienteId,
                           p.Id, p.Nome, p.Quarto, p.Condicao
                    FROM Escalas e
                    INNER JOIN TecnicosEnfermagem t ON e.TecnicoEnfermagemId = t.Id
                    INNER JOIN Usuarios u ON t.UsuarioId = u.Id
                    LEFT JOIN EscalasPacientes ep ON ep.EscalaId = e.Id
                    LEFT JOIN Pacientes p ON ep.PacienteId = p.Id
                    WHERE e.TecnicoEnfermagemId = @TecnicoId";

        var escalasDict = new Dictionary<int, Escala>();

        await connection.QueryAsync<Escala, TecnicoEnfermagem, Usuario, EscalaPaciente, Paciente, Escala>(
            sql,
            (escala, tecnico, usuario, escalaPaciente, paciente) =>
            {
                if (!escalasDict.TryGetValue(escala.Id, out var escalaExistente))
                {
                    tecnico.Usuario = usuario;
                    escala.TecnicoEnfermagem = tecnico;
                    escala.EscalasPacientes = new List<EscalaPaciente>();
                    escalasDict[escala.Id] = escala;
                    escalaExistente = escala;
                }

                if (escalaPaciente != null && paciente != null)
                {
                    escalaPaciente.Paciente = paciente;
                    escalaExistente.EscalasPacientes.Add(escalaPaciente);
                }

                return escalaExistente;
            },
            new { TecnicoId = tecnicoId },
            splitOn: "Id,Id,Id,Id"
        );

        return escalasDict.Values.ToList();
    }

    public async Task<Escala?> ObterPorIdAsync(int id)
    {
        using var connection = new SqlConnection(_connectionString);
        var sql = @"SELECT e.Id, e.TecnicoEnfermagemId, e.Bloco, e.Data, e.DataCriacao,
                           t.Id, t.UsuarioId,
                           u.Id, u.Nome, u.Email, u.Perfil, u.Ativo, u.DataCadastro,
                           ep.Id, ep.EscalaId, ep.PacienteId,
                           p.Id, p.Nome, p.Quarto, p.Condicao
                    FROM Escalas e
                    INNER JOIN TecnicosEnfermagem t ON e.TecnicoEnfermagemId = t.Id
                    INNER JOIN Usuarios u ON t.UsuarioId = u.Id
                    LEFT JOIN EscalasPacientes ep ON ep.EscalaId = e.Id
                    LEFT JOIN Pacientes p ON ep.PacienteId = p.Id
                    WHERE e.Id = @Id";

        var escalasDict = new Dictionary<int, Escala>();

        await connection.QueryAsync<Escala, TecnicoEnfermagem, Usuario, EscalaPaciente, Paciente, Escala>(
            sql,
            (escala, tecnico, usuario, escalaPaciente, paciente) =>
            {
                if (!escalasDict.TryGetValue(escala.Id, out var escalaExistente))
                {
                    tecnico.Usuario = usuario;
                    escala.TecnicoEnfermagem = tecnico;
                    escala.EscalasPacientes = new List<EscalaPaciente>();
                    escalasDict[escala.Id] = escala;
                    escalaExistente = escala;
                }

                if (escalaPaciente != null && paciente != null)
                {
                    escalaPaciente.Paciente = paciente;
                    escalaExistente.EscalasPacientes.Add(escalaPaciente);
                }

                return escalaExistente;
            },
            new { Id = id },
            splitOn: "Id,Id,Id,Id"
        );

        return escalasDict.Values.FirstOrDefault();
    }

    public async Task<List<Escala>> ObterEscalasDuplicadasAsync(DateTime data)
    {
        var dataInicio = data.Date;
        var dataFim = data.Date.AddDays(1);

        using var connection = new SqlConnection(_connectionString);
        var sql = @"SELECT e.Id, e.TecnicoEnfermagemId, e.Bloco, e.Data, e.DataCriacao,
                           t.Id, t.UsuarioId,
                           u.Id, u.Nome, u.Email, u.Perfil, u.Ativo, u.DataCadastro
                    FROM Escalas e
                    INNER JOIN TecnicosEnfermagem t ON e.TecnicoEnfermagemId = t.Id
                    INNER JOIN Usuarios u ON t.UsuarioId = u.Id
                    WHERE e.Data >= @DataInicio AND e.Data < @DataFim
                    ORDER BY e.TecnicoEnfermagemId, e.Bloco";

        var resultado = await connection.QueryAsync<Escala, TecnicoEnfermagem, Usuario, Escala>(
            sql,
            (escala, tecnico, usuario) =>
            {
                tecnico.Usuario = usuario;
                escala.TecnicoEnfermagem = tecnico;
                return escala;
            },
            new { DataInicio = dataInicio, DataFim = dataFim },
            splitOn: "Id,Id"
        );

        return resultado.ToList();
    }

    public async Task<List<Escala>> ObterEscalasPorPeriodoAsync(DateTime dataInicio, DateTime dataFim)
    {
        using var connection = new SqlConnection(_connectionString);
        var sql = @"SELECT e.Id, e.TecnicoEnfermagemId, e.Bloco, e.Data, e.DataCriacao,
                           t.Id, t.UsuarioId,
                           u.Id, u.Nome, u.Email, u.Perfil, u.Ativo, u.DataCadastro
                    FROM Escalas e
                    INNER JOIN TecnicosEnfermagem t ON e.TecnicoEnfermagemId = t.Id
                    INNER JOIN Usuarios u ON t.UsuarioId = u.Id
                    WHERE e.Data >= @DataInicio AND e.Data < @DataFim
                    ORDER BY e.TecnicoEnfermagemId, e.Data";

        var resultado = await connection.QueryAsync<Escala, TecnicoEnfermagem, Usuario, Escala>(
            sql,
            (escala, tecnico, usuario) =>
            {
                tecnico.Usuario = usuario;
                escala.TecnicoEnfermagem = tecnico;
                return escala;
            },
            new { DataInicio = dataInicio, DataFim = dataFim },
            splitOn: "Id,Id"
        );

        return resultado.ToList();
    }

    public async Task AdicionarAsync(Escala escala)
    {
        await _context.Escalas.AddAsync(escala);
        await _context.SaveChangesAsync();
    }

    public async Task AtualizarAsync(Escala escala)
    {
        _context.Escalas.Update(escala);
        await _context.SaveChangesAsync();
    }

    public async Task RemoverAsync(Escala escala)
    {
        _context.Escalas.Remove(escala);
        await _context.SaveChangesAsync();
    }
}