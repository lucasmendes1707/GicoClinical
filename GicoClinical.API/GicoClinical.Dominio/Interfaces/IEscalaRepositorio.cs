using GicoClinical.Dominio.Entidades;

namespace GicoClinical.Dominio.Interfaces;

public interface IEscalaRepositorio
{
    Task<List<Escala>> ObterPorDataAsync(DateTime data);
    Task<List<Escala>> ObterPorTecnicoAsync(int tecnicoId);
    Task<Escala?> ObterPorIdAsync(int id);
    Task AdicionarAsync(Escala escala);
    Task AtualizarAsync(Escala escala);
    Task RemoverAsync(Escala escala);
    Task<List<Escala>> ObterEscalasDuplicadasAsync(DateTime data);
    Task<List<Escala>> ObterEscalasPorPeriodoAsync(DateTime dataInicio, DateTime dataFim);
}