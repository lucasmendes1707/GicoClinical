namespace GicoClinical.Aplicacao.DTOs;

public class LoginRespostaDto
{
    public int UsuarioId { get; set; }
    public string Nome { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Perfil { get; set; } = string.Empty;
    public int? TecnicoId { get; set; }
}