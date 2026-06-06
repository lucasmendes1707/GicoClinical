using GicoClinical.Dominio.Enumeradores;

namespace GicoClinical.Dominio.Entidades;

public class Usuario
{
    public int Id { get; set; }
    public string Nome { get; set; } 
    public string Email { get; set; } 
    public string SenhaHash { get; set; } 
    public PerfilUsuario Perfil { get; set; }
    public bool Ativo { get; set; } = true;
    public DateTime DataCadastro { get; set; } 

    public TecnicoEnfermagem? TecnicoEnfermagem { get; set; }
}