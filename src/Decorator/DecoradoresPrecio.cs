public abstract class DecoradorPrecio : IPrecio
{
    protected readonly IPrecio Envuelto;

    protected DecoradorPrecio(IPrecio envuelto)
    {
        Envuelto = envuelto ?? throw new ArgumentNullException(nameof(envuelto));
    }

    public abstract decimal Calcular();
}

public class ConDescuento : DecoradorPrecio
{
    private readonly decimal _porcentaje;

    public ConDescuento(IPrecio envuelto, decimal porcentaje) : base(envuelto)
    {
        if (porcentaje < 0m || porcentaje > 1m)
        {
            throw new ArgumentOutOfRangeException(nameof(porcentaje));
        }

        _porcentaje = porcentaje;
    }

    public override decimal Calcular()
    {
        decimal precio = Envuelto.Calcular();
        return precio - precio * _porcentaje;
    }
}

public class ConCatering : DecoradorPrecio
{
    private readonly int _capacidad;

    public ConCatering(IPrecio envuelto, int capacidad) : base(envuelto)
    {
        _capacidad = capacidad;
    }

    public override decimal Calcular() => Envuelto.Calcular() + 8500m * _capacidad;
}

public class ConProyector : DecoradorPrecio
{
    public ConProyector(IPrecio envuelto) : base(envuelto)
    {
    }

    public override decimal Calcular() => Envuelto.Calcular() + 15000m;
}

public class ConRecargos : DecoradorPrecio
{
    private readonly decimal _porcentaje;

    public ConRecargos(IPrecio envuelto, decimal porcentaje) : base(envuelto)
    {
        _porcentaje = porcentaje;
    }

    public override decimal Calcular()
    {
        decimal precio = Envuelto.Calcular();
        return precio + precio * _porcentaje;
    }
}
