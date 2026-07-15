using FluentNHibernate.Mapping;
using SistemiBazaPodatakaII.Entiteti;

namespace SistemiBazaPodatakaII.Mapiranja
{
    class PaketUslugaMapiranja : ClassMap<PaketUsluga>
    {
        public PaketUslugaMapiranja()
        {
            Table("PAKET_USLUGA");

            Id(x => x.IdPaketa).Column("ID_PAKETA").GeneratedBy.Assigned();

            Map(x => x.OpisPaketa).Column("OPIS_PAKETA");
            Map(x => x.NazivPaketa).Column("NAZIV_PAKETA");

            HasMany(x => x.TekuciRacuni)
                .KeyColumn("ID_PAKETA")
                .LazyLoad()
                .Cascade.All()
                .Inverse();
        }
    }
}
