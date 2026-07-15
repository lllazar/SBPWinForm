using System;

namespace SistemiBazaPodatakaII.Entiteti
{
    public class Kamata
    {
        public virtual int IdKamate { get; set; }
        public virtual string StatusKamate { get; set; }
        public virtual decimal IznosKamate { get; set; }
        public virtual string TipKamate { get; set; }
        public virtual DateTime DatumObracunaKamate { get; set; }
        public virtual DateTime DatumObracunaOd { get; set; }
        public virtual DateTime DatumObracunaDo { get; set; }

        public virtual IzvorKamate IzvorKamate { get; set; }
    }
}
