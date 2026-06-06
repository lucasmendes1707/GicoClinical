namespace GicoClinical.Dominio.Entidades;

public class TecnicoEnfermagem
{
    public int Id { get; set; }
    public int UsuarioId { get; set; }
    
    public Usuario Usuario { get; set; } = null!;
    public ICollection<Escala> Escalas { get; set; } = new List<Escala>();
    public ICollection<Observacao> Observacoes { get; set; } = new List<Observacao>();
}