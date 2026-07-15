using FluentNHibernate.Mapping;
using SistemiBazaPodatakaII.Entiteti;

namespace SistemiBazaPodatakaII.Mapiranja
{
    class TekuciRacunPaketMapiranja : ClassMap<TekuciRacunPaket>
    {
        public TekuciRacunPaketMapiranja()
        {
            Table("TEKUCI_RACUN_PAKET");

            CompositeId(x => x.Id)
                .KeyReference(x => x.PaketUsluga, "ID_PAKETA")
                .KeyReference(x => x.TekuciRacun, "BROJ_RACUNA");
        }
    }
}
