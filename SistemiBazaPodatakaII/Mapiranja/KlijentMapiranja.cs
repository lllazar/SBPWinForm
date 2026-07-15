using FluentNHibernate.Mapping;
using SistemiBazaPodatakaII.Entiteti;

namespace SistemiBazaPodatakaII.Mapiranja
{
    class KlijentMapiranja : ClassMap<Klijent>
    {
        public KlijentMapiranja()
        {
            Table("KLIJENT");

            Id(x => x.IdKlijenta).Column("ID_KLIJENTA").GeneratedBy.Assigned();

            Map(x => x.StatusKlijenta).Column("STATUS_KLIJENTA");
            Map(x => x.TipKlijenta).Column("TIP_KLIJENTA");
            Map(x => x.Adresa).Column("ADRESA");
            Map(x => x.Grad).Column("GRAD");
            Map(x => x.KomentarZaKlijenta).Column("KOMENTAR_ZA_KLIJENTA");
            Map(x => x.Telefon).Column("TELEFON");
            Map(x => x.Email).Column("EMAIL");

            HasMany(x => x.Racuni)
                .KeyColumn("ID_KLIJENTA")
                .LazyLoad()
                .Cascade.All()
                .Inverse();

            HasMany(x => x.Krediti)
                .KeyColumn("ID_KLIJENTA")
                .LazyLoad()
                .Cascade.All()
                .Inverse();

            HasMany(x => x.Depoziti)
                .KeyColumn("ID_KLIJENTA")
                .LazyLoad()
                .Cascade.All()
                .Inverse();

            HasMany(x => x.SigurnosneKontrole)
                .KeyColumn("ID_KLIJENTA")
                .LazyLoad()
                .Cascade.All()
                .Inverse();
        }
    }
}
