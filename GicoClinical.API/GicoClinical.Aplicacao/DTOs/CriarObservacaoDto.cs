namespace GicoClinical.Aplicacao.DTOs;

public class CriarObservacaoDto
{
    public int TecnicoEnfermagemId { get; set; }
    public int PacienteId { get; set; }
    public string Conteudo { get; set; } 
    public int Prioridade { get; set; }
}
