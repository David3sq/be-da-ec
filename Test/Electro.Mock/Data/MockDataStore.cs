using Electro.Domain.Entities;
using System.Buffers.Binary;

namespace Electro.Mock.Data
{
    // "Database" finto in memoria. Va registrato come Singleton: una sola istanza per processo.
    //
    // - I dati iniziali arrivano da MockSeed (sempre gli stessi, con Id fissi).
    // - Le modifiche (register, cambio password, abilita/disabilita...) restano in memoria
    //   finche' l'applicazione non viene riavviata.
    // - Electro.AuthJWT ed Electro.Core sono processi separati: ognuno ha la sua copia,
    //   quindi una modifica fatta su uno non si vede sull'altro.
    public sealed class MockDataStore
    {
        // Le richieste HTTP arrivano in parallelo: ogni lettura/scrittura va fatta dentro lock (Sync).
        public object Sync { get; } = new();

        // Stessi nomi dei DbSet di ElectroContext.
        public List<Utente> Utenti { get; } = [];
        public List<AnagraficaUtente> AnagraficheUtenti { get; } = [];
        public List<DatiPagamentoUtente> DatiPagamentoUtenti { get; } = [];
        public List<TipoImpianto> TipiImpianto { get; } = [];
        public List<Impianto> Impianti { get; } = [];
        public List<TicketAnagrafica> TicketAnagrafiche { get; } = [];
        public List<Materiale> Materiali { get; } = [];
        public List<Ticket> Tickets { get; } = [];
        public List<Operazione> Operazioni { get; } = [];
        public List<MaterialeUtilizzato> MaterialiUtilizzati { get; } = [];
        public List<TicketOperatore> TicketOperatori { get; } = [];
        public List<Pagamento> Pagamenti { get; } = [];

        // Solo per il mock: password in chiaro per Id utente (niente hash/salt).
        public Dictionary<int, string> Password { get; } = [];

        private long _ultimaVersione;
        private int _ultimoMaterialeUtilizzato;

        public MockDataStore()
        {
            MockSeed.Popola(this);
        }

        public byte[] NuovaVersione()
        {
            var versione = new byte[8];
            BinaryPrimitives.WriteInt64BigEndian(versione, ++_ultimaVersione);
            return versione;
        }

        public int NuovoIdMaterialeUtilizzato()
        {
            var ultimoInElenco = MaterialiUtilizzati.Select(m => m.Id).DefaultIfEmpty().Max();
            _ultimoMaterialeUtilizzato = Math.Max(_ultimoMaterialeUtilizzato, ultimoInElenco) + 1;
            return _ultimoMaterialeUtilizzato;
        }
    }
}
