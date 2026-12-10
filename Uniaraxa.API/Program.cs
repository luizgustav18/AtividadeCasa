using Uniaraxa.Domain.Interfaces;
using Uniaraxa.Infra.Repositories;
using Uniaraxa.Service.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddControllers();


builder.Services.AddSingleton<ILivrosRepository, LivrosRepository>();
builder.Services.AddScoped<LivrosService>();

// ALUNO: registrar interfaces e implementações de repositórios e serviços aqui.

var app = builder.Build();
app.UseSwagger();
app.UseSwaggerUI();
app.MapControllers();
app.Run();
