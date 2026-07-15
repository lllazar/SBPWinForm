using FluentNHibernate.Mapping;
using SistemiBazaPodatakaII.Entiteti;

namespace SistemiBazaPodatakaII.Mapiranja
{
    class DepozitMapiranja : ClassMap<Depozit>
    {
        public DepozitMapiranja()
        {
            Table("DEPOZIT");

            Id(x => x.IdDepozita).Column("ID_DEPOZITA").GeneratedBy.Assigned();
            Map(x => x.KamatnaStopaDepozita).Column("KAMATNA_STOPA_DEPOZITA");
            Map(x => x.DatumPocetkaDepozita).Column("DATUM_POCETKA_DEPOZITA");
            Map(x => x.OcekivanaKamataZaDepozit).Column("OCEKIVANA_KAMATA_ZA_DEPOZIT");
            Map(x => x.ValutaDepozita).Column("VALUTA_DEPOZITA");
            Map(x => x.IznosDepozita).Column("IZNOS_DEPOZITA");
            Map(x => x.StatusDepozita).Column("STATUS_DEPOZITA");
            Map(x => x.PeriodOrocenja).Column("PERIOD_OROCENJA");
            Map(x => x.KomentarZaDepozit).Column("KOMENTAR_ZA_DEPOZIT");
            Map(x => x.DatumIsteka).Column("DATUM_ISTEKA");
            References(x => x.Klijent).Column("ID_KLIJENTA").LazyLoad();
            References(x => x.Racun).Column("BROJ_RACUNA").LazyLoad();
            References(x => x.IzvorKamate).Column("ID_IZVORA").LazyLoad();
        }
    }
}
