public class ComprobanteTexto : IFormatoComprobante
{
    public string Extension => ".txt";

    public string CrearComprobante(DatosReserva reserva) =>
        "COMPROBANTE DE RESERVA #" + reserva.Id + "\n" +
        "Cliente: " + reserva.Cliente + "\n" +
        "Sala: " + reserva.Sala + "\n" +
        "Fecha: " + reserva.Fecha.ToString("dd/MM/yyyy") + " de " + reserva.HoraInicio + ":00 por " + reserva.Horas + " horas\n" +
        "Subtotal: " + reserva.Subtotal + "\n" +
        "Impuesto: " + reserva.Impuesto + "\n" +
        "TOTAL: " + reserva.Total;
}

public class ComprobanteHtml : IFormatoComprobante
{
    public string Extension => ".html";

    public string CrearComprobante(DatosReserva reserva) =>
        "<div class='comprobante'><h1>Reserva #" + reserva.Id + "</h1>" +
        "<p>Cliente: " + reserva.Cliente + "</p>" +
        "<p>Sala: " + reserva.Sala + "</p>" +
        "<p>Fecha: " + reserva.Fecha.ToString("dd/MM/yyyy") + "</p>" +
        "<p>Total: " + reserva.Total + "</p></div>";
}

public class ComprobanteJson : IFormatoComprobante
{
    public string Extension => ".json";

    public string CrearComprobante(DatosReserva reserva) =>
        "{\"id\":" + reserva.Id + ",\"cliente\":\"" + reserva.Cliente + "\"," +
        "\"sala\":\"" + reserva.Sala + "\",\"total\":" + reserva.Total + "}";
}
