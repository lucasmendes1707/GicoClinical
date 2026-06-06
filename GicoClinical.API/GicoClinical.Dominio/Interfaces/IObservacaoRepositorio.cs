using GicoClinical.Dominio.Entidades;

namespace GicoClinical.Dominio.Interfaces;

public interface IObservacaoRepositorio
{
    Task<List<Observacao>> ObterTodasAsync();
    Task<List<Observacao>> ObterPorTecnicoAsync(int tecnicoId);
    Task<Observacao?> ObterPorIdAsync(int id);
    Task AdicionarAsync(Observacao observacao);
    Task AtualizarAsync(Observacao observacao);
    Task RemoverAsync(Observacao observacao);
}