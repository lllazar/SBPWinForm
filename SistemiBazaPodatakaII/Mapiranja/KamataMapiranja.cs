using FluentNHibernate.Mapping;
using SistemiBazaPodatakaII.Entiteti;

namespace SistemiBazaPodatakaII.Mapiranja
{
    class KamataMapiranja : ClassMap<Kamata>
    {
        public KamataMapiranja()
        {
            Table("KAMATA");

            Id(x => x.IdKamate).Column("ID_KAMATE").GeneratedBy.Assigned();
            Map(x => x.StatusKamate).Column("STATUS_KAMATE");
            Map(x => x.IznosKamate).Column("IZNOS_KAMATE");
            Map(x => x.TipKamate).Column("TIP_KAMATE");
            Map(x => x.DatumObracunaKamate).Column("DATUM_OBRACUNA_KAMATE");
            Map(x => x.DatumObracunaOd).Column("DATUM_OBRACUNA_OD");
            Map(x => x.DatumObracunaDo).Column("DATUM_OBRACUNA_DO");
            References(x => x.IzvorKamate).Column("ID_IZVORA").LazyLoad();
        }
    }
}
