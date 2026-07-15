using FluentNHibernate.Mapping;
using SistemiBazaPodatakaII.Entiteti;

namespace SistemiBazaPodatakaII.Mapiranja
{
    class PravnoLiceMapiranja : SubclassMap<PravnoLice>
    {
        public PravnoLiceMapiranja()
        {
            Table("PRAVNO_LICE");
            KeyColumn("ID_KLIJENTA");

            Map(x => x.Pib).Column("PIB");
            Map(x => x.NazivFirme).Column("NAZIV_FIRME");
        }
    }
}
