using Common;
using Domain;
using SystemOperations.KustosOperations;
using SystemOperations.PosetilacOperations;
using SystemOperations.EvidencijeOperations;
using SystemOperations.PostavkaOperations;
using SystemOperations.KategorijaOperations;

namespace ApplicationLogic
{
    public class Controller
    {
        #region singleton
        private volatile static Controller instance;
        private static object _lock = new object();

        public static Controller Instance
        {
            get
            {
                if (instance == null)
                {
                    lock (_lock)
                    {
                        if (instance == null)
                        {
                            instance = new Controller();
                        }
                    }
                }
                return instance;
            }
        }

        private Controller()
        {
        }
        #endregion

        public Kustos Login(Kustos kustos)
        {
            PrijaviKustosSO so = new PrijaviKustosSO();
            so.ExecuteTemplate(kustos);
            return so.Result;
        }

        public List<Kustos> GetAllKustosi()
        {
            UcitajSveKustoseSO so = new UcitajSveKustoseSO();
            so.ExecuteTemplate(new Kustos());
            return so.Result;
        }

        public List<Posetilac> GetAllPosetioci()
        {
            UcitajSvePosetioceSO so = new UcitajSvePosetioceSO();
            so.ExecuteTemplate(new Posetilac());
            return so.Result;
        }

        public List<EvidencijaPosete> GetAllEvidencije()
        {
            UcitajSveEvidencijeSO so = new UcitajSveEvidencijeSO();
            so.ExecuteTemplate(new EvidencijaPosete());
            return so.Result;
        }

        public List<Postavka> GetAllPostavke()
        {

            UcitajSvePostavkeSO so = new UcitajSvePostavkeSO();
            so.ExecuteTemplate(new Postavka());
            return so.Result;
        }

        public List<EvidencijaPosete> UcitajEvidencijeSaZahtevom(EvidencijaPosete evidencija)
        {
            UcitajEvidencijeSaZahtevomSO so = new UcitajEvidencijeSaZahtevomSO();
            so.ExecuteTemplate(evidencija);
            return so.Result;
        }

        public EvidencijaPosete PretraziEvidencijaPosete(EvidencijaPosete evidencija)
        {
            PretraziEvidencijaPoseteSO so = new PretraziEvidencijaPoseteSO();
            so.ExecuteTemplate(evidencija);
            return so.Result;
        }

        public Postavka PretraziPostavku(Postavka postavka)
        {
            PretraziPostavkuSO so = new PretraziPostavkuSO();
            so.ExecuteTemplate(postavka);
            return so.Result;
        }

        public Kustos PretraziKustosa(Kustos kustos)
        {
            PretraziKustosaSO so = new PretraziKustosaSO();
            so.ExecuteTemplate(kustos);
            return so.Result;
        }

        public Posetilac PretraziPosetioca(Posetilac posetilac)
        {
            PretraziPosetiocaSO so = new PretraziPosetiocaSO();
            so.ExecuteTemplate(posetilac);
            return so.Result;
        }

        public EvidencijaPosete PromeniEvidenciju(EvidencijaPosete evidencija)
        {
            PromeniEvidencijuPoseteSO so = new PromeniEvidencijuPoseteSO();
            so.ExecuteTemplate(evidencija);
            return so.Result;
        }

        public long KreirajEvidenciju(EvidencijaPosete evidencija)
        {
            KreirajEvidencijuPoseteSO so = new KreirajEvidencijuPoseteSO();
            so.ExecuteTemplate(evidencija);
            return so.Result;
        }

        public List<KategorijaPosetioca> GetAllKategorije()
        {
            UcitajSveKategorijeSO so = new UcitajSveKategorijeSO();
            so.ExecuteTemplate(new KategorijaPosetioca());
            return so.Result;
        }

        public void PromeniPosetioca(Posetilac posetilac)
        {
            PromeniPosetiocaSO so = new PromeniPosetiocaSO();
            so.ExecuteTemplate(posetilac);
        }

        public void ObrisiPosetioca(Posetilac posetilac)
        {
            ObrisiPosetiocaSO so = new ObrisiPosetiocaSO();
            so.ExecuteTemplate(posetilac);
        }

        public List<Posetilac> UcitajSpecificPosetioce(Posetilac posetilac)
        {
            UcitajSpecificPosetioceSO so = new UcitajSpecificPosetioceSO();
            so.ExecuteTemplate(posetilac);
            return so.Result;
        }

        public long KreirajPosetioca(Posetilac posetilac)
        {
            KreirajPosetiocaSO so = new KreirajPosetiocaSO();
            so.ExecuteTemplate(posetilac);
            return so.Result;
        }

        public void UbaciKategoriju(KategorijaPosetioca kategorija)
        {
            UbaciKategorijaPosetiocaSO so = new UbaciKategorijaPosetiocaSO();
            so.ExecuteTemplate(kategorija);
        }
    }
}
