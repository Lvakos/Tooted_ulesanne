using System;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Tooted;

namespace Tooted.Tests;

public abstract class AndmebaasiTest : IDisposable
{
    private readonly SqliteConnection _yhendus;

    protected ToodedContext Db { get; }

    protected AndmebaasiTest()
    {
        _yhendus = new SqliteConnection(
            "Data Source=:memory:;Foreign Keys=True");

        _yhendus.Open();

        Db = new TestToodedContext(_yhendus);
        Db.Database.EnsureCreated();
    }

    protected Kategooria LisaKategooria()
    {
        var kategooria = new Kategooria
        {
            Kategooria_nimetus = "Joogid",
            Kirjeldus = "Testkategooria"
        };

        Db.Kategooriatabel.Add(kategooria);
        Db.SaveChanges();

        return kategooria;
    }

    protected Kasutaja LisaKasutaja()
    {
        var kasutaja = new Kasutaja
        {
            Nimi = "Testkasutaja",
            Email = "test@pood.ee",
            ParoolHash = "test-hash",
            Roll = "kasutaja"
        };

        Db.Kasutajad.Add(kasutaja);
        Db.SaveChanges();

        return kasutaja;
    }

    protected Toode LisaToode(Kategooria kategooria)
    {
        var toode = new Toode
        {
            Toodenimetus = "Mahl",
            Kogus = 10,
            Hind = 1.50f,
            Pilt = "",
            KategooriaId = kategooria.Id
        };

        Db.Toodetabel.Add(toode);
        Db.SaveChanges();

        return toode;
    }

    public void Dispose()
    {
        try
        {
            Db.Dispose();
        }
        finally
        {
            _yhendus.Dispose();
        }
    }

    private sealed class TestToodedContext : ToodedContext
    {
        private readonly SqliteConnection _yhendus;

        public TestToodedContext(SqliteConnection yhendus)
        {
            _yhendus = yhendus;
        }

        protected override void OnConfiguring(
            DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlite(_yhendus);
        }
    }
}