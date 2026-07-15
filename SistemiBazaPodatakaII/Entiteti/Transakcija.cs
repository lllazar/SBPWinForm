using System;

namespace SistemiBazaPodatakaII.Entiteti
{
    public class Transakcija
    {
        public virtual int IdTransakcije { get; set; }
        public virtual string TipTransakcije { get; set; }
        public virtual string OpisTransakcije { get; set; }
        public virtual decimal IznosTransakcije { get; set; }
        public virtual string StatusTransakcije { get; set; }
        public virtual string ValutaTransakcije { get; set; }
        public virtual string NazivPrimaoca { get; set; }
        public virtual string RacunPrimaoca { get; set; }
        public virtual string Referenca { get; set; }
        public virtual string KomentarTransakcije { get; set; }
        public virtual DateTime DatumVremeIzvrsenjaTrans { get; set; }

        public virtual Racun Racun { get; set; }
    }
}
