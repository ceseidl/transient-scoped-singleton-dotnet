namespace LifetimesDemo;

// Transient: um copo novo a cada pedido.
public sealed class CopoDescartavel
{
    public Guid Id { get; } = Guid.NewGuid();
}

// Scoped: um garçom por cliente (por requisição HTTP).
public sealed class Garcom
{
    public Guid Id { get; } = Guid.NewGuid();
}

// Singleton: uma única máquina para a loja inteira. Precisa ser thread-safe.
public sealed class MaquinaDeEspresso
{
    private int _cafesPreparados;

    public Guid Id { get; } = Guid.NewGuid();

    public int PrepararCafe() => Interlocked.Increment(ref _cafesPreparados);
}
