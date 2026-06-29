using Phase1.ChatApi.Services;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllers();
builder.Services.AddHttpClient<IChatService, OpenAiChatService>();
builder.Services.AddCors(options =>
{
    options.AddPolicy("FrontendLocalhost", policy =>
    {
        policy
            .WithOrigins("http://localhost:4200", "http://127.0.0.1:4200")
            .AllowAnyHeader()
            .AllowAnyMethod();
    });
});

var app = builder.Build();
app.UseCors("FrontendLocalhost");

app.MapGet("/", () => new
{
    message = "Phase 1 Chat API is running. Send POST requests to /api/chat."
});

app.MapControllers();

app.Run();
