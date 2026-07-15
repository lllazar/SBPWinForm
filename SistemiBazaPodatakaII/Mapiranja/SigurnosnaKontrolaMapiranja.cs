using FluentNHibernate.Mapping;
using SistemiBazaPodatakaII.Entiteti;

namespace SistemiBazaPodatakaII.Mapiranja
{
    class SigurnosnaKontrolaMapiranja : ClassMap<SigurnosnaKontrola>
    {
        public SigurnosnaKontrolaMapiranja()
        {
            Table("SIGURNOSNA_KONTROLA");

            Id(x => x.IdKontrole).Column("ID_KONTROLE").GeneratedBy.Assigned();
            Map(x => x.TipDogadjaja).Column("TIP_DOGADJAJA");
            Map(x => x.IpAdresa).Column("IP_ADRESA");
            Map(x => x.PodaciOUredjaju).Column("PODACI_O_UREDJAJU");
            Map(x => x.StatusDogadjaja).Column("STATUS_DOGADJAJA");
            Map(x => x.OpisDogadjaja).Column("OPIS_DOGADJAJA");
            Map(x => x.DatumVremeKontrole).Column("DATUM_VREME_KONTROLE");
            References(x => x.Racun).Column("BROJ_RACUNA").LazyLoad().Nullable();
            References(x => x.Klijent).Column("ID_KLIJENTA").LazyLoad();
        }
    }
}
