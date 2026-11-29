using System.Globalization;
using Bannerlord.Affinities.Domain.Common;
using Bannerlord.Affinities.Registry;
using Xunit;

namespace Bannerlord.Affinities.Tests.RegistryTests;

public class SaveLineTests
{
    private readonly SaveLine _saveLine = new();

    [Fact]
    public void Read_ReturnsTheTextFields_AfterWrite()
    {
        string line = _saveLine.Write("hero_1", "Sir Robert");

        string[] fields = _saveLine.Read(line);

        Assert.Equal(new[] { "hero_1", "Sir Robert" }, fields);
        Assert.Equal("hero_1|Sir Robert", line);
    }

    [Fact]
    public void Write_LeavesAnEmptyField_ForNull()
    {
        string line = _saveLine.Write("a", null, "c");

        string[] fields = _saveLine.Read(line);

        Assert.Equal("a||c", line);
        Assert.Equal(3, fields.Length);
        Assert.Null(_saveLine.Text(fields[1]));
        Assert.Equal("c", _saveLine.Text(fields[2]));
    }

    [Fact]
    public void Flag_RoundTripsBothValues()
    {
        string[] fields = _saveLine.Read(_saveLine.Write(true, false));

        Assert.True(_saveLine.Flag(fields[0]));
        Assert.False(_saveLine.Flag(fields[1]));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(42)]
    [InlineData(-7)]
    [InlineData(int.MaxValue)]
    public void Whole_RoundTripsAnInt(int value)
    {
        string[] fields = _saveLine.Read(_saveLine.Write(value));

        Assert.Equal(value, _saveLine.Whole(fields[0]));
    }

    [Theory]
    [InlineData(0f)]
    [InlineData(1234.5f)]
    [InlineData(-0.25f)]
    [InlineData(0.1f)]
    public void Number_RoundTripsAFloat(float value)
    {
        string[] fields = _saveLine.Read(_saveLine.Write(value));

        Assert.Equal(value, _saveLine.Number(fields[0]));
    }

    [Fact]
    public void Number_SurvivesAFrenchCulture_WhenWritingAndReading()
    {
        CultureInfo previous = CultureInfo.CurrentCulture;
        CultureInfo.CurrentCulture = new CultureInfo("fr-FR");

        try
        {
            string line = _saveLine.Write(1234.5f);
            float? number = _saveLine.Number(_saveLine.Read(line)[0]);

            Assert.Equal("1234.5", line);
            Assert.Equal(1234.5f, number);
        }
        finally
        {
            CultureInfo.CurrentCulture = previous;
        }
    }

    [Fact]
    public void Number_ReturnsNull_ForAnEmptyField()
    {
        Assert.Null(_saveLine.Number(""));
    }

    [Fact]
    public void Number_ReturnsNull_ForGarbage()
    {
        Assert.Null(_saveLine.Number("abc"));
    }

    [Fact]
    public void Enum_RoundTripsAnEnumValue()
    {
        string[] fields = _saveLine.Read(_saveLine.Write(Dignity.Knight));

        Assert.Equal(Dignity.Knight, _saveLine.Enum<Dignity>(fields[0]));
    }

    [Theory]
    [InlineData("Emperor")]
    [InlineData("")]
    [InlineData("99")]
    [InlineData("-1")]
    public void Enum_ReturnsNull_ForAnUnknownOrOutOfRangeName(string field)
    {
        Assert.Null(_saveLine.Enum<Dignity>(field));
    }

    [Theory]
    [InlineData("")]
    [InlineData("garbage")]
    [InlineData("12.5")]
    [InlineData("99999999999")]
    public void Whole_ReturnsZero_ForGarbage(string field)
    {
        Assert.Equal(0, _saveLine.Whole(field));
    }
}
