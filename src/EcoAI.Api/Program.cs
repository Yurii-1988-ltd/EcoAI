
using EcoAI.Knowledge.Infrastructure;
using EcoAI.Knowledge.Infrastrucre.Persistence;
using EcoAI.Analysis.Infrastructure;
using EcoAI.Api.Extensions;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddOpenApi();

builder.Services.AddKnowledgeModule(builder.Configuration);

// Analysis
builder.Services.AddAnalysisInfrastructure(builder.Configuration);
builder.Services.AddSwaggerDocumentation();

var app = builder.Build();

await using (var scope = app.Services.CreateAsyncScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<KnowledgeDbContext>();
    await dbContext.Database.MigrateAsync();
}

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}
app.UseSwaggerDocumentation();
app.UseHttpsRedirection();
app.UseAuthorization();

app.MapControllers();

app.Run();