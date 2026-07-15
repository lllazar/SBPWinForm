using FluentNHibernate.Mapping;
using SistemiBazaPodatakaII.Entiteti;

namespace SistemiBazaPodatakaII.Mapiranja
{
    class FizickoLiceMapiranja : SubclassMap<FizickoLice>
    {
        public FizickoLiceMapiranja()
        {
            Table("FIZICKO_LICE");
            KeyColumn("ID_KLIJENTA");

            Map(x => x.Jmbg).Column("JMBG");
            Map(x => x.BrojLk).Column("BROJ_LK");
            Map(x => x.DatumRodjenja).Column("DATUM_RODJENJA");
            Map(x => x.Ime).Column("IME");
            Map(x => x.Prezime).Column("PREZIME");
        }
    }
}
