namespace SistemiBazaPodatakaII.Entiteti
{
    public class ZiroRacun : Racun
    {
        public virtual string Namena { get; set; }
        public virtual bool OmogucenoEb { get; set; }
        public virtual bool IntegracijaSaRs { get; set; }
        public virtual decimal? LimitiPriMasovnimPlacanjima { get; set; }
    }
}
