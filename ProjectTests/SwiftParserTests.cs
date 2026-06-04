using Xunit;
using SwiftParserApp.Services;
using SwiftParserApp.Models;

namespace ProjectTests;

public class SwiftParserTests
{
    private readonly ISwiftParser _parser = new SwiftParser();

    [Fact]
    public void ParseMT103_WithOfficialExample_ShouldExtractAllFieldsCorrectly()
    {
        string rawSwiftText = "{1:F21PRCBBGSFAXXX2082167565}{4:{177:1602161334}{451:0}}{1:F01PRCBBGSFAXXX2082167565}{2:I103COBADEFFXXXXN}{3:{119:STP}}{4:\r\n" +
                              ":20:160216270075956\r\n" +
                              ":23B:CRED\r\n" +
                              ":32A:160217EUR540,00\r\n" +
                              ":33B:EUR540,00\r\n" +
                              ":50K:/BG95RZBB91556261794271\r\n" +
                              "OKO 1000 OOD\r\n" +
                              "TZAR IVAN SHISHMAN ? 11\r\n" +
                              "SOFIA, BULGARIA\r\n" +
                              ":57A:INGDDEFFXXX\r\n" +
                              ":59:/DE83500105172667785918\r\n" +
                              "FRANCA CEVALES\r\n" +
                              "MUNCHENER STR. 35, GERMANY\r\n" +
                              ":70:ACCOMODATION 11-11.02.16  INVOICE\r\n" +
                              "027/2016\r\n" +
                              ":71A:SHA\r\n" +
                              "-}{5:{MAC:00000000}{CHK:6BC2D5BE9937}}";

        var result = _parser.ParseMT103(rawSwiftText);

        Assert.NotNull(result);
        Assert.Equal("160216270075956", result.Reference);
        Assert.Equal(540.00m, result.Amount);
        Assert.Equal("EUR", result.Currency);
        Assert.Equal("/BG95RZBB91556261794271", result.SenderAccount);

        Assert.Contains("OKO 1000 OOD", result.SenderNameAndAddress);
        Assert.Equal("/DE83500105172667785918", result.ReceiverAccount);
        Assert.Contains("FRANCA CEVALES", result.ReceiverNameAndAddress);
        Assert.Contains("ACCOMODATION", result.PaymentDetails);
        Assert.Equal("SHA", result.ChargeDetails);
    }

    [Fact]
    public void ParseMT103_WithMissingOptionalFields_ShouldNotThrowException()
    {
        string minimalText = "{4:\r\n:32A:160217USD1250,50\r\n-}";

        var result = _parser.ParseMT103(minimalText);

        Assert.Equal(1250.50m, result.Amount);
        Assert.Equal("USD", result.Currency);
        Assert.Null(result.Reference);
        Assert.Null(result.SenderNameAndAddress);
    }
}