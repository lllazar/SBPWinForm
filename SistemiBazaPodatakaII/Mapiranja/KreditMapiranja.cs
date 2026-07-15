using FluentNHibernate.Mapping;
using SistemiBazaPodatakaII.Entiteti;

namespace SistemiBazaPodatakaII.Mapiranja
{
    class KreditMapiranja : ClassMap<Kredit>
    {
        public KreditMapiranja()
        {
            Table("KREDIT");

            Id(x => x.IdKredita).Column("ID_KREDITA").GeneratedBy.Assigned();
            Map(x => x.KamatnaStopaKredita).Column("KAMATNA_STOPA_KREDITA");
            Map(x => x.StatusKredita).Column("STATUS_KREDITA");
            Map(x => x.IznosKredita).Column("IZNOS_KREDITA");
            Map(x => x.DatumOdobrenja).Column("DATUM_ODOBRENJA");
            Map(x => x.ValutaKredita).Column("VALUTA_KREDITA");
            Map(x => x.KomentarZaKredit).Column("KOMENTAR_ZA_KREDIT");
            Map(x => x.RokOtplateUMesecima).Column("ROK_OTPLATE_U_MESECIMA");
            Map(x => x.MesecnaRata).Column("MESECNA_RATA");
            Map(x => x.DatumDospeca).Column("DATUM_DOSPECA");
            Map(x => x.NamenaKredita).Column("NAMENA_KREDITA");
            References(x => x.Racun).Column("BROJ_RACUNA").LazyLoad();
            References(x => x.Klijent).Column("ID_KLIJENTA").LazyLoad();
            References(x => x.IzvorKamate).Column("ID_IZVORA").LazyLoad();
        }
    }
}
