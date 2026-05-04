using Microsoft.EntityFrameworkCore;
using ValeAtivos324210793.Data;

var builder = WebApplication.CreateBuilder(args);

// Adicionar serviços ao contêiner
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Adicionar o DbContext (deve estar ANTES de builder.Build())
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite("Data Source=ValeAtivos324210793.db"));

var app = builder.Build();

// Configurar o pipeline de requisições HTTP
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}
else
{
    app.UseHttpsRedirection();
}

app.UseAuthorization();
app.MapControllers();

app.Run();