using System;

namespace SistemiBazaPodatakaII.Entiteti
{
    public class FizickoLice : Klijent
    {
        public virtual string Jmbg { get; set; }
        public virtual string BrojLk { get; set; }
        public virtual DateTime DatumRodjenja { get; set; }
        public virtual string Ime { get; set; }
        public virtual string Prezime { get; set; }
    }
}
