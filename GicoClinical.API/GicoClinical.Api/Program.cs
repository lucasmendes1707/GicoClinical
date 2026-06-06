using GicoClinical.Dominio.Interfaces;
using GicoClinical.Repositorio.Contexto;
using GicoClinical.Repositorio.Repositorios;
using GicoClinical.Servicos;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddScoped<IUsuarioRepositorio, UsuarioRepositorio>();
builder.Services.AddScoped<ITecnicoRepositorio, TecnicoRepositorio>();
builder.Services.AddScoped<IEscalaRepositorio, EscalaRepositorio>();
builder.Services.AddScoped<IObservacaoRepositorio, ObservacaoRepositorio>();
builder.Services.AddScoped<TecnicoServico>();
builder.Services.AddScoped<IPacienteRepositorio, PacienteRepositorio>();
builder.Services.AddScoped<EscalaServico>();
builder.Services.AddScoped<ObservacaoServico>();
builder.Services.AddHttpClient<BurnoutServico>();
builder.Services.AddScoped<BurnoutServico>();
builder.Services.AddHttpClient<BurnoutServico>();
builder.Services.AddScoped<BurnoutServico>();

builder.Services.AddScoped<AutenticacaoServico>();

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddCors(options =>
{
    options.AddPolicy("PermitirTudo", policy =>
        policy.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader());
});

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI();
app.UseCors("PermitirTudo");
app.UseAuthorization();
app.MapControllers();
app.Run();