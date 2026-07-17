using Microsoft.EntityFrameworkCore;
using ControleGastos.Api.Data;
using ControleGastos.Api.Services;

var builder = WebApplication.CreateBuilder(args);

// Registra o AppDbContext no container de injeção de dependência,
// configurado para usar SQLite com a string de conexão do appsettings.json.
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));

// Registra a camada de Services na injeção de dependência.
// "Scoped" significa que cada requisição HTTP recebe sua própria instância,
// mesmo tempo de vida do AppDbContext.
builder.Services.AddScoped<IPessoaService, PessoaService>();
builder.Services.AddScoped<ITransacaoService, TransacaoService>();
builder.Services.AddScoped<ITotaisService, TotaisService>();

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Habilita CORS para o front-end React (rodando em outra porta,
// geralmente localhost:5173 com Vite) conseguir chamar esta API.
builder.Services.AddCors(options =>
{
    options.AddPolicy("PermitirFrontend", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseCors("PermitirFrontend");
app.UseAuthorization();
app.MapControllers();

// Aplica automaticamente qualquer migration pendente ao iniciar a aplicação,
// criando o banco de dados (e as tabelas) na primeira execução, e atualizando
// o schema em execuções futuras caso novas migrations sejam adicionadas.
// Essa é a abordagem correta para produção — versionamos as mudanças de
// schema como código (na pasta Migrations), em vez de depender de
// EnsureCreated(), que não gera histórico de alterações no banco.
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.Migrate();
}

app.Run();