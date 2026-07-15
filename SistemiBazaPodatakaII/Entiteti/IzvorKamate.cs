using System.Collections.Generic;

namespace SistemiBazaPodatakaII.Entiteti
{
    public class IzvorKamate
    {
        public virtual int IdIzvora { get; set; }

        public virtual Racun Racun { get; set; }
        public virtual Kredit Kredit { get; set; }
        public virtual Depozit Depozit { get; set; }
        public virtual IList<Kamata> Kamate { get; set; }

        public IzvorKamate()
        {
            Kamate = new List<Kamata>();
        }
    }
}
