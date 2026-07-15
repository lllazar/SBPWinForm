using FluentNHibernate.Mapping;
using SistemiBazaPodatakaII.Entiteti;

namespace SistemiBazaPodatakaII.Mapiranja
{
    class DevizniRacunMapiranja : SubclassMap<DevizniRacun>
    {
        public DevizniRacunMapiranja()
        {
            Table("DEVIZNI_RACUN");
            KeyColumn("BROJ_RACUNA");

            Map(x => x.Namena).Column("NAMENA");
            Map(x => x.KursnaRazlika).Column("KURSNA_RAZLIKA");

            HasMany(x => x.Ogranicenja)
                .KeyColumn("BROJ_RACUNA")
                .LazyLoad()
                .Cascade.All()
                .Inverse();

            HasMany(x => x.DozvoljeneValute)
                .KeyColumn("BROJ_RACUNA")
                .LazyLoad()
                .Cascade.All()
                .Inverse();
        }
    }
}
