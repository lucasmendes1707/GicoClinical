using GicoClinical.Dominio.Enumeradores;

namespace GicoClinical.Dominio.Entidades;

public class Escala
{
    public int Id { get; set; }
    public int TecnicoEnfermagemId { get; set; }
    public Bloco Bloco { get; set; }
    public DateTime Data { get; set; }
    public DateTime DataCriacao { get; set; }   

    public TecnicoEnfermagem TecnicoEnfermagem { get; set; } = null!;
    public ICollection<EscalaPaciente> EscalasPacientes { get; set; } = new List<EscalaPaciente>();
}