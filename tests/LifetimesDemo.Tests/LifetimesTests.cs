using LifetimesDemo;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace LifetimesDemo.Tests;

public class LifetimesTests
{
    private static ServiceProvider Criar(Action<IServiceCollection>? extra = null)
    {
        var services = new ServiceCollection().AddCafeteria();
        extra?.Invoke(services);

        // ValidateScopes = true é o que a API faz em Development.
        return services.BuildServiceProvider(new ServiceProviderOptions
        {
            ValidateScopes = true,
            ValidateOnBuild = false
        });
    }

    [Fact]
    public void Transient_cria_uma_instancia_nova_a_cada_pedido()
    {
        using var provider = Criar();
        using var escopo = provider.CreateScope();

        var a = escopo.ServiceProvider.GetRequiredService<CopoDescartavel>();
        var b = escopo.ServiceProvider.GetRequiredService<CopoDescartavel>();

        Assert.NotEqual(a.Id, b.Id);
    }

    [Fact]
    public void Scoped_e_o_mesmo_no_escopo_e_diferente_entre_escopos()
    {
        using var provider = Criar();

        using var escopo1 = provider.CreateScope();
        var a = escopo1.ServiceProvider.GetRequiredService<Garcom>();
        var b = escopo1.ServiceProvider.GetRequiredService<Garcom>();

        using var escopo2 = provider.CreateScope();
        var c = escopo2.ServiceProvider.GetRequiredService<Garcom>();

        Assert.Same(a, b);
        Assert.NotSame(a, c);
    }

    [Fact]
    public void Singleton_e_o_mesmo_em_qualquer_escopo()
    {
        using var provider = Criar();

        using var escopo1 = provider.CreateScope();
        using var escopo2 = provider.CreateScope();

        Assert.Same(
            escopo1.ServiceProvider.GetRequiredService<MaquinaDeEspresso>(),
            escopo2.ServiceProvider.GetRequiredService<MaquinaDeEspresso>());
    }

    [Fact]
    public void Singleton_com_Interlocked_nao_perde_contagem_em_paralelo()
    {
        using var provider = Criar();
        var maquina = provider.GetRequiredService<MaquinaDeEspresso>();

        Parallel.For(0, 1000, _ => maquina.PrepararCafe());

        Assert.Equal(1001, maquina.PrepararCafe());
    }

    [Fact]
    public void Singleton_que_depende_de_Scoped_e_barrado_pela_validacao()
    {
        using var provider = Criar(s => s.AddSingleton<RelatorioErrado>());

        var ex = Assert.Throws<InvalidOperationException>(
            () => provider.GetRequiredService<RelatorioErrado>());

        Assert.Contains("Cannot consume scoped service", ex.Message);
        Assert.Contains("LifetimesDemo.Garcom", ex.Message);
        Assert.Contains("from singleton", ex.Message);
        Assert.Contains("LifetimesDemo.RelatorioErrado", ex.Message);
    }

    [Fact]
    public void Singleton_com_IServiceScopeFactory_enxerga_um_garcom_novo_a_cada_uso()
    {
        using var provider = Criar(s => s.AddSingleton<RelatorioCerto>());
        var relatorio = provider.GetRequiredService<RelatorioCerto>();

        Assert.NotEqual(relatorio.ObterGarcomId(), relatorio.ObterGarcomId());
    }
}
