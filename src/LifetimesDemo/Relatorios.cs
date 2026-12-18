using Microsoft.Extensions.DependencyInjection;

namespace LifetimesDemo;

// ERRADO: Singleton que depende de um serviço Scoped (captive dependency).
// O Garcom ficaria preso na primeira requisição, para sempre.
public sealed class RelatorioErrado(Garcom garcom)
{
    public Guid GarcomId => garcom.Id;
}

// CERTO: o Singleton pede um escopo novo a cada uso.
public sealed class RelatorioCerto(IServiceScopeFactory fabrica)
{
    public Guid ObterGarcomId()
    {
        using var escopo = fabrica.CreateScope();
        return escopo.ServiceProvider.GetRequiredService<Garcom>().Id;
    }
}
