using System;
using NHibernate;
using FluentNHibernate.Cfg;
using FluentNHibernate.Cfg.Db;
using SistemiBazaPodatakaII.Mapiranja;

namespace SistemiBazaPodatakaII
{
    class DataLayer
    {
        private static ISessionFactory _factory = null;
        private static readonly object objLock = new object();

        // Na zahtev otvara novu NHibernate sesiju.
        public static ISession GetSession()
        {
            // SessionFactory se pravi samo jednom.
            if (_factory == null)
            {
                lock (objLock)
                {
                    if (_factory == null)
                    {
                        _factory = CreateSessionFactory();
                    }
                }
            }

            return _factory?.OpenSession();
        }

        // Konfiguracija konekcije, učitavanje mapiranja
        // i kreiranje SessionFactory objekta.
        private static ISessionFactory CreateSessionFactory()
        {
            try
            {
                var cfg = OracleManagedDataClientConfiguration
                    .Oracle10
                    .ShowSql()
                    .ConnectionString(c =>
                        c.Is(
                            "Data Source=gislab-oracle.elfak.ni.ac.rs:1521/SBP_PDB;" +
                            "User Id=S19700;" +
                            "Password=luckyonion;"
                        ));

                return Fluently.Configure()
                    .Database(cfg)
                    .Mappings(m =>
                        m.FluentMappings.AddFromAssemblyOf<KlijentMapiranja>())
                    .BuildSessionFactory();
            }
            catch (FluentNHibernate.Cfg.FluentConfigurationException ex)
            {
                string poruka = ex.ToString();

                if (ex.PotentialReasons != null)
                {
                    poruka += "\n\nPOTENCIJALNI RAZLOZI:\n";

                    foreach (string razlog in ex.PotentialReasons)
                    {
                        poruka += razlog + "\n";
                    }
                }

                MessageBox.Show(
                    poruka,
                    "Greška pri kreiranju SessionFactory",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );

                return null;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.ToString(),
                    "Greška",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );

                return null;
            }
        }
    }
}
