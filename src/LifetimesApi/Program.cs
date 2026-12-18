using LifetimesDemo;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddCafeteria();

var app = builder.Build();

// Cada parâmetro é resolvido pelo contêiner de DI, respeitando o lifetime.
app.MapGet("/cafeteria", (
    CopoDescartavel copo1, CopoDescartavel copo2,
    Garcom garcom1, Garcom garcom2,
    MaquinaDeEspresso maquina) => new
{
    copo1 = copo1.Id,
    copo2 = copo2.Id,
    garcom1 = garcom1.Id,
    garcom2 = garcom2.Id,
    maquina = maquina.Id,
    cafesPreparados = maquina.PrepararCafe()
});

app.Run();
