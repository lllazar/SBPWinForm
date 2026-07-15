using System;

namespace SistemiBazaPodatakaII.Entiteti
{
    public class Depozit
    {
        public virtual int IdDepozita { get; set; }
        public virtual decimal KamatnaStopaDepozita { get; set; }
        public virtual DateTime DatumPocetkaDepozita { get; set; }
        public virtual decimal OcekivanaKamataZaDepozit { get; set; }
        public virtual string ValutaDepozita { get; set; }
        public virtual decimal IznosDepozita { get; set; }
        public virtual string StatusDepozita { get; set; }
        public virtual int PeriodOrocenja { get; set; }
        public virtual string KomentarZaDepozit { get; set; }
        public virtual DateTime DatumIsteka { get; set; }

        public virtual Klijent Klijent { get; set; }
        public virtual Racun Racun { get; set; }
        public virtual IzvorKamate IzvorKamate { get; set; }
    }
}
