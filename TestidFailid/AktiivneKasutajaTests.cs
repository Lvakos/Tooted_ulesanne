using System;
using Tooted;
using Xunit;

namespace Tooted.Tests;

[CollectionDefinition("AktiivneKasutaja", DisableParallelization = true)]
public class AktiivneKasutajaCollection
{
}

[Collection("AktiivneKasutaja")]
public class AktiivneKasutajaTests : IDisposable
{
    private readonly string _eelmineRoll = AktiivneKasutaja.Roll;

    [Theory]
    [InlineData("admin", true)]
    [InlineData("kasutaja", false)]
    [InlineData("Admin", false)]
    [InlineData("ADMIN", false)]
    [InlineData("", false)]
    public void OnAdmin_EriRollid_AnnabOigeTulemuse(
        string roll, bool oodatud)
    {
        AktiivneKasutaja.Roll = roll;

        bool tulemus = AktiivneKasutaja.OnAdmin;

        Assert.Equal(oodatud, tulemus);
    }

    public void Dispose()
    {
        AktiivneKasutaja.Roll = _eelmineRoll;
    }
}