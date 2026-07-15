using FluentNHibernate.Mapping;
using SistemiBazaPodatakaII.Entiteti;

namespace SistemiBazaPodatakaII.Mapiranja
{
    class DevizniRacunValutaMapiranja : ClassMap<DevizniRacunValuta>
    {
        public DevizniRacunValutaMapiranja()
        {
            Table("DEVIZNI_RACUN_VALUTE");

            CompositeId(x => x.Id)
                .KeyReference(x => x.DevizniRacun, "BROJ_RACUNA")
                .KeyProperty(x => x.DozvoljenaValuta, "DOZVOLJENA_VALUTA");
        }
    }
}
