using System;

namespace SistemiBazaPodatakaII.Entiteti
{
    public class DevizniRacunOgranicenjeId
    {
        public virtual DevizniRacun DevizniRacun { get; set; }
        public virtual string Ogranicenje { get; set; }

        public override bool Equals(object obj)
        {
            if (ReferenceEquals(this, obj))
                return true;

            DevizniRacunOgranicenjeId other = obj as DevizniRacunOgranicenjeId;
            if (other == null)
                return false;

            return DevizniRacun.BrojRacuna == other.DevizniRacun.BrojRacuna
                && Ogranicenje == other.Ogranicenje;
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(DevizniRacun.BrojRacuna, Ogranicenje);
        }
    }
}
