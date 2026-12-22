using NUnit.Framework;

namespace FhirPatientViewer.Domain.UnitTests.Calentamiento;

// El código que vamos a probar (un cálculo de IMC)
public static class Imc
{
    public static decimal Calcular(decimal pesoKg, decimal alturaM)
    {
        if (alturaM <= 0) throw new ArgumentException("La altura debe ser mayor a cero");
        return pesoKg / (alturaM * alturaM);
    }
}

// Los tests
public class ImcTests
{
    [Test]
    public void Calcular_PesoYAlturaValidos_DevuelveElImc()
    {
        // Arrange
        decimal peso = 80;
        decimal altura = 2;

        // Act
        var resultado = Imc.Calcular(peso, altura);

        // Assert
        Assert.That(resultado, Is.EqualTo(20));
    }

    [Test]
    public void Calcular_AlturaCero_LanzaExcepcion()
    {
        Assert.Throws<ArgumentException>(() => Imc.Calcular(80, 0));
    }
}