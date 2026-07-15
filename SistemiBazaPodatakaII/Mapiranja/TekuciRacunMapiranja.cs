using FluentNHibernate.Mapping;
using SistemiBazaPodatakaII.Entiteti;

namespace SistemiBazaPodatakaII.Mapiranja
{
    class TekuciRacunMapiranja : SubclassMap<TekuciRacun>
    {
        public TekuciRacunMapiranja()
        {
            Table("TEKUCI_RACUN");
            KeyColumn("BROJ_RACUNA");

            Map(x => x.OmogucenoPlacanjeKarticama).Column("OMOGUCENO_PLACANJE_KARTICAMA");
            Map(x => x.MesecniLimitTransakcije).Column("MESECNI_LIMIT_TRANSAKCIJE");

            HasMany(x => x.PaketiRacuna)
                .KeyColumn("BROJ_RACUNA")
                .LazyLoad()
                .Cascade.All()
                .Inverse();
        }
    }
}
