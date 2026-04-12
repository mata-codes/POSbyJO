using sistemaventas.ioc;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
builder.Services.AddControllers();
builder.Services.InyectarDependencias(builder.Configuration);
builder.Services.AddCors(option =>
{
    option.AddPolicy("nueva politica", app =>
    {
        app.AllowAnyOrigin();
        app.AllowAnyHeader();
        app.AllowAnyMethod();
    });
});
var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}
app.UseCors("nueva politica");
app.UseRouting();
app.UseAuthorization();
app.MapControllers();
app.Run();

