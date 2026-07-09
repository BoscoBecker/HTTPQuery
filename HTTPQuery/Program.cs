var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllers();

var app = builder.Build();
app.UseHttpsRedirection();
app.Use(async (context, next) =>
{
    Console.WriteLine($"Método: {context.Request.Method}");
    await next();
});

app.UseAuthorization();
app.MapControllers();
app.Run();
