using System;

namespace SistemiBazaPodatakaII.Entiteti
{
    public class TekuciRacunPaketId
    {
        public virtual PaketUsluga PaketUsluga { get; set; }
        public virtual TekuciRacun TekuciRacun { get; set; }

        public override bool Equals(object obj)
        {
            if (ReferenceEquals(this, obj))
                return true;

            TekuciRacunPaketId other = obj as TekuciRacunPaketId;
            if (other == null)
                return false;

            return PaketUsluga.IdPaketa == other.PaketUsluga.IdPaketa
                && TekuciRacun.BrojRacuna == other.TekuciRacun.BrojRacuna;
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(PaketUsluga.IdPaketa, TekuciRacun.BrojRacuna);
        }
    }
}
