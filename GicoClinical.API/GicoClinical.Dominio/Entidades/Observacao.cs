using GicoClinical.Dominio.Enumeradores;

namespace GicoClinical.Dominio.Entidades;

public class Observacao
{
    public int Id { get; set; }
    public int TecnicoEnfermagemId { get; set; }
    public int PacienteId { get; set; }
    public string Conteudo { get; set; } 
    public Prioridade Prioridade { get; set; }
    public DateTime DataHora { get; set; } 

    public TecnicoEnfermagem TecnicoEnfermagem { get; set; } = null!;
    public Paciente Paciente { get; set; } = null!;
}