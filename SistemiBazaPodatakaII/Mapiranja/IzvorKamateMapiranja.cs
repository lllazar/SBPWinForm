using FluentNHibernate.Mapping;
using SistemiBazaPodatakaII.Entiteti;

namespace SistemiBazaPodatakaII.Mapiranja
{
    class IzvorKamateMapiranja : ClassMap<IzvorKamate>
    {
        public IzvorKamateMapiranja()
        {
            Table("IZVOR_KAMATE");

            Id(x => x.IdIzvora).Column("ID_IZVORA").GeneratedBy.Assigned();

            HasMany(x => x.Kamate)
                .KeyColumn("ID_IZVORA")
                .LazyLoad()
                .Cascade.All()
                .Inverse();
        }
    }
}
