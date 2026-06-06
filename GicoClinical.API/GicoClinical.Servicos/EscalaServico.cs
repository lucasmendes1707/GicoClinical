using GicoClinical.Aplicacao.DTOs;
using GicoClinical.Dominio.Entidades;
using GicoClinical.Dominio.Enumeradores;
using GicoClinical.Dominio.Interfaces;

namespace GicoClinical.Servicos;

public class EscalaServico
{
    private readonly IEscalaRepositorio _escalaRepositorio;
    private readonly IPacienteRepositorio _pacienteRepositorio;

    public EscalaServico(
        IEscalaRepositorio escalaRepositorio,
        IPacienteRepositorio pacienteRepositorio)
    {
        _escalaRepositorio = escalaRepositorio;
        _pacienteRepositorio = pacienteRepositorio;
    }

    public async Task<List<EscalaRespostaDto>> ObterPorDataAsync(DateTime data)
    {
        var escalas = await _escalaRepositorio.ObterPorDataAsync(data);
        return escalas.Select(MapearParaDto).ToList();
    }

    public async Task<List<EscalaRespostaDto>> ObterPorTecnicoAsync(int tecnicoId)
    {
        var escalas = await _escalaRepositorio.ObterPorTecnicoAsync(tecnicoId);
        return escalas.Select(MapearParaDto).ToList();
    }

    public async Task<EscalaRespostaDto?> ObterPorIdAsync(int id)
    {
        var escala = await _escalaRepositorio.ObterPorIdAsync(id);
        if (escala == null) return null;
        return MapearParaDto(escala);
    }

    public async Task<EscalaRespostaDto> CriarAsync(CriarEscalaDto dto)
    {
        var escala = new Escala
        {
            TecnicoEnfermagemId = dto.TecnicoEnfermagemId,
            Bloco = (Bloco)dto.Bloco,
            Data = dto.Data,
            DataCriacao = DateTime.UtcNow
        };

        await _escalaRepositorio.AdicionarAsync(escala);

        foreach (var p in dto.Pacientes)
        {
            var paciente = new Paciente
            {
                Nome = p.Nome,
                Quarto = p.Quarto,
                Condicao = p.Condicao
            };

            await _pacienteRepositorio.AdicionarAsync(paciente);

            escala.EscalasPacientes.Add(new EscalaPaciente
            {
                EscalaId = escala.Id,
                PacienteId = paciente.Id
            });
        }

        await _escalaRepositorio.AtualizarAsync(escala);

        var escalaCompleta = await _escalaRepositorio.ObterPorIdAsync(escala.Id);
        return MapearParaDto(escalaCompleta!);
    }

    public async Task<bool> RemoverAsync(int id)
    {
        var escala = await _escalaRepositorio.ObterPorIdAsync(id);
        if (escala == null) return false;

        await _escalaRepositorio.RemoverAsync(escala);
        return true;
    }

    private EscalaRespostaDto MapearParaDto(Escala escala) => new()
    {
        Id = escala.Id,
        TecnicoEnfermagemId = escala.TecnicoEnfermagemId,
        NomeTecnico = escala.TecnicoEnfermagem?.Usuario?.Nome ?? string.Empty,
        Bloco = escala.Bloco.ToString(),
        Data = escala.Data,
        Pacientes = escala.EscalasPacientes.Select(ep => new PacienteRespostaDto
        {
            Id = ep.Paciente.Id,
            Nome = ep.Paciente.Nome,
            Quarto = ep.Paciente.Quarto,
            Condicao = ep.Paciente.Condicao
        }).ToList()
    };
}