using System;

namespace SistemiBazaPodatakaII.Entiteti
{
    public class SigurnosnaKontrola
    {
        public virtual int IdKontrole { get; set; }
        public virtual string TipDogadjaja { get; set; }
        public virtual string IpAdresa { get; set; }
        public virtual string PodaciOUredjaju { get; set; }
        public virtual string StatusDogadjaja { get; set; }
        public virtual string OpisDogadjaja { get; set; }
        public virtual DateTime DatumVremeKontrole { get; set; }

        public virtual Racun Racun { get; set; }
        public virtual Klijent Klijent { get; set; }
    }
}
