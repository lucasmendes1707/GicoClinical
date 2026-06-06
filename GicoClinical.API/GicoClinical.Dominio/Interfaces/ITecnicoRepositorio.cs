using GicoClinical.Dominio.Entidades;

namespace GicoClinical.Dominio.Interfaces;

public interface ITecnicoRepositorio
{
    Task<List<TecnicoEnfermagem>> ObterTodosAsync();
    Task<TecnicoEnfermagem?> ObterPorIdAsync(int id);
    Task<TecnicoEnfermagem?> ObterPorUsuarioIdAsync(int usuarioId);
    Task AdicionarAsync(TecnicoEnfermagem tecnico);
    Task AtualizarAsync(TecnicoEnfermagem tecnico);
    Task RemoverAsync(TecnicoEnfermagem tecnico);
}