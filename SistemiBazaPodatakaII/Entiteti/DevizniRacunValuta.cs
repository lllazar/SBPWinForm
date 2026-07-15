namespace SistemiBazaPodatakaII.Entiteti
{
    public class DevizniRacunValuta
    {
        public virtual DevizniRacunValutaId Id { get; set; }

        public DevizniRacunValuta()
        {
            Id = new DevizniRacunValutaId();
        }
    }
}
