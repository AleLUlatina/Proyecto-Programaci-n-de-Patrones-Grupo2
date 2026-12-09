public interface IFormatoComprobante
{
    string Extension { get; }
    string CrearComprobante(DatosReserva reserva);
}
