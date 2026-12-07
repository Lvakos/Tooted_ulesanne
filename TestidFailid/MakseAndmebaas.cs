using Tooted;
using Xunit;

namespace Tooted.Tests;

public class MakseAndmedTests
{
    [Theory]
    [InlineData("Visa", "Visa(**** **** **** 1234)")]
    [InlineData("Mastercard", "Mastercard(**** **** **** 1234)")]
    public void KaartArvel_Makseviis_LisabMaski(
        string makseviis, string oodatud)
    {
        var andmed = new MakseAndmed { Makseviis = makseviis };

        string tulemus = andmed.KaartArvel;

        Assert.Equal(oodatud, tulemus);
    }
}