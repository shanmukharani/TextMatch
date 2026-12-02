using TextMatch.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddOpenApi();

builder.Services.Configure<SimilaritySettings>(builder.Configuration.GetSection("Similarity"));
builder.Services.AddScoped<ISimilarityService, SimilarityService>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi(); // /openapi/v1.json
}

app.UseHttpsRedirection();
app.MapControllers();

app.Run();

// Exposed so integration tests can reference the entry point later.
public partial class Program { }
