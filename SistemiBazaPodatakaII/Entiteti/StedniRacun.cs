namespace SistemiBazaPodatakaII.Entiteti
{
    public class StedniRacun : Racun
    {
        public virtual string UsloviPodizanjaSredstava { get; set; }
        public virtual string FrekvKapKamate { get; set; }
        public virtual string Bonusi { get; set; }
        public virtual decimal MinimalniIznosOtvaranja { get; set; }
    }
}
