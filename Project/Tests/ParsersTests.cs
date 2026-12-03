using FuelPriceNamespace;

public class ParsersTests
{
    [Fact]
    public void FuelParse_ValidLine_ReturnsPriceDateAndFuelType()
    {
        const string line = "55.5 2026.10.14 АИ-95";

        FuelPrice fuel = Parsers.FuelParse(line);

        Assert.Equal(55.5, fuel.Price);
        Assert.Equal(new DateTime(2026, 10, 14), fuel.Date);
        Assert.Equal("АИ-95", fuel.FuelType);
    }

    [Fact]
    public void FuelParse_EmptyLine_ThrowsArgumentException()
    {
        Assert.Throws<ArgumentException>(() => Parsers.FuelParse(""));
    }

    [Fact]
    public void StationParse_ValidLine_ReturnsCoordinatesAndName()
    {
        const string line = "50.2 30.5 GasStation1";

        GasStation station = Parsers.StationParse(line);

        Assert.Equal(50.2, station.LocationX);
        Assert.Equal(30.5, station.LocationY);
        Assert.Equal("GasStation1", station.Name);
    }

    [Theory]
    [InlineData("")]
    [InlineData("50.2 30.5 2")]
    [InlineData("50.2 GasStation1")]
    public void StationParse_IncompleteLine_ThrowsArgumentException(string line)
    {
        Assert.Throws<ArgumentException>(() => Parsers.StationParse(line));
    }

    [Fact]
    public void DeliveryParse_VolumeWithDecimalComma_ReturnsDelivery()
    {
        const string line = "sup1 50,1 2026.10.14 АИ-95";

        FuelDelivery delivery = Parsers.DeliveryParse(line);

        Assert.Equal("sup1", delivery.Supplier);
        Assert.Equal(50.1, delivery.Volume);
        Assert.Equal(new DateTime(2026, 10, 14), delivery.DeliveryDate);
        Assert.Equal("АИ-95", delivery.FuelType);
    }

    [Theory]
    [InlineData("   ")]
    [InlineData("sup1 50.1 АИ-95")]
    [InlineData("sup1 50.1 2026.10.14 АИ-95 extra")]
    public void DeliveryParse_InvalidFieldCountOrBlankLine_ThrowsArgumentException(string line)
    {
        Assert.Throws<ArgumentException>(() => Parsers.DeliveryParse(line));
    }
}
