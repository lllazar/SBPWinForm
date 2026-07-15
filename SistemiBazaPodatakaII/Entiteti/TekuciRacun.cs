using System.Collections.Generic;

namespace SistemiBazaPodatakaII.Entiteti
{
    public class TekuciRacun : Racun
    {
        public virtual bool OmogucenoPlacanjeKarticama { get; set; }
        public virtual decimal MesecniLimitTransakcije { get; set; }

        public virtual IList<TekuciRacunPaket> PaketiRacuna { get; set; }

        public TekuciRacun()
        {
            PaketiRacuna = new List<TekuciRacunPaket>();
        }
    }
}
