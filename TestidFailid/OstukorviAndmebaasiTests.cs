using Microsoft.EntityFrameworkCore;
using Tooted;
using Xunit;

namespace Tooted.Tests;

public class OstukorviAndmebaasiTests : AndmebaasiTest
{
    [Fact]
    public void Ostukorv_KorrektneRida_SalvestubKoosSeostega()
    {
        var kategooria = LisaKategooria();
        var toode = LisaToode(kategooria);
        var kasutaja = LisaKasutaja();

        Db.Ostukorv.Add(new OstukorviRida
        {
            KasutajaId = kasutaja.Id,
            ToodeId = toode.Id,
            Kogus = 2
        });

        Db.SaveChanges();
        Db.ChangeTracker.Clear();

        var rida = Db.Ostukorv
            .Include(r => r.Toode)
            .Include(r => r.Kasutaja)
            .Single();

        Assert.Equal(2, rida.Kogus);
        Assert.Equal("Mahl", rida.Toode.Toodenimetus);
        Assert.Equal("test@pood.ee", rida.Kasutaja.Email);
        Assert.Equal(3f, rida.Summa);
    }

    [Fact]
    public void Ostukorv_SamaKasutajaJaToodeKaksKorda_AnnabVea()
    {
        var kategooria = LisaKategooria();
        var toode = LisaToode(kategooria);
        var kasutaja = LisaKasutaja();

        Db.Ostukorv.Add(new OstukorviRida
        {
            KasutajaId = kasutaja.Id,
            ToodeId = toode.Id,
            Kogus = 1
        });

        Db.SaveChanges();

        Db.Ostukorv.Add(new OstukorviRida
        {
            KasutajaId = kasutaja.Id,
            ToodeId = toode.Id,
            Kogus = 2
        });

        Assert.Throws<DbUpdateException>(() => Db.SaveChanges());
    }

    [Fact]
    public void Ostukorv_EriKasutajadSamaTootega_Salvestuvad()
    {
        var kategooria = LisaKategooria();
        var toode = LisaToode(kategooria);
        var esimene = LisaKasutaja();

        var teine = new Kasutaja
        {
            Nimi = "Teine",
            Email = "teine@pood.ee",
            ParoolHash = "test-hash",
            Roll = "kasutaja"
        };

        Db.Kasutajad.Add(teine);
        Db.SaveChanges();

        Db.Ostukorv.AddRange(
            new OstukorviRida
            {
                KasutajaId = esimene.Id,
                ToodeId = toode.Id,
                Kogus = 1
            },
            new OstukorviRida
            {
                KasutajaId = teine.Id,
                ToodeId = toode.Id,
                Kogus = 2
            });

        Db.SaveChanges();
        Db.ChangeTracker.Clear();

        var read = Db.Ostukorv.OrderBy(r => r.Kogus).ToList();

        Assert.Equal(2, read.Count);
        Assert.Equal(esimene.Id, read[0].KasutajaId);
        Assert.Equal(teine.Id, read[1].KasutajaId);
    }

    [Fact]
    public void Ostukorv_OlematuKasutaja_AnnabVea()
    {
        var kategooria = LisaKategooria();
        var toode = LisaToode(kategooria);

        Db.Ostukorv.Add(new OstukorviRida
        {
            KasutajaId = 999,
            ToodeId = toode.Id,
            Kogus = 1
        });

        Assert.Throws<DbUpdateException>(() => Db.SaveChanges());
    }

    [Fact]
    public void Ostukorv_OlematuToode_AnnabVea()
    {
        var kasutaja = LisaKasutaja();

        Db.Ostukorv.Add(new OstukorviRida
        {
            KasutajaId = kasutaja.Id,
            ToodeId = 999,
            Kogus = 1
        });

        Assert.Throws<DbUpdateException>(() => Db.SaveChanges());
    }

    [Fact]
    public void Kasutaja_Kustutamine_EemaldabTemaOstukorvi()
    {
        var kategooria = LisaKategooria();
        var toode = LisaToode(kategooria);
        var kasutaja = LisaKasutaja();

        Db.Ostukorv.Add(new OstukorviRida
        {
            KasutajaId = kasutaja.Id,
            ToodeId = toode.Id,
            Kogus = 2
        });

        Db.SaveChanges();
        Db.ChangeTracker.Clear();

        // Строка корзины не загружена в ChangeTracker:
        // проверяем каскадное удаление самой базой.
        var eemaldatav = Db.Kasutajad.Single(k => k.Id == kasutaja.Id);
        Db.Kasutajad.Remove(eemaldatav);
        Db.SaveChanges();
        Db.ChangeTracker.Clear();

        Assert.Empty(Db.Ostukorv);
        Assert.Single(Db.Toodetabel);
    }

    [Fact]
    public void Toode_Kustutamine_EemaldabTemaOstukorviRead()
    {
        var kategooria = LisaKategooria();
        var toode = LisaToode(kategooria);
        var kasutaja = LisaKasutaja();

        Db.Ostukorv.Add(new OstukorviRida
        {
            KasutajaId = kasutaja.Id,
            ToodeId = toode.Id,
            Kogus = 2
        });

        Db.SaveChanges();
        Db.ChangeTracker.Clear();

        var eemaldatav = Db.Toodetabel.Single(t => t.Id == toode.Id);
        Db.Toodetabel.Remove(eemaldatav);
        Db.SaveChanges();
        Db.ChangeTracker.Clear();

        Assert.Empty(Db.Ostukorv);
        Assert.Single(Db.Kasutajad);
    }
}