using GicoClinical.Dominio.Entidades;
using GicoClinical.Dominio.Interfaces;
using GicoClinical.Repositorio.Contexto;
using Microsoft.EntityFrameworkCore;

namespace GicoClinical.Repositorio.Repositorios;

public class PacienteRepositorio : IPacienteRepositorio
{
    private readonly AppDbContext _context;

    public PacienteRepositorio(AppDbContext context)
    {
        _context = context;
    }

    public async Task<Paciente?> ObterPorIdAsync(int id)
        => await _context.Pacientes.FindAsync(id);

    public async Task AdicionarAsync(Paciente paciente)
    {
        await _context.Pacientes.AddAsync(paciente);
        await _context.SaveChangesAsync();
    }
}