namespace GicoClinical.Aplicacao.DTOs;

public class TecnicoRespostaDto
{
    public int Id { get; set; }
    public int UsuarioId { get; set; }
    public string Nome { get; set; } 
    public string Email { get; set; }
    public bool Ativo { get; set; }
    public DateTime DataCadastro { get; set; }
}