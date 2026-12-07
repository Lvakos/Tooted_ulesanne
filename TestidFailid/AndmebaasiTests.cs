using System;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using Tooted;
using Xunit;

namespace Tooted.Tests;

public class AndmebaasiTests : AndmebaasiTest
{
    [Fact]
    public void Toode_KorrektsedAndmed_Salvestub()
    {
        var kategooria = LisaKategooria();
        var toode = new Toode
        {
            Toodenimetus = "Vesi",
            Kogus = 10,
            Hind = 0.99f,
            Pilt = "",
            KategooriaId = kategooria.Id
        };

        Db.Toodetabel.Add(toode);
        Db.SaveChanges();
        Db.ChangeTracker.Clear();

        var salvestatud = Db.Toodetabel.Single();

        Assert.True(salvestatud.Id > 0);
        Assert.Equal("Vesi", salvestatud.Toodenimetus);
        Assert.Equal(10, salvestatud.Kogus);
        Assert.InRange(MathF.Abs(salvestatud.Hind - 0.99f), 0f, 0.0001f);
        Assert.Equal("", salvestatud.Pilt);
        Assert.Equal(kategooria.Id, salvestatud.KategooriaId);
    }

    [Fact]
    public void Toode_OlematuKategooria_AnnabVea()
    {
        var toode = new Toode
        {
            Toodenimetus = "Viga",
            Kogus = 1,
            Hind = 1f,
            Pilt = "",
            KategooriaId = 999
        };

        Db.Toodetabel.Add(toode);

        Assert.Throws<DbUpdateException>(() => Db.SaveChanges());
    }

    [Fact]
    public void Kategooria_Include_LaebTooted()
    {
        var kategooria = LisaKategooria();
        LisaToode(kategooria);
        Db.ChangeTracker.Clear();

        var tulemus = Db.Kategooriatabel
            .Include(k => k.Tooded)
            .Single(k => k.Id == kategooria.Id);

        var toode = Assert.Single(tulemus.Tooded);
        Assert.Equal("Mahl", toode.Toodenimetus);
    }

    [Fact]
    public void Toode_MuudetudKogus_Salvestub()
    {
        var kategooria = LisaKategooria();
        var toode = LisaToode(kategooria);

        toode.Kogus = 7;
        Db.SaveChanges();
        Db.ChangeTracker.Clear();

        var salvestatud = Db.Toodetabel.Single();
        Assert.Equal(7, salvestatud.Kogus);
    }
}