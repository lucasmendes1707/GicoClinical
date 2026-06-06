namespace GicoClinical.Aplicacao.DTOs;

public class ObservacaoRespostaDto
{
    public int Id { get; set; }
    public int TecnicoEnfermagemId { get; set; }
    public string NomeTecnico { get; set; } 
    public int PacienteId { get; set; }
    public string NomePaciente { get; set; } 
    public string Quarto { get; set; } 
    public string Conteudo { get; set; } 
    public string Prioridade { get; set; } 
    public DateTime DataHora { get; set; }
}