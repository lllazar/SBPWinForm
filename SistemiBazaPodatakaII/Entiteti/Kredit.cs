using System;

namespace SistemiBazaPodatakaII.Entiteti
{
    public class Kredit
    {
        public virtual int IdKredita { get; set; }
        public virtual decimal KamatnaStopaKredita { get; set; }
        public virtual string StatusKredita { get; set; }
        public virtual decimal IznosKredita { get; set; }
        public virtual DateTime DatumOdobrenja { get; set; }
        public virtual string ValutaKredita { get; set; }
        public virtual string KomentarZaKredit { get; set; }
        public virtual int RokOtplateUMesecima { get; set; }
        public virtual decimal MesecnaRata { get; set; }
        public virtual DateTime DatumDospeca { get; set; }
        public virtual string NamenaKredita { get; set; }

        public virtual Racun Racun { get; set; }
        public virtual Klijent Klijent { get; set; }
        public virtual IzvorKamate IzvorKamate { get; set; }
    }
}
