namespace GicoClinical.Dominio.Entidades;

public class Paciente
{
    public int Id { get; set; }
    public string Nome { get; set; } 
    public string Quarto { get; set; } 
    public string Condicao { get; set; } 

    public ICollection<EscalaPaciente> EscalasPacientes { get; set; } = new List<EscalaPaciente>();
    public ICollection<Observacao> Observacoes { get; set; } = new List<Observacao>();
}