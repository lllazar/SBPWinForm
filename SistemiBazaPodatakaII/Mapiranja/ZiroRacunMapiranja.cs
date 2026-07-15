using FluentNHibernate.Mapping;
using SistemiBazaPodatakaII.Entiteti;

namespace SistemiBazaPodatakaII.Mapiranja
{
    class ZiroRacunMapiranja : SubclassMap<ZiroRacun>
    {
        public ZiroRacunMapiranja()
        {
            Table("ZIRO_RACUN");
            KeyColumn("BROJ_RACUNA");

            Map(x => x.Namena).Column("NAMENA");
            Map(x => x.OmogucenoEb).Column("OMOGUCENO_EB");
            Map(x => x.IntegracijaSaRs).Column("INTEGRACIJA_SA_RS");
            Map(x => x.LimitiPriMasovnimPlacanjima).Column("LIMITI_PRI_MASOVNIM_PLACANJIMA");
        }
    }
}
