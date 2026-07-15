using FluentNHibernate.Mapping;
using SistemiBazaPodatakaII.Entiteti;

namespace SistemiBazaPodatakaII.Mapiranja
{
    class RacunMapiranja : ClassMap<Racun>
    {
        public RacunMapiranja()
        {
            Table("RACUN");

            Id(x => x.BrojRacuna).Column("BROJ_RACUNA").GeneratedBy.Assigned();

            Map(x => x.DozvoljeniMinus).Column("DOZVOLJENI_MINUS");
            Map(x => x.TipRacuna).Column("TIP_RACUNA");
            Map(x => x.DatumOtvaranja).Column("DATUM_OTVARANJA");
            Map(x => x.Valuta).Column("VALUTA");
            Map(x => x.StatusRacuna).Column("STATUS_RACUNA");
            Map(x => x.KamatnaStopa).Column("KAMATNA_STOPA");
            Map(x => x.TrenutnoStanje).Column("TRENUTNO_STANJE");
            Map(x => x.KomentarZaRacun).Column("KOMENTAR_ZA_RACUN");

            References(x => x.Klijent).Column("ID_KLIJENTA").LazyLoad();
            References(x => x.IzvorKamate).Column("ID_IZVORA").LazyLoad();

            HasMany(x => x.Transakcije)
                .KeyColumn("BROJ_RACUNA")
                .LazyLoad()
                .Cascade.All()
                .Inverse();

            HasMany(x => x.Krediti)
                .KeyColumn("BROJ_RACUNA")
                .LazyLoad()
                .Cascade.All()
                .Inverse();

            HasMany(x => x.Depoziti)
                .KeyColumn("BROJ_RACUNA")
                .LazyLoad()
                .Cascade.All()
                .Inverse();

            HasMany(x => x.SigurnosneKontrole)
                .KeyColumn("BROJ_RACUNA")
                .LazyLoad()
                .Cascade.All()
                .Inverse();
        }
    }
}
