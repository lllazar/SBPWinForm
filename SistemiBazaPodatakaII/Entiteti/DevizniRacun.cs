using System.Collections.Generic;

namespace SistemiBazaPodatakaII.Entiteti
{
    public class DevizniRacun : Racun
    {
        public virtual string Namena { get; set; }
        public virtual decimal KursnaRazlika { get; set; }

        public virtual IList<DevizniRacunOgranicenje> Ogranicenja { get; set; }
        public virtual IList<DevizniRacunValuta> DozvoljeneValute { get; set; }

        public DevizniRacun()
        {
            Ogranicenja = new List<DevizniRacunOgranicenje>();
            DozvoljeneValute = new List<DevizniRacunValuta>();
        }
    }
}
