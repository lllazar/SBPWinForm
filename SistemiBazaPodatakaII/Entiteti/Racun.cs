using System;
using System.Collections.Generic;

namespace SistemiBazaPodatakaII.Entiteti
{
    public abstract class Racun
    {
        public virtual string BrojRacuna { get; set; }
        public virtual decimal DozvoljeniMinus { get; set; }
        public virtual string TipRacuna { get; set; }
        public virtual DateTime DatumOtvaranja { get; set; }
        public virtual string Valuta { get; set; }
        public virtual string StatusRacuna { get; set; }
        public virtual decimal KamatnaStopa { get; set; }
        public virtual decimal TrenutnoStanje { get; set; }
        public virtual string KomentarZaRacun { get; set; }

        public virtual Klijent Klijent { get; set; }
        public virtual IzvorKamate IzvorKamate { get; set; }

        public virtual IList<Transakcija> Transakcije { get; set; }
        public virtual IList<Kredit> Krediti { get; set; }
        public virtual IList<Depozit> Depoziti { get; set; }
        public virtual IList<SigurnosnaKontrola> SigurnosneKontrole { get; set; }

        protected Racun()
        {
            Transakcije = new List<Transakcija>();
            Krediti = new List<Kredit>();
            Depoziti = new List<Depozit>();
            SigurnosneKontrole = new List<SigurnosnaKontrola>();
        }
    }
}
