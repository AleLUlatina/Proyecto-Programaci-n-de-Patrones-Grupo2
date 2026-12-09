using Moq;
using SalaEventos;

namespace pruebas;

public class UnitTest1
{
    private static readonly DatosReserva Ana = new(1, "Ana Vargas", "ana@correo.cr", "Sala Pequena", 20, DateTime.Today.AddDays(1), 9, 3, 40680.00m);

    [Fact]
    public void AvisaAlObservadorCuandoSeConfirmaUnaReserva()
    {
        var observador = new Mock<IObservadorDeReservas>();
        var agenda = new AgendaDeReservas();
        agenda.Suscribir(observador.Object);

        agenda.Confirmar(Ana);

        observador.Verify(o => o.ReservaConfirmada(Ana), Times.Once);
        
    }   

    [Fact]
    public void NoAvisaAlObservadorSiLaReservaNoSeConfirma()
    {
        var observador = new Mock<IObservadorDeReservas>();
        var agenda = new AgendaDeReservas();
        agenda.Suscribir(observador.Object);

        observador.Verify(o => o.ReservaConfirmada(It.IsAny<DatosReserva>()), Times.Never);
    }

    [Fact]
    public void AvisaADosObservadoresCuandoSeConfirmaUnaReserva()
    {
        var Observador1 = new Mock<IObservadorDeReservas>();
        var Observador2 = new Mock<IObservadorDeReservas>();
        var agenda = new AgendaDeReservas();
        agenda.Suscribir(Observador1.Object);
        agenda.Suscribir(Observador2.Object);

        agenda.Confirmar(Ana);

        Observador1.Verify(o => o.ReservaConfirmada(Ana), Times.Once);
        Observador2.Verify(o => o.ReservaConfirmada(Ana), Times.Once);
    }

    [Fact]
    public void CrearReserva_RetornaErrorSiHoraInicioEstaFueraDelHorario()
    {
        var gestor = PrepararGestor();

        var resultado = gestor.CrearReserva( 1, 1, DateTime.Today.AddDays(1), 21, 1, false, false, "TEXTO");

        Assert.Equal("ERROR: hora de inicio fuera del horario", resultado);
    }

    [Fact]
    public void CrearReserva_RetornaErrorSiReservaPasaDelCierre()
    {
        var gestor = PrepararGestor();

        var resultado = gestor.CrearReserva( 1, 1, DateTime.Today.AddDays(1), 20, 3, false, false, "TEXTO");

        Assert.Equal("ERROR: la reserva se pasa del cierre", resultado);
    }

    [Fact]
    public void Fabrica_CreaElFormatoSolicitado()
    {
        Assert.IsType<ComprobanteTexto>(FabricaDeFormatos.Crear("TEXTO"));
        Assert.IsType<ComprobanteHtml>(FabricaDeFormatos.Crear("HTML"));
        Assert.IsType<ComprobanteJson>(FabricaDeFormatos.Crear("JSON"));
    }

    [Fact]
    public void Fabrica_RechazaUnFormatoDesconocido()
    {
        Assert.Throws<ArgumentException>(() => FabricaDeFormatos.Crear("PDF"));
    }

    [Theory]
    [InlineData("TEXTO", "ComprobanteTexto", ".txt")]
    [InlineData("HTML", "ComprobanteHtml", ".html")]
    [InlineData("JSON", "ComprobanteJson", ".json")]
    public void Fabrica_CreaElFormatoYExtensionCorrespondientes(
        string nombre,
        string tipoEsperado,
        string extensionEsperada)
    {
        IFormatoComprobante formato = FabricaDeFormatos.Crear(nombre);

        Assert.Equal(tipoEsperado, formato.GetType().Name);
        Assert.Equal(extensionEsperada, formato.Extension);
    }


    [Fact]
    public void Decoradores_AgreganCateringYProyectorAlPrecioDeSala()
    {
        IPrecio precio = new PrecioDeSala(28000m, 4);
        precio = new ConProyector(precio);
        precio = new ConCatering(precio, 60);

        Assert.Equal(637000m, precio.Calcular());
    }

    [Fact]
    public void Decoradores_AplicanDescuentoEnElOrdenDeEnvolvimiento()
    {
        IPrecio precio = new PrecioDeSala(28000m, 4);
        precio = new ConDescuento(precio, 0.12m);
        precio = new ConProyector(precio);

        Assert.Equal(113560m, precio.Calcular());
    }

    [Theory]
    [InlineData(false, false, 112000)]
    [InlineData(true, false, 127000)]
    [InlineData(false, true, 622000)]
    [InlineData(true, true, 637000)]
    public void Decoradores_CalculanElPrecioSegunLosServicios(
        bool conProyector,
        bool conCatering,
        int precioEsperado)
    {
        IPrecio precio = new PrecioDeSala(28000m, 4);

        if (conProyector)
        {
            precio = new ConProyector(precio);
        }

        if (conCatering)
        {
            precio = new ConCatering(precio, 60);
        }

        Assert.Equal((decimal)precioEsperado, precio.Calcular());
    }


    private static GestorReservas PrepararGestor()
    {
        GestorReservas.Clientes.Clear();
        GestorReservas.Salas.Clear();
        GestorReservas.Reservas.Clear();
        GestorReservas.SiguienteId = 1;

        var gestor = new GestorReservas();
        gestor.CargarDatosIniciales();
        return gestor;
    }
}
