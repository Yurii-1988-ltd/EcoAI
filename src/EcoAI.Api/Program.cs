
using EcoAI.Agent.Application.Abstractions.Knowledge;
using EcoAI.Agent.Infrastructure;
using EcoAI.Analysis.Infrastructure;
using EcoAI.Api.Common;
using EcoAI.Api.Extensions;
using EcoAI.Api.Services;
using EcoAI.Knowledge.Infrastrucre.Extraction.Parsers;
using EcoAI.Knowledge.Infrastructure;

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
        builder.Services.AddScoped<IKnowledgeSearchService, KnowledgeSearchService>();
        builder.Services.AddScoped<EurLexOzoneParser>();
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