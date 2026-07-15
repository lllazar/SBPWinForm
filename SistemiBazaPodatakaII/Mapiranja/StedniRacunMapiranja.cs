using FluentNHibernate.Mapping;
using SistemiBazaPodatakaII.Entiteti;

namespace SistemiBazaPodatakaII.Mapiranja
{
    class StedniRacunMapiranja : SubclassMap<StedniRacun>
    {
        public StedniRacunMapiranja()
        {
            Table("STEDNI_RACUN");
            KeyColumn("BROJ_RACUNA");

            Map(x => x.UsloviPodizanjaSredstava).Column("USLOVI_PODIZANJA_SREDSTAVA");
            Map(x => x.FrekvKapKamate).Column("FREKV_KAP_KAMATE");
            Map(x => x.Bonusi).Column("BONUSI");
            Map(x => x.MinimalniIznosOtvaranja).Column("MINIMALNI_IZNOS_OTVARANJA");
        }
    }
}
