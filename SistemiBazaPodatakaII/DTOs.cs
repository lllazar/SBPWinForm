using System;

namespace SistemiBazaPodatakaII
{
    #region Klijenti

    public class KlijentPregled
    {
        public int IdKlijenta { get; set; }
        public string StatusKlijenta { get; set; }
        public string TipKlijenta { get; set; }
        public string Naziv { get; set; }
        public string Adresa { get; set; }
        public string Grad { get; set; }
        public string Telefon { get; set; }
        public string Email { get; set; }
    }

    public class FizickoLiceBasic
    {
        public int IdKlijenta { get; set; }
        public string StatusKlijenta { get; set; }
        public string Adresa { get; set; }
        public string Grad { get; set; }
        public string KomentarZaKlijenta { get; set; }
        public string Telefon { get; set; }
        public string Email { get; set; }
        public string Jmbg { get; set; }
        public string BrojLk { get; set; }
        public DateTime DatumRodjenja { get; set; }
        public string Ime { get; set; }
        public string Prezime { get; set; }
    }

    public class PravnoLiceBasic
    {
        public int IdKlijenta { get; set; }
        public string StatusKlijenta { get; set; }
        public string Adresa { get; set; }
        public string Grad { get; set; }
        public string KomentarZaKlijenta { get; set; }
        public string Telefon { get; set; }
        public string Email { get; set; }
        public string Pib { get; set; }
        public string NazivFirme { get; set; }
    }

    #endregion

    #region Racuni

    public class RacunPregled
    {
        public string BrojRacuna { get; set; }
        public string TipRacuna { get; set; }
        public DateTime DatumOtvaranja { get; set; }
        public string Valuta { get; set; }
        public string StatusRacuna { get; set; }
        public decimal TrenutnoStanje { get; set; }
        public int IdKlijenta { get; set; }
        public int IdIzvora { get; set; }
    }

    public class TekuciRacunBasic
    {
        public string BrojRacuna { get; set; }
        public decimal DozvoljeniMinus { get; set; }
        public DateTime DatumOtvaranja { get; set; }
        public string Valuta { get; set; }
        public string StatusRacuna { get; set; }
        public decimal KamatnaStopa { get; set; }
        public decimal TrenutnoStanje { get; set; }
        public string KomentarZaRacun { get; set; }
        public int IdKlijenta { get; set; }
        public int IdIzvora { get; set; }
        public bool OmogucenoPlacanjeKarticama { get; set; }
        public decimal MesecniLimitTransakcije { get; set; }
    }

    public class ZiroRacunBasic
    {
        public string BrojRacuna { get; set; }
        public decimal DozvoljeniMinus { get; set; }
        public DateTime DatumOtvaranja { get; set; }
        public string Valuta { get; set; }
        public string StatusRacuna { get; set; }
        public decimal KamatnaStopa { get; set; }
        public decimal TrenutnoStanje { get; set; }
        public string KomentarZaRacun { get; set; }
        public int IdKlijenta { get; set; }
        public int IdIzvora { get; set; }
        public string Namena { get; set; }
        public bool OmogucenoEb { get; set; }
        public bool IntegracijaSaRs { get; set; }
        public decimal? LimitiPriMasovnimPlacanjima { get; set; }
    }

    public class DevizniRacunBasic
    {
        public string BrojRacuna { get; set; }
        public decimal DozvoljeniMinus { get; set; }
        public DateTime DatumOtvaranja { get; set; }
        public string Valuta { get; set; }
        public string StatusRacuna { get; set; }
        public decimal KamatnaStopa { get; set; }
        public decimal TrenutnoStanje { get; set; }
        public string KomentarZaRacun { get; set; }
        public int IdKlijenta { get; set; }
        public int IdIzvora { get; set; }
        public string Namena { get; set; }
        public decimal KursnaRazlika { get; set; }
    }

    public class StedniRacunBasic
    {
        public string BrojRacuna { get; set; }
        public decimal DozvoljeniMinus { get; set; }
        public DateTime DatumOtvaranja { get; set; }
        public string Valuta { get; set; }
        public string StatusRacuna { get; set; }
        public decimal KamatnaStopa { get; set; }
        public decimal TrenutnoStanje { get; set; }
        public string KomentarZaRacun { get; set; }
        public int IdKlijenta { get; set; }
        public int IdIzvora { get; set; }
        public string UsloviPodizanjaSredstava { get; set; }
        public string FrekvKapKamate { get; set; }
        public string Bonusi { get; set; }
        public decimal MinimalniIznosOtvaranja { get; set; }
    }

    #endregion

    #region Ostali entiteti

    public class TransakcijaBasic
    {
        public int IdTransakcije { get; set; }
        public string TipTransakcije { get; set; }
        public string OpisTransakcije { get; set; }
        public decimal IznosTransakcije { get; set; }
        public string StatusTransakcije { get; set; }
        public string ValutaTransakcije { get; set; }
        public string NazivPrimaoca { get; set; }
        public string RacunPrimaoca { get; set; }
        public string Referenca { get; set; }
        public string KomentarTransakcije { get; set; }
        public DateTime DatumVremeIzvrsenjaTrans { get; set; }
        public string BrojRacuna { get; set; }
    }

    public class KreditBasic
    {
        public int IdKredita { get; set; }
        public decimal KamatnaStopaKredita { get; set; }
        public string StatusKredita { get; set; }
        public decimal IznosKredita { get; set; }
        public DateTime DatumOdobrenja { get; set; }
        public string ValutaKredita { get; set; }
        public string KomentarZaKredit { get; set; }
        public int RokOtplateUMesecima { get; set; }
        public decimal MesecnaRata { get; set; }
        public DateTime DatumDospeca { get; set; }
        public string NamenaKredita { get; set; }
        public string BrojRacuna { get; set; }
        public int IdKlijenta { get; set; }
        public int IdIzvora { get; set; }
    }

    public class DepozitBasic
    {
        public int IdDepozita { get; set; }
        public decimal KamatnaStopaDepozita { get; set; }
        public DateTime DatumPocetkaDepozita { get; set; }
        public decimal OcekivanaKamataZaDepozit { get; set; }
        public string ValutaDepozita { get; set; }
        public decimal IznosDepozita { get; set; }
        public string StatusDepozita { get; set; }
        public int PeriodOrocenja { get; set; }
        public string KomentarZaDepozit { get; set; }
        public DateTime DatumIsteka { get; set; }
        public int IdKlijenta { get; set; }
        public string BrojRacuna { get; set; }
        public int IdIzvora { get; set; }
    }

    public class KamataBasic
    {
        public int IdKamate { get; set; }
        public string StatusKamate { get; set; }
        public decimal IznosKamate { get; set; }
        public string TipKamate { get; set; }
        public DateTime DatumObracunaKamate { get; set; }
        public DateTime DatumObracunaOd { get; set; }
        public DateTime DatumObracunaDo { get; set; }
        public int IdIzvora { get; set; }
    }

    public class SigurnosnaKontrolaBasic
    {
        public int IdKontrole { get; set; }
        public string TipDogadjaja { get; set; }
        public string IpAdresa { get; set; }
        public string PodaciOUredjaju { get; set; }
        public string StatusDogadjaja { get; set; }
        public string OpisDogadjaja { get; set; }
        public DateTime DatumVremeKontrole { get; set; }
        public string BrojRacuna { get; set; }
        public int IdKlijenta { get; set; }
    }

    public class PaketUslugaBasic
    {
        public int IdPaketa { get; set; }
        public string OpisPaketa { get; set; }
        public string NazivPaketa { get; set; }
    }

    public class IzvorKamateBasic
    {
        public int IdIzvora { get; set; }
    }

    public class TekuciRacunPaketBasic
    {
        public int IdPaketa { get; set; }
        public string BrojRacuna { get; set; }
        public string NazivPaketa { get; set; }
    }

    public class DevizniRacunOgranicenjeBasic
    {
        public string BrojRacuna { get; set; }
        public string Ogranicenje { get; set; }
    }

    public class DevizniRacunValutaBasic
    {
        public string BrojRacuna { get; set; }
        public string DozvoljenaValuta { get; set; }
    }

    #endregion
}
