using System;
using System.Globalization;
using Tooted;
using Xunit;

namespace Tooted.Tests;

public class OstukorviRidaTests
{
    [Theory]
    [InlineData(2.35f, 3, 7.05f)]
    [InlineData(1.20f, 2, 2.40f)]
    [InlineData(0f, 5, 0f)]
    [InlineData(5f, 0, 0f)]
    public void Summa_HindJaKogus_AnnabOigeTulemuse(
        float hind, int kogus, float oodatud)
    {
        var rida = new OstukorviRida
        {
            Toode = new Toode { Toodenimetus = "Toode", Hind = hind },
            Kogus = kogus
        };

        float summa = rida.Summa;

        Assert.InRange(MathF.Abs(summa - oodatud), 0f, 0.0001f);
    }

    [Fact]
    public void Summa_KogusMuutub_ArvutatakseUuesti()
    {
        var rida = new OstukorviRida
        {
            Toode = new Toode { Hind = 2.50f },
            Kogus = 2
        };

        Assert.Equal(5f, rida.Summa);

        rida.Kogus = 4;

        Assert.Equal(10f, rida.Summa);
    }

    [Fact]
    public void Summa_HindMuutub_ArvutatakseUuesti()
    {
        var toode = new Toode { Hind = 2f };
        var rida = new OstukorviRida { Toode = toode, Kogus = 3 };

        toode.Hind = 4f;

        Assert.Equal(12f, rida.Summa);
    }

    [Theory]
    [InlineData("et-EE", "Leib – 3 tk – 7,05 €")]
    [InlineData("en-US", "Leib – 3 tk – 7.05 €")]
    public void ToString_Toode_AnnabVormindatudTeksti(
        string kultuur, string oodatud)
    {
        CultureInfo eelmine = CultureInfo.CurrentCulture;

        try
        {
            CultureInfo.CurrentCulture = new CultureInfo(kultuur);

            var rida = new OstukorviRida
            {
                Toode = new Toode { Toodenimetus = "Leib", Hind = 2.35f },
                Kogus = 3
            };

            Assert.Equal(oodatud, rida.ToString());
        }
        finally
        {
            CultureInfo.CurrentCulture = eelmine;
        }
    }
}