using System.Collections.Generic;

namespace SistemiBazaPodatakaII.Entiteti
{
    public class PaketUsluga
    {
        public virtual int IdPaketa { get; set; }
        public virtual string OpisPaketa { get; set; }
        public virtual string NazivPaketa { get; set; }

        public virtual IList<TekuciRacunPaket> TekuciRacuni { get; set; }

        public PaketUsluga()
        {
            TekuciRacuni = new List<TekuciRacunPaket>();
        }
    }
}
