using System.Collections.Generic;

namespace SistemiBazaPodatakaII.Entiteti
{
    public abstract class Klijent
    {
        public virtual int IdKlijenta { get; set; }
        public virtual string StatusKlijenta { get; set; }
        public virtual string TipKlijenta { get; set; }
        public virtual string Adresa { get; set; }
        public virtual string Grad { get; set; }
        public virtual string KomentarZaKlijenta { get; set; }
        public virtual string Telefon { get; set; }
        public virtual string Email { get; set; }

        public virtual IList<Racun> Racuni { get; set; }
        public virtual IList<Kredit> Krediti { get; set; }
        public virtual IList<Depozit> Depoziti { get; set; }
        public virtual IList<SigurnosnaKontrola> SigurnosneKontrole { get; set; }

        protected Klijent()
        {
            Racuni = new List<Racun>();
            Krediti = new List<Kredit>();
            Depoziti = new List<Depozit>();
            SigurnosneKontrole = new List<SigurnosnaKontrola>();
        }
    }
}
