using NHibernate;
using NHibernate.Linq;
using SistemiBazaPodatakaII.Entiteti;
using System;
using System.Collections.Generic;
using System.Linq;

namespace SistemiBazaPodatakaII
{
    public static class DTOManager
    {
        private static void IzvrsiUTransakciji(Action<ISession> akcija)
        {
            using (ISession session = DataLayer.GetSession())
            using (ITransaction transaction = session.BeginTransaction())
            {
                try
                {
                    akcija(session);
                    transaction.Commit();
                }
                catch
                {
                    if (transaction.IsActive)
                        transaction.Rollback();

                    throw;
                }
            }
        }

        private static IzvorKamate ObezbediIzvorKamate(ISession session, int idIzvora)
        {
            IzvorKamate izvor = session.Get<IzvorKamate>(idIzvora);

            if (izvor == null)
            {
                izvor = new IzvorKamate
                {
                    IdIzvora = idIzvora
                };

                session.Save(izvor);
            }

            return izvor;
        }

        #region Klijenti

        public static List<KlijentPregled> VratiSveKlijente()
        {
            using (ISession session = DataLayer.GetSession())
            {
                return session.Query<Klijent>()
                    .ToList()
                    .Select(k => new KlijentPregled
                    {
                        IdKlijenta = k.IdKlijenta,
                        StatusKlijenta = k.StatusKlijenta,
                        TipKlijenta = k.TipKlijenta,
                        Naziv = k is FizickoLice f
                            ? f.Ime + " " + f.Prezime
                            : ((PravnoLice)k).NazivFirme,
                        Adresa = k.Adresa,
                        Grad = k.Grad,
                        Telefon = k.Telefon,
                        Email = k.Email
                    })
                    .OrderBy(k => k.IdKlijenta)
                    .ToList();
            }
        }

        public static FizickoLiceBasic VratiFizickoLice(int id)
        {
            using (ISession session = DataLayer.GetSession())
            {
                FizickoLice f = session.Get<FizickoLice>(id);
                if (f == null)
                    return null;

                return new FizickoLiceBasic
                {
                    IdKlijenta = f.IdKlijenta,
                    StatusKlijenta = f.StatusKlijenta,
                    Adresa = f.Adresa,
                    Grad = f.Grad,
                    KomentarZaKlijenta = f.KomentarZaKlijenta,
                    Telefon = f.Telefon,
                    Email = f.Email,
                    Jmbg = f.Jmbg,
                    BrojLk = f.BrojLk,
                    DatumRodjenja = f.DatumRodjenja,
                    Ime = f.Ime,
                    Prezime = f.Prezime
                };
            }
        }

        public static PravnoLiceBasic VratiPravnoLice(int id)
        {
            using (ISession session = DataLayer.GetSession())
            {
                PravnoLice p = session.Get<PravnoLice>(id);
                if (p == null)
                    return null;

                return new PravnoLiceBasic
                {
                    IdKlijenta = p.IdKlijenta,
                    StatusKlijenta = p.StatusKlijenta,
                    Adresa = p.Adresa,
                    Grad = p.Grad,
                    KomentarZaKlijenta = p.KomentarZaKlijenta,
                    Telefon = p.Telefon,
                    Email = p.Email,
                    Pib = p.Pib,
                    NazivFirme = p.NazivFirme
                };
            }
        }

        public static void DodajFizickoLice(FizickoLiceBasic dto)
        {
            IzvrsiUTransakciji(session =>
            {
                FizickoLice f = new FizickoLice
                {
                    IdKlijenta = dto.IdKlijenta,
                    StatusKlijenta = dto.StatusKlijenta,
                    TipKlijenta = "FIZICKO_LICE",
                    Adresa = dto.Adresa,
                    Grad = dto.Grad,
                    KomentarZaKlijenta = dto.KomentarZaKlijenta,
                    Telefon = dto.Telefon,
                    Email = dto.Email,
                    Jmbg = dto.Jmbg,
                    BrojLk = dto.BrojLk,
                    DatumRodjenja = dto.DatumRodjenja,
                    Ime = dto.Ime,
                    Prezime = dto.Prezime
                };

                session.Save(f);
            });
        }

        public static void IzmeniFizickoLice(FizickoLiceBasic dto)
        {
            IzvrsiUTransakciji(session =>
            {
                FizickoLice f = session.Get<FizickoLice>(dto.IdKlijenta)
                    ?? throw new Exception("Fizičko lice nije pronađeno.");

                f.StatusKlijenta = dto.StatusKlijenta;
                f.Adresa = dto.Adresa;
                f.Grad = dto.Grad;
                f.KomentarZaKlijenta = dto.KomentarZaKlijenta;
                f.Telefon = dto.Telefon;
                f.Email = dto.Email;
                f.Jmbg = dto.Jmbg;
                f.BrojLk = dto.BrojLk;
                f.DatumRodjenja = dto.DatumRodjenja;
                f.Ime = dto.Ime;
                f.Prezime = dto.Prezime;

                session.Update(f);
            });
        }

        public static void DodajPravnoLice(PravnoLiceBasic dto)
        {
            IzvrsiUTransakciji(session =>
            {
                PravnoLice p = new PravnoLice
                {
                    IdKlijenta = dto.IdKlijenta,
                    StatusKlijenta = dto.StatusKlijenta,
                    TipKlijenta = "PRAVNO_LICE",
                    Adresa = dto.Adresa,
                    Grad = dto.Grad,
                    KomentarZaKlijenta = dto.KomentarZaKlijenta,
                    Telefon = dto.Telefon,
                    Email = dto.Email,
                    Pib = dto.Pib,
                    NazivFirme = dto.NazivFirme
                };

                session.Save(p);
            });
        }

        public static void IzmeniPravnoLice(PravnoLiceBasic dto)
        {
            IzvrsiUTransakciji(session =>
            {
                PravnoLice p = session.Get<PravnoLice>(dto.IdKlijenta)
                    ?? throw new Exception("Pravno lice nije pronađeno.");

                p.StatusKlijenta = dto.StatusKlijenta;
                p.Adresa = dto.Adresa;
                p.Grad = dto.Grad;
                p.KomentarZaKlijenta = dto.KomentarZaKlijenta;
                p.Telefon = dto.Telefon;
                p.Email = dto.Email;
                p.Pib = dto.Pib;
                p.NazivFirme = dto.NazivFirme;

                session.Update(p);
            });
        }

        public static void ObrisiKlijenta(int id)
        {
            IzvrsiUTransakciji(session =>
            {
                Klijent k = session.Get<Klijent>(id)
                    ?? throw new Exception("Klijent nije pronađen.");

                session.Delete(k);
            });
        }

        #endregion

        #region Izvori kamate

        public static List<IzvorKamateBasic> VratiSveIzvoreKamate()
        {
            using (ISession session = DataLayer.GetSession())
            {
                return session.Query<IzvorKamate>()
                    .OrderBy(i => i.IdIzvora)
                    .Select(i => new IzvorKamateBasic
                    {
                        IdIzvora = i.IdIzvora
                    })
                    .ToList();
            }
        }

        public static void DodajIzvorKamate(int idIzvora)
        {
            IzvrsiUTransakciji(session =>
            {
                if (session.Get<IzvorKamate>(idIzvora) != null)
                    throw new Exception("Izvor kamate sa tim ID-em već postoji.");

                session.Save(new IzvorKamate { IdIzvora = idIzvora });
            });
        }

        public static void ObrisiIzvorKamate(int idIzvora)
        {
            IzvrsiUTransakciji(session =>
            {
                IzvorKamate i = session.Get<IzvorKamate>(idIzvora)
                    ?? throw new Exception("Izvor kamate nije pronađen.");

                session.Delete(i);
            });
        }

        #endregion

        #region Racuni

        public static List<RacunPregled> VratiSveRacune()
        {
            using (ISession session = DataLayer.GetSession())
            {
                return session.Query<Racun>()
                    .ToList()
                    .Select(r => new RacunPregled
                    {
                        BrojRacuna = r.BrojRacuna,
                        TipRacuna = r.TipRacuna,
                        DatumOtvaranja = r.DatumOtvaranja,
                        Valuta = r.Valuta,
                        StatusRacuna = r.StatusRacuna,
                        TrenutnoStanje = r.TrenutnoStanje,
                        IdKlijenta = r.Klijent.IdKlijenta,
                        IdIzvora = r.IzvorKamate.IdIzvora
                    })
                    .OrderBy(r => r.BrojRacuna)
                    .ToList();
            }
        }

        public static TekuciRacunBasic VratiTekuciRacun(string brojRacuna)
        {
            using (ISession session = DataLayer.GetSession())
            {
                TekuciRacun r = session.Get<TekuciRacun>(brojRacuna);
                if (r == null) return null;

                return new TekuciRacunBasic
                {
                    BrojRacuna = r.BrojRacuna,
                    DozvoljeniMinus = r.DozvoljeniMinus,
                    DatumOtvaranja = r.DatumOtvaranja,
                    Valuta = r.Valuta,
                    StatusRacuna = r.StatusRacuna,
                    KamatnaStopa = r.KamatnaStopa,
                    TrenutnoStanje = r.TrenutnoStanje,
                    KomentarZaRacun = r.KomentarZaRacun,
                    IdKlijenta = r.Klijent.IdKlijenta,
                    IdIzvora = r.IzvorKamate.IdIzvora,
                    OmogucenoPlacanjeKarticama = r.OmogucenoPlacanjeKarticama,
                    MesecniLimitTransakcije = r.MesecniLimitTransakcije
                };
            }
        }

        public static ZiroRacunBasic VratiZiroRacun(string brojRacuna)
        {
            using (ISession session = DataLayer.GetSession())
            {
                ZiroRacun r = session.Get<ZiroRacun>(brojRacuna);
                if (r == null) return null;

                return new ZiroRacunBasic
                {
                    BrojRacuna = r.BrojRacuna,
                    DozvoljeniMinus = r.DozvoljeniMinus,
                    DatumOtvaranja = r.DatumOtvaranja,
                    Valuta = r.Valuta,
                    StatusRacuna = r.StatusRacuna,
                    KamatnaStopa = r.KamatnaStopa,
                    TrenutnoStanje = r.TrenutnoStanje,
                    KomentarZaRacun = r.KomentarZaRacun,
                    IdKlijenta = r.Klijent.IdKlijenta,
                    IdIzvora = r.IzvorKamate.IdIzvora,
                    Namena = r.Namena,
                    OmogucenoEb = r.OmogucenoEb,
                    IntegracijaSaRs = r.IntegracijaSaRs,
                    LimitiPriMasovnimPlacanjima = r.LimitiPriMasovnimPlacanjima
                };
            }
        }

        public static DevizniRacunBasic VratiDevizniRacun(string brojRacuna)
        {
            using (ISession session = DataLayer.GetSession())
            {
                DevizniRacun r = session.Get<DevizniRacun>(brojRacuna);
                if (r == null) return null;

                return new DevizniRacunBasic
                {
                    BrojRacuna = r.BrojRacuna,
                    DozvoljeniMinus = r.DozvoljeniMinus,
                    DatumOtvaranja = r.DatumOtvaranja,
                    Valuta = r.Valuta,
                    StatusRacuna = r.StatusRacuna,
                    KamatnaStopa = r.KamatnaStopa,
                    TrenutnoStanje = r.TrenutnoStanje,
                    KomentarZaRacun = r.KomentarZaRacun,
                    IdKlijenta = r.Klijent.IdKlijenta,
                    IdIzvora = r.IzvorKamate.IdIzvora,
                    Namena = r.Namena,
                    KursnaRazlika = r.KursnaRazlika
                };
            }
        }

        public static StedniRacunBasic VratiStedniRacun(string brojRacuna)
        {
            using (ISession session = DataLayer.GetSession())
            {
                StedniRacun r = session.Get<StedniRacun>(brojRacuna);
                if (r == null) return null;

                return new StedniRacunBasic
                {
                    BrojRacuna = r.BrojRacuna,
                    DozvoljeniMinus = r.DozvoljeniMinus,
                    DatumOtvaranja = r.DatumOtvaranja,
                    Valuta = r.Valuta,
                    StatusRacuna = r.StatusRacuna,
                    KamatnaStopa = r.KamatnaStopa,
                    TrenutnoStanje = r.TrenutnoStanje,
                    KomentarZaRacun = r.KomentarZaRacun,
                    IdKlijenta = r.Klijent.IdKlijenta,
                    IdIzvora = r.IzvorKamate.IdIzvora,
                    UsloviPodizanjaSredstava = r.UsloviPodizanjaSredstava,
                    FrekvKapKamate = r.FrekvKapKamate,
                    Bonusi = r.Bonusi,
                    MinimalniIznosOtvaranja = r.MinimalniIznosOtvaranja
                };
            }
        }

        private static void PopuniOsnovniRacun(
            Racun r,
            decimal dozvoljeniMinus,
            DateTime datumOtvaranja,
            string valuta,
            string statusRacuna,
            decimal kamatnaStopa,
            decimal trenutnoStanje,
            string komentar,
            Klijent klijent,
            IzvorKamate izvor)
        {
            r.DozvoljeniMinus = dozvoljeniMinus;
            r.DatumOtvaranja = datumOtvaranja;
            r.Valuta = valuta;
            r.StatusRacuna = statusRacuna;
            r.KamatnaStopa = kamatnaStopa;
            r.TrenutnoStanje = trenutnoStanje;
            r.KomentarZaRacun = komentar;
            r.Klijent = klijent;
            r.IzvorKamate = izvor;
        }

        public static void DodajTekuciRacun(TekuciRacunBasic dto)
        {
            IzvrsiUTransakciji(session =>
            {
                Klijent k = session.Get<Klijent>(dto.IdKlijenta)
                    ?? throw new Exception("Klijent nije pronađen.");
                IzvorKamate i = ObezbediIzvorKamate(session, dto.IdIzvora);

                TekuciRacun r = new TekuciRacun
                {
                    BrojRacuna = dto.BrojRacuna,
                    TipRacuna = "TEKUCI",
                    OmogucenoPlacanjeKarticama = dto.OmogucenoPlacanjeKarticama,
                    MesecniLimitTransakcije = dto.MesecniLimitTransakcije
                };

                PopuniOsnovniRacun(r, dto.DozvoljeniMinus, dto.DatumOtvaranja,
                    dto.Valuta, dto.StatusRacuna, dto.KamatnaStopa,
                    dto.TrenutnoStanje, dto.KomentarZaRacun, k, i);

                session.Save(r);
            });
        }

        public static void IzmeniTekuciRacun(TekuciRacunBasic dto)
        {
            IzvrsiUTransakciji(session =>
            {
                TekuciRacun r = session.Get<TekuciRacun>(dto.BrojRacuna)
                    ?? throw new Exception("Tekući račun nije pronađen.");
                Klijent k = session.Get<Klijent>(dto.IdKlijenta)
                    ?? throw new Exception("Klijent nije pronađen.");
                IzvorKamate i = session.Get<IzvorKamate>(dto.IdIzvora)
                    ?? throw new Exception("Izvor kamate nije pronađen.");

                PopuniOsnovniRacun(r, dto.DozvoljeniMinus, dto.DatumOtvaranja,
                    dto.Valuta, dto.StatusRacuna, dto.KamatnaStopa,
                    dto.TrenutnoStanje, dto.KomentarZaRacun, k, i);
                r.OmogucenoPlacanjeKarticama = dto.OmogucenoPlacanjeKarticama;
                r.MesecniLimitTransakcije = dto.MesecniLimitTransakcije;

                session.Update(r);
            });
        }

        public static void DodajZiroRacun(ZiroRacunBasic dto)
        {
            IzvrsiUTransakciji(session =>
            {
                Klijent k = session.Get<Klijent>(dto.IdKlijenta)
                    ?? throw new Exception("Klijent nije pronađen.");
                IzvorKamate i = ObezbediIzvorKamate(session, dto.IdIzvora);

                ZiroRacun r = new ZiroRacun
                {
                    BrojRacuna = dto.BrojRacuna,
                    TipRacuna = "ZIRO",
                    Namena = dto.Namena,
                    OmogucenoEb = dto.OmogucenoEb,
                    IntegracijaSaRs = dto.IntegracijaSaRs,
                    LimitiPriMasovnimPlacanjima = dto.LimitiPriMasovnimPlacanjima
                };

                PopuniOsnovniRacun(r, dto.DozvoljeniMinus, dto.DatumOtvaranja,
                    dto.Valuta, dto.StatusRacuna, dto.KamatnaStopa,
                    dto.TrenutnoStanje, dto.KomentarZaRacun, k, i);

                session.Save(r);
            });
        }

        public static void IzmeniZiroRacun(ZiroRacunBasic dto)
        {
            IzvrsiUTransakciji(session =>
            {
                ZiroRacun r = session.Get<ZiroRacun>(dto.BrojRacuna)
                    ?? throw new Exception("Žiro račun nije pronađen.");
                Klijent k = session.Get<Klijent>(dto.IdKlijenta)
                    ?? throw new Exception("Klijent nije pronađen.");
                IzvorKamate i = session.Get<IzvorKamate>(dto.IdIzvora)
                    ?? throw new Exception("Izvor kamate nije pronađen.");

                PopuniOsnovniRacun(r, dto.DozvoljeniMinus, dto.DatumOtvaranja,
                    dto.Valuta, dto.StatusRacuna, dto.KamatnaStopa,
                    dto.TrenutnoStanje, dto.KomentarZaRacun, k, i);
                r.Namena = dto.Namena;
                r.OmogucenoEb = dto.OmogucenoEb;
                r.IntegracijaSaRs = dto.IntegracijaSaRs;
                r.LimitiPriMasovnimPlacanjima = dto.LimitiPriMasovnimPlacanjima;

                session.Update(r);
            });
        }

        public static void DodajDevizniRacun(DevizniRacunBasic dto)
        {
            IzvrsiUTransakciji(session =>
            {
                Klijent k = session.Get<Klijent>(dto.IdKlijenta)
                    ?? throw new Exception("Klijent nije pronađen.");
                IzvorKamate i = ObezbediIzvorKamate(session, dto.IdIzvora);

                DevizniRacun r = new DevizniRacun
                {
                    BrojRacuna = dto.BrojRacuna,
                    TipRacuna = "DEVIZNI",
                    Namena = dto.Namena,
                    KursnaRazlika = dto.KursnaRazlika
                };

                PopuniOsnovniRacun(r, dto.DozvoljeniMinus, dto.DatumOtvaranja,
                    dto.Valuta, dto.StatusRacuna, dto.KamatnaStopa,
                    dto.TrenutnoStanje, dto.KomentarZaRacun, k, i);

                session.Save(r);
            });
        }

        public static void IzmeniDevizniRacun(DevizniRacunBasic dto)
        {
            IzvrsiUTransakciji(session =>
            {
                DevizniRacun r = session.Get<DevizniRacun>(dto.BrojRacuna)
                    ?? throw new Exception("Devizni račun nije pronađen.");
                Klijent k = session.Get<Klijent>(dto.IdKlijenta)
                    ?? throw new Exception("Klijent nije pronađen.");
                IzvorKamate i = session.Get<IzvorKamate>(dto.IdIzvora)
                    ?? throw new Exception("Izvor kamate nije pronađen.");

                PopuniOsnovniRacun(r, dto.DozvoljeniMinus, dto.DatumOtvaranja,
                    dto.Valuta, dto.StatusRacuna, dto.KamatnaStopa,
                    dto.TrenutnoStanje, dto.KomentarZaRacun, k, i);
                r.Namena = dto.Namena;
                r.KursnaRazlika = dto.KursnaRazlika;

                session.Update(r);
            });
        }

        public static void DodajStedniRacun(StedniRacunBasic dto)
        {
            IzvrsiUTransakciji(session =>
            {
                Klijent k = session.Get<Klijent>(dto.IdKlijenta)
                    ?? throw new Exception("Klijent nije pronađen.");
                IzvorKamate i = ObezbediIzvorKamate(session, dto.IdIzvora);

                StedniRacun r = new StedniRacun
                {
                    BrojRacuna = dto.BrojRacuna,
                    TipRacuna = "STEDNI",
                    UsloviPodizanjaSredstava = dto.UsloviPodizanjaSredstava,
                    FrekvKapKamate = dto.FrekvKapKamate,
                    Bonusi = dto.Bonusi,
                    MinimalniIznosOtvaranja = dto.MinimalniIznosOtvaranja
                };

                PopuniOsnovniRacun(r, dto.DozvoljeniMinus, dto.DatumOtvaranja,
                    dto.Valuta, dto.StatusRacuna, dto.KamatnaStopa,
                    dto.TrenutnoStanje, dto.KomentarZaRacun, k, i);

                session.Save(r);
            });
        }

        public static void IzmeniStedniRacun(StedniRacunBasic dto)
        {
            IzvrsiUTransakciji(session =>
            {
                StedniRacun r = session.Get<StedniRacun>(dto.BrojRacuna)
                    ?? throw new Exception("Štedni račun nije pronađen.");
                Klijent k = session.Get<Klijent>(dto.IdKlijenta)
                    ?? throw new Exception("Klijent nije pronađen.");
                IzvorKamate i = session.Get<IzvorKamate>(dto.IdIzvora)
                    ?? throw new Exception("Izvor kamate nije pronađen.");

                PopuniOsnovniRacun(r, dto.DozvoljeniMinus, dto.DatumOtvaranja,
                    dto.Valuta, dto.StatusRacuna, dto.KamatnaStopa,
                    dto.TrenutnoStanje, dto.KomentarZaRacun, k, i);
                r.UsloviPodizanjaSredstava = dto.UsloviPodizanjaSredstava;
                r.FrekvKapKamate = dto.FrekvKapKamate;
                r.Bonusi = dto.Bonusi;
                r.MinimalniIznosOtvaranja = dto.MinimalniIznosOtvaranja;

                session.Update(r);
            });
        }

        public static void ObrisiRacun(string brojRacuna)
        {
            IzvrsiUTransakciji(session =>
            {
                Racun r = session.Get<Racun>(brojRacuna)
                    ?? throw new Exception("Račun nije pronađen.");

                session.Delete(r);
            });
        }

        #endregion

        #region Transakcije

        public static List<TransakcijaBasic> VratiSveTransakcije()
        {
            using (ISession session = DataLayer.GetSession())
            {
                return session.Query<Transakcija>()
                    .ToList()
                    .Select(t => new TransakcijaBasic
                    {
                        IdTransakcije = t.IdTransakcije,
                        TipTransakcije = t.TipTransakcije,
                        OpisTransakcije = t.OpisTransakcije,
                        IznosTransakcije = t.IznosTransakcije,
                        StatusTransakcije = t.StatusTransakcije,
                        ValutaTransakcije = t.ValutaTransakcije,
                        NazivPrimaoca = t.NazivPrimaoca,
                        RacunPrimaoca = t.RacunPrimaoca,
                        Referenca = t.Referenca,
                        KomentarTransakcije = t.KomentarTransakcije,
                        DatumVremeIzvrsenjaTrans = t.DatumVremeIzvrsenjaTrans,
                        BrojRacuna = t.Racun.BrojRacuna
                    })
                    .OrderBy(t => t.IdTransakcije)
                    .ToList();
            }
        }

        public static void SacuvajTransakciju(TransakcijaBasic dto)
        {
            IzvrsiUTransakciji(session =>
            {
                Racun r = session.Get<Racun>(dto.BrojRacuna)
                    ?? throw new Exception("Račun nije pronađen.");

                session.Save(new Transakcija
                {
                    IdTransakcije = dto.IdTransakcije,
                    TipTransakcije = dto.TipTransakcije,
                    OpisTransakcije = dto.OpisTransakcije,
                    IznosTransakcije = dto.IznosTransakcije,
                    StatusTransakcije = dto.StatusTransakcije,
                    ValutaTransakcije = dto.ValutaTransakcije,
                    NazivPrimaoca = dto.NazivPrimaoca,
                    RacunPrimaoca = dto.RacunPrimaoca,
                    Referenca = dto.Referenca,
                    KomentarTransakcije = dto.KomentarTransakcije,
                    DatumVremeIzvrsenjaTrans = dto.DatumVremeIzvrsenjaTrans,
                    Racun = r
                });
            });
        }

        public static void IzmeniTransakciju(TransakcijaBasic dto)
        {
            IzvrsiUTransakciji(session =>
            {
                Transakcija t = session.Get<Transakcija>(dto.IdTransakcije)
                    ?? throw new Exception("Transakcija nije pronađena.");
                Racun r = session.Get<Racun>(dto.BrojRacuna)
                    ?? throw new Exception("Račun nije pronađen.");

                t.TipTransakcije = dto.TipTransakcije;
                t.OpisTransakcije = dto.OpisTransakcije;
                t.IznosTransakcije = dto.IznosTransakcije;
                t.StatusTransakcije = dto.StatusTransakcije;
                t.ValutaTransakcije = dto.ValutaTransakcije;
                t.NazivPrimaoca = dto.NazivPrimaoca;
                t.RacunPrimaoca = dto.RacunPrimaoca;
                t.Referenca = dto.Referenca;
                t.KomentarTransakcije = dto.KomentarTransakcije;
                t.DatumVremeIzvrsenjaTrans = dto.DatumVremeIzvrsenjaTrans;
                t.Racun = r;

                session.Update(t);
            });
        }

        public static void ObrisiTransakciju(int id)
        {
            IzvrsiUTransakciji(session =>
            {
                Transakcija t = session.Get<Transakcija>(id)
                    ?? throw new Exception("Transakcija nije pronađena.");
                session.Delete(t);
            });
        }

        #endregion

        #region Krediti

        public static List<KreditBasic> VratiSveKredite()
        {
            using (ISession session = DataLayer.GetSession())
            {
                return session.Query<Kredit>()
                    .ToList()
                    .Select(k => new KreditBasic
                    {
                        IdKredita = k.IdKredita,
                        KamatnaStopaKredita = k.KamatnaStopaKredita,
                        StatusKredita = k.StatusKredita,
                        IznosKredita = k.IznosKredita,
                        DatumOdobrenja = k.DatumOdobrenja,
                        ValutaKredita = k.ValutaKredita,
                        KomentarZaKredit = k.KomentarZaKredit,
                        RokOtplateUMesecima = k.RokOtplateUMesecima,
                        MesecnaRata = k.MesecnaRata,
                        DatumDospeca = k.DatumDospeca,
                        NamenaKredita = k.NamenaKredita,
                        BrojRacuna = k.Racun.BrojRacuna,
                        IdKlijenta = k.Klijent.IdKlijenta,
                        IdIzvora = k.IzvorKamate.IdIzvora
                    })
                    .OrderBy(k => k.IdKredita)
                    .ToList();
            }
        }

        public static void SacuvajKredit(KreditBasic dto)
        {
            IzvrsiUTransakciji(session =>
            {
                Racun r = session.Get<Racun>(dto.BrojRacuna)
                    ?? throw new Exception("Račun nije pronađen.");
                Klijent k = session.Get<Klijent>(dto.IdKlijenta)
                    ?? throw new Exception("Klijent nije pronađen.");
                IzvorKamate i = ObezbediIzvorKamate(session, dto.IdIzvora);

                session.Save(new Kredit
                {
                    IdKredita = dto.IdKredita,
                    KamatnaStopaKredita = dto.KamatnaStopaKredita,
                    StatusKredita = dto.StatusKredita,
                    IznosKredita = dto.IznosKredita,
                    DatumOdobrenja = dto.DatumOdobrenja,
                    ValutaKredita = dto.ValutaKredita,
                    KomentarZaKredit = dto.KomentarZaKredit,
                    RokOtplateUMesecima = dto.RokOtplateUMesecima,
                    MesecnaRata = dto.MesecnaRata,
                    DatumDospeca = dto.DatumDospeca,
                    NamenaKredita = dto.NamenaKredita,
                    Racun = r,
                    Klijent = k,
                    IzvorKamate = i
                });
            });
        }

        public static void IzmeniKredit(KreditBasic dto)
        {
            IzvrsiUTransakciji(session =>
            {
                Kredit k = session.Get<Kredit>(dto.IdKredita)
                    ?? throw new Exception("Kredit nije pronađen.");
                Racun r = session.Get<Racun>(dto.BrojRacuna)
                    ?? throw new Exception("Račun nije pronađen.");
                Klijent klijent = session.Get<Klijent>(dto.IdKlijenta)
                    ?? throw new Exception("Klijent nije pronađen.");
                IzvorKamate i = session.Get<IzvorKamate>(dto.IdIzvora)
                    ?? throw new Exception("Izvor kamate nije pronađen.");

                k.KamatnaStopaKredita = dto.KamatnaStopaKredita;
                k.StatusKredita = dto.StatusKredita;
                k.IznosKredita = dto.IznosKredita;
                k.DatumOdobrenja = dto.DatumOdobrenja;
                k.ValutaKredita = dto.ValutaKredita;
                k.KomentarZaKredit = dto.KomentarZaKredit;
                k.RokOtplateUMesecima = dto.RokOtplateUMesecima;
                k.MesecnaRata = dto.MesecnaRata;
                k.DatumDospeca = dto.DatumDospeca;
                k.NamenaKredita = dto.NamenaKredita;
                k.Racun = r;
                k.Klijent = klijent;
                k.IzvorKamate = i;

                session.Update(k);
            });
        }

        public static void ObrisiKredit(int id)
        {
            IzvrsiUTransakciji(session =>
            {
                Kredit k = session.Get<Kredit>(id)
                    ?? throw new Exception("Kredit nije pronađen.");
                session.Delete(k);
            });
        }

        #endregion

        #region Depoziti

        public static List<DepozitBasic> VratiSveDepozite()
        {
            using (ISession session = DataLayer.GetSession())
            {
                return session.Query<Depozit>()
                    .ToList()
                    .Select(d => new DepozitBasic
                    {
                        IdDepozita = d.IdDepozita,
                        KamatnaStopaDepozita = d.KamatnaStopaDepozita,
                        DatumPocetkaDepozita = d.DatumPocetkaDepozita,
                        OcekivanaKamataZaDepozit = d.OcekivanaKamataZaDepozit,
                        ValutaDepozita = d.ValutaDepozita,
                        IznosDepozita = d.IznosDepozita,
                        StatusDepozita = d.StatusDepozita,
                        PeriodOrocenja = d.PeriodOrocenja,
                        KomentarZaDepozit = d.KomentarZaDepozit,
                        DatumIsteka = d.DatumIsteka,
                        IdKlijenta = d.Klijent.IdKlijenta,
                        BrojRacuna = d.Racun.BrojRacuna,
                        IdIzvora = d.IzvorKamate.IdIzvora
                    })
                    .OrderBy(d => d.IdDepozita)
                    .ToList();
            }
        }

        public static void SacuvajDepozit(DepozitBasic dto)
        {
            IzvrsiUTransakciji(session =>
            {
                Klijent k = session.Get<Klijent>(dto.IdKlijenta)
                    ?? throw new Exception("Klijent nije pronađen.");
                Racun r = session.Get<Racun>(dto.BrojRacuna)
                    ?? throw new Exception("Račun nije pronađen.");
                IzvorKamate i = ObezbediIzvorKamate(session, dto.IdIzvora);

                session.Save(new Depozit
                {
                    IdDepozita = dto.IdDepozita,
                    KamatnaStopaDepozita = dto.KamatnaStopaDepozita,
                    DatumPocetkaDepozita = dto.DatumPocetkaDepozita,
                    OcekivanaKamataZaDepozit = dto.OcekivanaKamataZaDepozit,
                    ValutaDepozita = dto.ValutaDepozita,
                    IznosDepozita = dto.IznosDepozita,
                    StatusDepozita = dto.StatusDepozita,
                    PeriodOrocenja = dto.PeriodOrocenja,
                    KomentarZaDepozit = dto.KomentarZaDepozit,
                    DatumIsteka = dto.DatumIsteka,
                    Klijent = k,
                    Racun = r,
                    IzvorKamate = i
                });
            });
        }

        public static void IzmeniDepozit(DepozitBasic dto)
        {
            IzvrsiUTransakciji(session =>
            {
                Depozit d = session.Get<Depozit>(dto.IdDepozita)
                    ?? throw new Exception("Depozit nije pronađen.");
                Klijent k = session.Get<Klijent>(dto.IdKlijenta)
                    ?? throw new Exception("Klijent nije pronađen.");
                Racun r = session.Get<Racun>(dto.BrojRacuna)
                    ?? throw new Exception("Račun nije pronađen.");
                IzvorKamate i = session.Get<IzvorKamate>(dto.IdIzvora)
                    ?? throw new Exception("Izvor kamate nije pronađen.");

                d.KamatnaStopaDepozita = dto.KamatnaStopaDepozita;
                d.DatumPocetkaDepozita = dto.DatumPocetkaDepozita;
                d.OcekivanaKamataZaDepozit = dto.OcekivanaKamataZaDepozit;
                d.ValutaDepozita = dto.ValutaDepozita;
                d.IznosDepozita = dto.IznosDepozita;
                d.StatusDepozita = dto.StatusDepozita;
                d.PeriodOrocenja = dto.PeriodOrocenja;
                d.KomentarZaDepozit = dto.KomentarZaDepozit;
                d.DatumIsteka = dto.DatumIsteka;
                d.Klijent = k;
                d.Racun = r;
                d.IzvorKamate = i;

                session.Update(d);
            });
        }

        public static void ObrisiDepozit(int id)
        {
            IzvrsiUTransakciji(session =>
            {
                Depozit d = session.Get<Depozit>(id)
                    ?? throw new Exception("Depozit nije pronađen.");
                session.Delete(d);
            });
        }

        #endregion

        #region Kamate

        public static List<KamataBasic> VratiSveKamate()
        {
            using (ISession session = DataLayer.GetSession())
            {
                return session.Query<Kamata>()
                    .ToList()
                    .Select(k => new KamataBasic
                    {
                        IdKamate = k.IdKamate,
                        StatusKamate = k.StatusKamate,
                        IznosKamate = k.IznosKamate,
                        TipKamate = k.TipKamate,
                        DatumObracunaKamate = k.DatumObracunaKamate,
                        DatumObracunaOd = k.DatumObracunaOd,
                        DatumObracunaDo = k.DatumObracunaDo,
                        IdIzvora = k.IzvorKamate.IdIzvora
                    })
                    .OrderBy(k => k.IdKamate)
                    .ToList();
            }
        }

        public static void SacuvajKamatu(KamataBasic dto)
        {
            IzvrsiUTransakciji(session =>
            {
                IzvorKamate i = session.Get<IzvorKamate>(dto.IdIzvora)
                    ?? throw new Exception("Izvor kamate nije pronađen.");

                session.Save(new Kamata
                {
                    IdKamate = dto.IdKamate,
                    StatusKamate = dto.StatusKamate,
                    IznosKamate = dto.IznosKamate,
                    TipKamate = dto.TipKamate,
                    DatumObracunaKamate = dto.DatumObracunaKamate,
                    DatumObracunaOd = dto.DatumObracunaOd,
                    DatumObracunaDo = dto.DatumObracunaDo,
                    IzvorKamate = i
                });
            });
        }

        public static void IzmeniKamatu(KamataBasic dto)
        {
            IzvrsiUTransakciji(session =>
            {
                Kamata k = session.Get<Kamata>(dto.IdKamate)
                    ?? throw new Exception("Kamata nije pronađena.");
                IzvorKamate i = session.Get<IzvorKamate>(dto.IdIzvora)
                    ?? throw new Exception("Izvor kamate nije pronađen.");

                k.StatusKamate = dto.StatusKamate;
                k.IznosKamate = dto.IznosKamate;
                k.TipKamate = dto.TipKamate;
                k.DatumObracunaKamate = dto.DatumObracunaKamate;
                k.DatumObracunaOd = dto.DatumObracunaOd;
                k.DatumObracunaDo = dto.DatumObracunaDo;
                k.IzvorKamate = i;

                session.Update(k);
            });
        }

        public static void ObrisiKamatu(int id)
        {
            IzvrsiUTransakciji(session =>
            {
                Kamata k = session.Get<Kamata>(id)
                    ?? throw new Exception("Kamata nije pronađena.");
                session.Delete(k);
            });
        }

        #endregion

        #region Sigurnosne kontrole

        public static List<SigurnosnaKontrolaBasic> VratiSveSigurnosneKontrole()
        {
            using (ISession session = DataLayer.GetSession())
            {
                return session.Query<SigurnosnaKontrola>()
                    .ToList()
                    .Select(s => new SigurnosnaKontrolaBasic
                    {
                        IdKontrole = s.IdKontrole,
                        TipDogadjaja = s.TipDogadjaja,
                        IpAdresa = s.IpAdresa,
                        PodaciOUredjaju = s.PodaciOUredjaju,
                        StatusDogadjaja = s.StatusDogadjaja,
                        OpisDogadjaja = s.OpisDogadjaja,
                        DatumVremeKontrole = s.DatumVremeKontrole,
                        BrojRacuna = s.Racun == null ? null : s.Racun.BrojRacuna,
                        IdKlijenta = s.Klijent.IdKlijenta
                    })
                    .OrderBy(s => s.IdKontrole)
                    .ToList();
            }
        }

        public static void SacuvajSigurnosnuKontrolu(SigurnosnaKontrolaBasic dto)
        {
            IzvrsiUTransakciji(session =>
            {
                Klijent k = session.Get<Klijent>(dto.IdKlijenta)
                    ?? throw new Exception("Klijent nije pronađen.");

                Racun r = string.IsNullOrWhiteSpace(dto.BrojRacuna)
                    ? null
                    : session.Get<Racun>(dto.BrojRacuna);

                if (!string.IsNullOrWhiteSpace(dto.BrojRacuna) && r == null)
                    throw new Exception("Račun nije pronađen.");

                session.Save(new SigurnosnaKontrola
                {
                    IdKontrole = dto.IdKontrole,
                    TipDogadjaja = dto.TipDogadjaja,
                    IpAdresa = dto.IpAdresa,
                    PodaciOUredjaju = dto.PodaciOUredjaju,
                    StatusDogadjaja = dto.StatusDogadjaja,
                    OpisDogadjaja = dto.OpisDogadjaja,
                    DatumVremeKontrole = dto.DatumVremeKontrole,
                    Racun = r,
                    Klijent = k
                });
            });
        }

        public static void IzmeniSigurnosnuKontrolu(SigurnosnaKontrolaBasic dto)
        {
            IzvrsiUTransakciji(session =>
            {
                SigurnosnaKontrola s = session.Get<SigurnosnaKontrola>(dto.IdKontrole)
                    ?? throw new Exception("Sigurnosna kontrola nije pronađena.");
                Klijent k = session.Get<Klijent>(dto.IdKlijenta)
                    ?? throw new Exception("Klijent nije pronađen.");

                Racun r = string.IsNullOrWhiteSpace(dto.BrojRacuna)
                    ? null
                    : session.Get<Racun>(dto.BrojRacuna);

                if (!string.IsNullOrWhiteSpace(dto.BrojRacuna) && r == null)
                    throw new Exception("Račun nije pronađen.");

                s.TipDogadjaja = dto.TipDogadjaja;
                s.IpAdresa = dto.IpAdresa;
                s.PodaciOUredjaju = dto.PodaciOUredjaju;
                s.StatusDogadjaja = dto.StatusDogadjaja;
                s.OpisDogadjaja = dto.OpisDogadjaja;
                s.DatumVremeKontrole = dto.DatumVremeKontrole;
                s.Racun = r;
                s.Klijent = k;

                session.Update(s);
            });
        }

        public static void ObrisiSigurnosnuKontrolu(int id)
        {
            IzvrsiUTransakciji(session =>
            {
                SigurnosnaKontrola s = session.Get<SigurnosnaKontrola>(id)
                    ?? throw new Exception("Sigurnosna kontrola nije pronađena.");
                session.Delete(s);
            });
        }

        #endregion

        #region Paketi usluga

        public static List<PaketUslugaBasic> VratiSvePaketeUsluga()
        {
            using (ISession session = DataLayer.GetSession())
            {
                return session.Query<PaketUsluga>()
                    .OrderBy(p => p.IdPaketa)
                    .Select(p => new PaketUslugaBasic
                    {
                        IdPaketa = p.IdPaketa,
                        OpisPaketa = p.OpisPaketa,
                        NazivPaketa = p.NazivPaketa
                    })
                    .ToList();
            }
        }

        public static void SacuvajPaketUsluga(PaketUslugaBasic dto)
        {
            IzvrsiUTransakciji(session =>
            {
                session.Save(new PaketUsluga
                {
                    IdPaketa = dto.IdPaketa,
                    OpisPaketa = dto.OpisPaketa,
                    NazivPaketa = dto.NazivPaketa
                });
            });
        }

        public static void IzmeniPaketUsluga(PaketUslugaBasic dto)
        {
            IzvrsiUTransakciji(session =>
            {
                PaketUsluga p = session.Get<PaketUsluga>(dto.IdPaketa)
                    ?? throw new Exception("Paket usluga nije pronađen.");

                p.OpisPaketa = dto.OpisPaketa;
                p.NazivPaketa = dto.NazivPaketa;

                session.Update(p);
            });
        }

        public static void ObrisiPaketUsluga(int id)
        {
            IzvrsiUTransakciji(session =>
            {
                PaketUsluga p = session.Get<PaketUsluga>(id)
                    ?? throw new Exception("Paket usluga nije pronađen.");
                session.Delete(p);
            });
        }

        #endregion

        #region Tekuci racun - paket

        public static List<TekuciRacunPaketBasic> VratiSveVezeTekuciRacunPaket()
        {
            using (ISession session = DataLayer.GetSession())
            {
                return session.Query<TekuciRacunPaket>()
                    .ToList()
                    .Select(v => new TekuciRacunPaketBasic
                    {
                        IdPaketa = v.Id.PaketUsluga.IdPaketa,
                        BrojRacuna = v.Id.TekuciRacun.BrojRacuna,
                        NazivPaketa = v.Id.PaketUsluga.NazivPaketa
                    })
                    .OrderBy(v => v.BrojRacuna)
                    .ThenBy(v => v.IdPaketa)
                    .ToList();
            }
        }

        public static void PoveziTekuciRacunIPaket(int idPaketa, string brojRacuna)
        {
            IzvrsiUTransakciji(session =>
            {
                PaketUsluga p = session.Get<PaketUsluga>(idPaketa)
                    ?? throw new Exception("Paket usluga nije pronađen.");
                TekuciRacun r = session.Get<TekuciRacun>(brojRacuna)
                    ?? throw new Exception("Tekući račun nije pronađen.");

                TekuciRacunPaket veza = new TekuciRacunPaket
                {
                    Id = new TekuciRacunPaketId
                    {
                        PaketUsluga = p,
                        TekuciRacun = r
                    }
                };

                session.Save(veza);
            });
        }

        public static void ObrisiVezuTekuciRacunPaket(int idPaketa, string brojRacuna)
        {
            IzvrsiUTransakciji(session =>
            {
                PaketUsluga p = session.Get<PaketUsluga>(idPaketa)
                    ?? throw new Exception("Paket usluga nije pronađen.");
                TekuciRacun r = session.Get<TekuciRacun>(brojRacuna)
                    ?? throw new Exception("Tekući račun nije pronađen.");

                TekuciRacunPaketId id = new TekuciRacunPaketId
                {
                    PaketUsluga = p,
                    TekuciRacun = r
                };

                TekuciRacunPaket veza = session.Get<TekuciRacunPaket>(id)
                    ?? throw new Exception("Veza nije pronađena.");

                session.Delete(veza);
            });
        }

        #endregion

        #region Devizna ogranicenja

        public static List<DevizniRacunOgranicenjeBasic> VratiSvaDeviznaOgranicenja()
        {
            using (ISession session = DataLayer.GetSession())
            {
                return session.Query<DevizniRacunOgranicenje>()
                    .ToList()
                    .Select(o => new DevizniRacunOgranicenjeBasic
                    {
                        BrojRacuna = o.Id.DevizniRacun.BrojRacuna,
                        Ogranicenje = o.Id.Ogranicenje
                    })
                    .OrderBy(o => o.BrojRacuna)
                    .ToList();
            }
        }

        public static void DodajDeviznoOgranicenje(string brojRacuna, string ogranicenje)
        {
            IzvrsiUTransakciji(session =>
            {
                DevizniRacun r = session.Get<DevizniRacun>(brojRacuna)
                    ?? throw new Exception("Devizni račun nije pronađen.");

                session.Save(new DevizniRacunOgranicenje
                {
                    Id = new DevizniRacunOgranicenjeId
                    {
                        DevizniRacun = r,
                        Ogranicenje = ogranicenje
                    }
                });
            });
        }

        public static void ObrisiDeviznoOgranicenje(string brojRacuna, string ogranicenje)
        {
            IzvrsiUTransakciji(session =>
            {
                DevizniRacun r = session.Get<DevizniRacun>(brojRacuna)
                    ?? throw new Exception("Devizni račun nije pronađen.");

                DevizniRacunOgranicenjeId id = new DevizniRacunOgranicenjeId
                {
                    DevizniRacun = r,
                    Ogranicenje = ogranicenje
                };

                DevizniRacunOgranicenje o = session.Get<DevizniRacunOgranicenje>(id)
                    ?? throw new Exception("Ograničenje nije pronađeno.");

                session.Delete(o);
            });
        }

        #endregion

        #region Devizne valute

        public static List<DevizniRacunValutaBasic> VratiSveDevizneValute()
        {
            using (ISession session = DataLayer.GetSession())
            {
                return session.Query<DevizniRacunValuta>()
                    .ToList()
                    .Select(v => new DevizniRacunValutaBasic
                    {
                        BrojRacuna = v.Id.DevizniRacun.BrojRacuna,
                        DozvoljenaValuta = v.Id.DozvoljenaValuta
                    })
                    .OrderBy(v => v.BrojRacuna)
                    .ThenBy(v => v.DozvoljenaValuta)
                    .ToList();
            }
        }

        public static void DodajDeviznuValutu(string brojRacuna, string valuta)
        {
            IzvrsiUTransakciji(session =>
            {
                DevizniRacun r = session.Get<DevizniRacun>(brojRacuna)
                    ?? throw new Exception("Devizni račun nije pronađen.");

                session.Save(new DevizniRacunValuta
                {
                    Id = new DevizniRacunValutaId
                    {
                        DevizniRacun = r,
                        DozvoljenaValuta = valuta
                    }
                });
            });
        }

        public static void ObrisiDeviznuValutu(string brojRacuna, string valuta)
        {
            IzvrsiUTransakciji(session =>
            {
                DevizniRacun r = session.Get<DevizniRacun>(brojRacuna)
                    ?? throw new Exception("Devizni račun nije pronađen.");

                DevizniRacunValutaId id = new DevizniRacunValutaId
                {
                    DevizniRacun = r,
                    DozvoljenaValuta = valuta
                };

                DevizniRacunValuta v = session.Get<DevizniRacunValuta>(id)
                    ?? throw new Exception("Dozvoljena valuta nije pronađena.");

                session.Delete(v);
            });
        }

        #endregion
    }
}
