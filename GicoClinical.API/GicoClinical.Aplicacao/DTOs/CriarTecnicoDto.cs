namespace GicoClinical.Aplicacao.DTOs;

public class CriarTecnicoDto
{
    public string Nome { get; set; } 
    public string Email { get; set; }
    public string Senha { get; set; } 
    public bool Ativo { get; set; } = true;
}