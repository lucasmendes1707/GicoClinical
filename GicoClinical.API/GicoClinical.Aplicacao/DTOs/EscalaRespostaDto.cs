namespace GicoClinical.Aplicacao.DTOs;

public class EscalaRespostaDto
{
    public int Id { get; set; }
    public int TecnicoEnfermagemId { get; set; }
    public string NomeTecnico { get; set; } 
    public string Bloco { get; set; } 
    public DateTime Data { get; set; }
    public List<PacienteRespostaDto> Pacientes { get; set; } = new();
}