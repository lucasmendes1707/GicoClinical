using GicoClinical.Dominio.Entidades;
using GicoClinical.Dominio.Interfaces;
using GicoClinical.Repositorio.Contexto;
using Microsoft.EntityFrameworkCore;
using Dapper;
using Microsoft.Data.SqlClient;

namespace GicoClinical.Repositorio.Repositorios;

public class UsuarioRepositorio : IUsuarioRepositorio
{
    private readonly AppDbContext _context;
    private readonly string _connectionString;

    public UsuarioRepositorio(AppDbContext context)
    {
        _context = context;
        _connectionString = context.Database.GetConnectionString()!;
    }

    public async Task<Usuario?> ObterPorEmailAsync(string email)
    {
        using var connection = new SqlConnection(_connectionString);
        var sql = @"SELECT Id, Nome, Email, SenhaHash, Perfil, Ativo, DataCadastro
                    FROM Usuarios
                    WHERE Email = @Email";
        return await connection.QueryFirstOrDefaultAsync<Usuario>(sql, new { Email = email });
    }

    public async Task<Usuario?> ObterPorIdAsync(int id)
    {
        using var connection = new SqlConnection(_connectionString);
        var sql = @"SELECT Id, Nome, Email, SenhaHash, Perfil, Ativo, DataCadastro
                    FROM Usuarios
                    WHERE Id = @Id";
        return await connection.QueryFirstOrDefaultAsync<Usuario>(sql, new { Id = id });
    }

    public async Task AdicionarAsync(Usuario usuario)
    {
        await _context.Usuarios.AddAsync(usuario);
        await _context.SaveChangesAsync();
    }

    public async Task AtualizarAsync(Usuario usuario)
    {
        _context.Usuarios.Update(usuario);
        await _context.SaveChangesAsync();
    }
}