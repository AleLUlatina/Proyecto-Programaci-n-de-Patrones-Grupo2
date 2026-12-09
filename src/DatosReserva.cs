public record DatosReserva(int Id, string Cliente, string Correo, string Sala, int Capacidad,
                            DateTime Fecha, int HoraInicio, int Horas, decimal Total,
                            decimal Subtotal = 0m, decimal Impuesto = 0m);