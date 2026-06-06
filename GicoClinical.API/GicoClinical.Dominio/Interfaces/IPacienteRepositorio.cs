using GicoClinical.Dominio.Entidades;

namespace GicoClinical.Dominio.Interfaces;

public interface IPacienteRepositorio
{
    Task<Paciente?> ObterPorIdAsync(int id);
    Task AdicionarAsync(Paciente paciente);
}