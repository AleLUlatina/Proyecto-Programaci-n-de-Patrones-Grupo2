public static class FabricaDeFormatos
{
    public static IFormatoComprobante Crear(string nombre) => nombre switch
    {
        "TEXTO" => new ComprobanteTexto(),
        "HTML" => new ComprobanteHtml(),
        "JSON" => new ComprobanteJson(),
        _ => throw new ArgumentException("Formato de comprobante desconocido: " + nombre)
    };
}
