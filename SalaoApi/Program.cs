using Microsoft.EntityFrameworkCore;
using SalaoApi.Data;

var builder = WebApplication.CreateBuilder(args);

// 1. Configura o Banco de Dados
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// 2. Adiciona suporte para Controllers (Onde fica a lógica do Salão)
builder.Services.AddControllers();

// 3. Configura o Swagger (Documentação da API)
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// 4. Ativa o Swagger se estiver em modo de desenvolvimento
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthorization();

// 5. Mapeia suas rotas (Isso faz o AgendamentosController funcionar)
app.MapControllers();

app.Run();