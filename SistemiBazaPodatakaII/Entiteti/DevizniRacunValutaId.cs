using System;

namespace SistemiBazaPodatakaII.Entiteti
{
    public class DevizniRacunValutaId
    {
        public virtual DevizniRacun DevizniRacun { get; set; }
        public virtual string DozvoljenaValuta { get; set; }

        public override bool Equals(object obj)
        {
            if (ReferenceEquals(this, obj))
                return true;

            DevizniRacunValutaId other = obj as DevizniRacunValutaId;
            if (other == null)
                return false;

            return DevizniRacun.BrojRacuna == other.DevizniRacun.BrojRacuna
                && DozvoljenaValuta == other.DozvoljenaValuta;
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(DevizniRacun.BrojRacuna, DozvoljenaValuta);
        }
    }
}
