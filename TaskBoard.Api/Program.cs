using Microsoft.OpenApi.Models;
using TaskBoard.Core.Repositories;
using TaskBoard.Infrastructure.Repositories;

var builder = WebApplication.CreateBuilder(args);

// Add services
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
  c.SwaggerDoc("v1", new OpenApiInfo { Title = "TaskBoard API", Version = "v1" });
});

// Choose repository implementation
// By default use InMemory for quick local run. If AZURE_STORAGE_CONNECTION_STRING env var exists, use AzureTableTaskRepository.
var azureConn = builder.Configuration["AZURE_STORAGE_CONNECTION_STRING"];
if (!string.IsNullOrEmpty(azureConn))
{
  builder.Services.AddSingleton<ITaskRepository>(_ => new AzureTableTaskRepository(azureConn));
}
else
{
  builder.Services.AddSingleton<ITaskRepository, InMemoryTaskRepository>();
  builder.Services.AddSingleton<InMemoryTaskBoardRepository>();
}

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
  app.UseDeveloperExceptionPage();
  app.UseSwagger();
  app.UseSwaggerUI(c => c.SwaggerEndpoint("/swagger/v1/swagger.json", "TaskBoard API v1"));
}

app.UseRouting();
app.UseAuthorization();
app.MapControllers();

app.Run();
