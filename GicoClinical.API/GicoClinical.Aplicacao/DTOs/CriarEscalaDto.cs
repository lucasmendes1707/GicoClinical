namespace GicoClinical.Aplicacao.DTOs;

public class CriarEscalaDto
{
    public int TecnicoEnfermagemId { get; set; }
    public int Bloco { get; set; }
    public DateTime Data { get; set; }
    public List<CriarPacienteDto> Pacientes { get; set; } = new();
}