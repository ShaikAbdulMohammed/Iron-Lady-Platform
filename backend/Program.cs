using backend.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddSingleton<MongoDbService>();
builder.Services.AddHttpClient<CerebrasLlmService>(); // Register HTTP Client

// PRODUCTION MODE: Using Cerebras AI
builder.Services.AddSingleton<ILlmService, CerebrasLlmService>(); 
// builder.Services.AddSingleton<ILlmService, MockLlmService>(); // Fallback

builder.Services.AddSingleton<AiAdvisorService>();

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Enable CORS for Angular
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAngular",
        policy =>
        {
            policy.WithOrigins("http://localhost:4200") // Angular default port
                  .AllowAnyHeader()
                  .AllowAnyMethod();
        });
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}



// app.UseHttpsRedirection(); // Disabled for local consistency

app.UseCors("AllowAngular");

app.UseAuthorization();

app.MapControllers();

app.Run();
