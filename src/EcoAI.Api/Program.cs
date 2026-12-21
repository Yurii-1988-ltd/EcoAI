
using EcoAI.Analysis.Infrastructure;
using EcoAI.Api.Common;
using EcoAI.Api.Extensions;
using EcoAI.Knowledge.Infrastructure;
using EcoAI.Agent.Infrastructure;

public partial class Program
{
    private static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);
        builder.AddServiceDefaults();

        builder.Services.AddControllers();
        builder.Services.AddOpenApi();

        builder.Services.AddKnowledgeModule(builder.Configuration);

        // Analysis
        builder.Services.AddAnalysisModule(builder.Configuration);

        // Agent
        builder.Services.AddAgentModule(builder.Configuration);
        builder.Services.AddSwaggerDocumentation();
        builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
        builder.Services.AddProblemDetails();
        var app = builder.Build();


        if (app.Environment.IsDevelopment())
        {
            app.MapOpenApi();
        }
        app.UseExceptionHandler();
        app.UseSwaggerDocumentation();
        app.UseHttpsRedirection();
        app.UseAuthorization();

        app.MapControllers();
        app.MapDefaultEndpoints();

        app.Run();
    }
}