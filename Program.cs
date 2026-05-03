var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer(); // Tambahin ini
builder.Services.AddSwaggerGen(); // Tambahin ini buat generate Swagger

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger(); // Tambahin ini
    app.UseSwaggerUI(); // Tambahin ini biar muncul UI-nya
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();