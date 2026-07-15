namespace SistemiBazaPodatakaII.Entiteti
{
   
        public class DevizniRacunOgranicenje
        {
            public virtual DevizniRacunOgranicenjeId Id { get; set; }

            public DevizniRacunOgranicenje()
            {
                Id = new DevizniRacunOgranicenjeId();
            }
        }
    
}
