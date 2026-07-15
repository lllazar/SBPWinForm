namespace SistemiBazaPodatakaII.Entiteti
{
    public class PravnoLice : Klijent
    {
        public virtual string Pib { get; set; }
        public virtual string NazivFirme { get; set; }
    }
}
