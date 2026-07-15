namespace SistemiBazaPodatakaII.Entiteti
{
    public class TekuciRacunPaket
    {
        public virtual TekuciRacunPaketId Id { get; set; }

        public TekuciRacunPaket()
        {
            Id = new TekuciRacunPaketId();
        }
    }
}
