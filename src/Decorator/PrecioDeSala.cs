public class PrecioDeSala : IPrecio
{
    private readonly decimal _tarifaHora;
    private readonly int _horas;

    public PrecioDeSala(decimal tarifaHora, int horas)
    {
        _tarifaHora = tarifaHora;
        _horas = horas;
    }

    public decimal Calcular() => _tarifaHora * _horas;
}
