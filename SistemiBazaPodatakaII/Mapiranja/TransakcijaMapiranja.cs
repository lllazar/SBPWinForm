using FluentNHibernate.Mapping;
using SistemiBazaPodatakaII.Entiteti;

namespace SistemiBazaPodatakaII.Mapiranja
{
    class TransakcijaMapiranja : ClassMap<Transakcija>
    {
        public TransakcijaMapiranja()
        {
            Table("TRANSAKCIJA");

            Id(x => x.IdTransakcije).Column("ID_TRANSAKCIJE").GeneratedBy.Assigned();
            Map(x => x.TipTransakcije).Column("TIP_TRANSAKCIJE");
            Map(x => x.OpisTransakcije).Column("OPIS_TRANSAKCIJE");
            Map(x => x.IznosTransakcije).Column("IZNOS_TRANSAKCIJE");
            Map(x => x.StatusTransakcije).Column("STATUS_TRANSAKCIJE");
            Map(x => x.ValutaTransakcije).Column("VALUTA_TRANSAKCIJE");
            Map(x => x.NazivPrimaoca).Column("NAZIV_PRIMAOCA");
            Map(x => x.RacunPrimaoca).Column("RACUN_PRIMAOCA");
            Map(x => x.Referenca).Column("REFERENCA");
            Map(x => x.KomentarTransakcije).Column("KOMENTAR_TRANSAKCIJE");
            Map(x => x.DatumVremeIzvrsenjaTrans).Column("DATUM_VREME_IZVRSENJA_TRANS");
            References(x => x.Racun).Column("BROJ_RACUNA").LazyLoad();
        }
    }
}
