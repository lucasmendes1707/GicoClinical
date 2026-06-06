using GicoClinical.Dominio.Entidades;
using GicoClinical.Dominio.Enumeradores;
using Microsoft.EntityFrameworkCore;

namespace GicoClinical.Repositorio.Contexto;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Usuario> Usuarios { get; set; }
    public DbSet<TecnicoEnfermagem> TecnicosEnfermagem { get; set; }
    public DbSet<Paciente> Pacientes { get; set; }
    public DbSet<Escala> Escalas { get; set; }
    public DbSet<EscalaPaciente> EscalasPacientes { get; set; }
    public DbSet<Observacao> Observacoes { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Usuario>(e =>
        {
            e.HasKey(x => x.Id);
            e.Property(x => x.Nome).HasMaxLength(150).IsRequired();
            e.Property(x => x.Email).HasMaxLength(200).IsRequired();
            e.HasIndex(x => x.Email).IsUnique();
            e.Property(x => x.SenhaHash).IsRequired();
            e.Property(x => x.Perfil).HasConversion<int>();
        });

        modelBuilder.Entity<TecnicoEnfermagem>(e =>
        {
            e.HasKey(x => x.Id);
            e.HasOne(x => x.Usuario)
             .WithOne(x => x.TecnicoEnfermagem)
             .HasForeignKey<TecnicoEnfermagem>(x => x.UsuarioId)
             .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<Paciente>(e =>
        {
            e.HasKey(x => x.Id);
            e.Property(x => x.Nome).HasMaxLength(150).IsRequired();
            e.Property(x => x.Quarto).HasMaxLength(20).IsRequired();
            e.Property(x => x.Condicao).HasMaxLength(200);
        });

        modelBuilder.Entity<Escala>(e =>
        {
            e.HasKey(x => x.Id);
            e.Property(x => x.Bloco).HasConversion<int>();
            e.HasOne(x => x.TecnicoEnfermagem)
             .WithMany(x => x.Escalas)
             .HasForeignKey(x => x.TecnicoEnfermagemId)
             .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<EscalaPaciente>(e =>
        {
            e.HasKey(x => x.Id);
            e.HasOne(x => x.Escala)
             .WithMany(x => x.EscalasPacientes)
             .HasForeignKey(x => x.EscalaId)
             .OnDelete(DeleteBehavior.Cascade);
            e.HasOne(x => x.Paciente)
             .WithMany(x => x.EscalasPacientes)
             .HasForeignKey(x => x.PacienteId)
             .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Observacao>(e =>
        {
            e.HasKey(x => x.Id);
            e.Property(x => x.Conteudo).HasMaxLength(2000).IsRequired();
            e.Property(x => x.Prioridade).HasConversion<int>();
            e.HasOne(x => x.TecnicoEnfermagem)
             .WithMany(x => x.Observacoes)
             .HasForeignKey(x => x.TecnicoEnfermagemId)
             .OnDelete(DeleteBehavior.Restrict);
            e.HasOne(x => x.Paciente)
             .WithMany(x => x.Observacoes)
             .HasForeignKey(x => x.PacienteId)
             .OnDelete(DeleteBehavior.Restrict);
        });
    }
}