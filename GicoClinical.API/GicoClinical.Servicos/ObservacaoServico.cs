using GicoClinical.Aplicacao.DTOs;
using GicoClinical.Dominio.Entidades;
using GicoClinical.Dominio.Enumeradores;
using GicoClinical.Dominio.Interfaces;

namespace GicoClinical.Servicos;

public class ObservacaoServico
{
    private readonly IObservacaoRepositorio _observacaoRepositorio;

    public ObservacaoServico(IObservacaoRepositorio observacaoRepositorio)
    {
        _observacaoRepositorio = observacaoRepositorio;
    }

    public async Task<List<ObservacaoRespostaDto>> ObterTodasAsync()
    {
        var observacoes = await _observacaoRepositorio.ObterTodasAsync();
        return observacoes.Select(MapearParaDto).ToList();
    }

    public async Task<List<ObservacaoRespostaDto>> ObterPorTecnicoAsync(int tecnicoId)
    {
        var observacoes = await _observacaoRepositorio.ObterPorTecnicoAsync(tecnicoId);
        return observacoes.Select(MapearParaDto).ToList();
    }

    public async Task<ObservacaoRespostaDto?> ObterPorIdAsync(int id)
    {
        var observacao = await _observacaoRepositorio.ObterPorIdAsync(id);
        if (observacao == null) return null;
        return MapearParaDto(observacao);
    }

    public async Task<ObservacaoRespostaDto> CriarAsync(CriarObservacaoDto dto)
    {
        var observacao = new Observacao
        {
            TecnicoEnfermagemId = dto.TecnicoEnfermagemId,
            PacienteId = dto.PacienteId,
            Conteudo = dto.Conteudo,
            Prioridade = (Prioridade)dto.Prioridade,
            DataHora = DateTime.UtcNow
        };

        await _observacaoRepositorio.AdicionarAsync(observacao);

        var observacaoCompleta = await _observacaoRepositorio.ObterPorIdAsync(observacao.Id);
        return MapearParaDto(observacaoCompleta!);
    }

    public async Task<bool> AtualizarAsync(int id, AtualizarObservacaoDto dto)
    {
        var observacao = await _observacaoRepositorio.ObterPorIdAsync(id);
        if (observacao == null) return false;

        observacao.Conteudo = dto.Conteudo;
        observacao.Prioridade = (Prioridade)dto.Prioridade;

        await _observacaoRepositorio.AtualizarAsync(observacao);
        return true;
    }

    public async Task<bool> RemoverAsync(int id)
    {
        var observacao = await _observacaoRepositorio.ObterPorIdAsync(id);
        if (observacao == null) return false;

        await _observacaoRepositorio.RemoverAsync(observacao);
        return true;
    }

    private ObservacaoRespostaDto MapearParaDto(Observacao observacao) => new()
    {
        Id = observacao.Id,
        TecnicoEnfermagemId = observacao.TecnicoEnfermagemId,
        NomeTecnico = observacao.TecnicoEnfermagem?.Usuario?.Nome ?? string.Empty,
        PacienteId = observacao.PacienteId,
        NomePaciente = observacao.Paciente?.Nome ?? string.Empty,
        Quarto = observacao.Paciente?.Quarto ?? string.Empty,
        Conteudo = observacao.Conteudo,
        Prioridade = observacao.Prioridade.ToString(),
        DataHora = observacao.DataHora
    };
}