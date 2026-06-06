namespace GicoClinical.Dominio.Entidades;

public class EscalaPaciente
{
    public int Id { get; set; }
    public int EscalaId { get; set; }
    public int PacienteId { get; set; }

    public Escala Escala { get; set; } = null!;
    public Paciente Paciente { get; set; } = null!;
}