using Tooted;
using Xunit;

namespace Tooted.Tests;

public class PasswordHelperTests
{
    [Fact]
    public void Hash_Parool_EiSalvestaParooliEnnast()
    {
        const string parool = "salajane";

        string rasi = PasswordHelper.Hash(parool);

        Assert.False(string.IsNullOrWhiteSpace(rasi));
        Assert.NotEqual(parool, rasi);
    }

    [Fact]
    public void Verify_OigeParool_TagastabTrue()
    {
        string rasi = PasswordHelper.Hash("salajane");

        bool tulemus = PasswordHelper.Verify("salajane", rasi);

        Assert.True(tulemus);
    }

    [Theory]
    [InlineData("vale")]
    [InlineData("Salajane")]
    [InlineData("")]
    [InlineData("salajane ")]
    public void Verify_ValeParool_TagastabFalse(string parool)
    {
        string rasi = PasswordHelper.Hash("salajane");

        bool tulemus = PasswordHelper.Verify(parool, rasi);

        Assert.False(tulemus);
    }

    [Fact]
    public void Hash_SamaParoolKaksKorda_AnnabErinevadRasid()
    {
        const string parool = "salajane";

        string esimene = PasswordHelper.Hash(parool);
        string teine = PasswordHelper.Hash(parool);

        Assert.NotEqual(esimene, teine);
        Assert.True(PasswordHelper.Verify(parool, esimene));
        Assert.True(PasswordHelper.Verify(parool, teine));
    }
}