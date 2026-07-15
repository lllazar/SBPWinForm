using FluentNHibernate.Mapping;
using SistemiBazaPodatakaII.Entiteti;

namespace SistemiBazaPodatakaII.Mapiranja
{
    class DevizniRacunOgranicenjeMapiranja : ClassMap<DevizniRacunOgranicenje>
    {
        public DevizniRacunOgranicenjeMapiranja()
        {
            Table("DEVIZNI_RACUN_OGRANICENJA");

            CompositeId(x => x.Id)
                .KeyReference(x => x.DevizniRacun, "BROJ_RACUNA")
                .KeyProperty(x => x.Ogranicenje, "OGRANICENJE");
        }
    }
}
