using Application.DependencyInjection;
using Infrastructure.DependencyInjection;
using Serilog;
using Presentation.Middleware;


var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();


// aktifkan SERILOG awal app dihidupkan
builder.Host.UseSerilog((ctx, lc) =>
{
    lc.ReadFrom.Configuration(ctx.Configuration)
      .Enrich.FromLogContext();
});

//Registrer Infrastructure and Application with injection
builder.Services.AddInfrastructureService(builder.Configuration);
builder.Services.AddApplicationService();


//cors agar dapat dipakai frontend
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowBlazor",
        policy =>
        {
            policy.WithOrigins("https://localhost:7152")
                  .AllowAnyHeader()
                  .AllowAnyMethod();
        });
});

// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();

// Middleware exception HARUS PALING AWAL
app.UseMiddleware<ExceptionHandlingMiddleware>();


// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}


app.UseHttpsRedirection();

//useCors
app.UseCors("AllowBlazor");

app.UseAuthorization();

app.MapControllers();

app.Run();
