using Electro.Domain.Entities;
using Electro.Domain.Models;
using Electro.Domain.Shared;

namespace Electro.Mock.Data
{
    // Dati finti, fissi e coerenti tra loro: gli Id non cambiano tra un avvio e l'altro,
    // quindi Electro.AuthJWT ed Electro.Core vedono gli stessi utenti con gli stessi Id.
    //
    // Credenziali di login (stessa password per tutti): PasswordComune, qui sotto
    //
    //   Id  Email                        Ruolo        Abilitato
    //   1   owner@example.com            Owner        si
    //   2   admin@example.com            Admin        si
    //   3   tecnico1@example.com         Technician   si
    //   4   tecnico2@example.com         Technician   si
    //   5   mario.rossi@example.com      User         si
    //   6   giulia.bianchi@example.com   User         si
    //   7   luca.verdi@example.com       User         NO
    //   8   anna.neri@example.com        User         NO
    public static class MockSeed
    {
        public const string PasswordComune = "string";

        public static readonly CoordinateBancarie Coordinate = CoordinateBancarie.Da("ASI (conto di prova)", "IT30L0000000000000000000000");

        public static void Popola(MockDataStore db)
        {
            AggiungiUtenti(db);
            AggiungiCataloghi(db);
            AggiungiImpianti(db);
            AggiungiTicket(db);
            CollegaRelazioni(db);
        }

        // ------------------------------------------------------------------
        // Utenti, anagrafiche e dati di pagamento
        // ------------------------------------------------------------------
        private static void AggiungiUtenti(MockDataStore db)
        {
            AggiungiUtente(db, 1, "owner@example.com", Ruolo.Owner, true, "Marco", "Ferri", "+39 333 000 0001", "Via Roma 1", "Ariano Irpino", "83031", "AV");
            AggiungiUtente(db, 2, "admin@example.com", Ruolo.Admin, true, "Laura", "Conti", "+39 333 000 0002", "Corso Vittorio Emanuele 20", "Avellino", "83100", "AV");
            AggiungiUtente(db, 3, "tecnico1@example.com", Ruolo.Tech, true, "Paolo", "Greco", "+39 333 000 0003", "Via Cardito 8", "Ariano Irpino", "83031", "AV");
            AggiungiUtente(db, 4, "tecnico2@example.com", Ruolo.Tech, true, "Simone", "Russo", "+39 333 000 0004", "Via Mazzini 15", "Benevento", "82100", "BN");
            AggiungiUtente(db, 5, "mario.rossi@example.com", Ruolo.User, true, "Mario", "Rossi", "+39 333 000 0005", "Via Garibaldi 12", "Ariano Irpino", "83031", "AV", "RSSMRA80A01H501U");
            AggiungiUtente(db, 6, "giulia.bianchi@example.com", Ruolo.User, true, "Giulia", "Bianchi", "+39 333 000 0006", "Via Nazionale 44", "Grottaminarda", "83035", "AV");
            AggiungiUtente(db, 7, "luca.verdi@example.com", Ruolo.User, false, "Luca", "Verdi", "+39 333 000 0007", "Via dei Mille 3", "Napoli", "80121", "NA");
            AggiungiUtente(db, 8, "anna.neri@example.com", Ruolo.User, false, "Anna", "Neri", "+39 333 000 0008", "Lungomare Trieste 30", "Salerno", "84121", "SA");

            db.DatiPagamentoUtenti.Add(new DatiPagamentoUtente
            {
                Id = 1,
                UtenteId = 5,
                IndirizzoFatturazione = "Via Garibaldi 12",
                CittaFatturazione = "Ariano Irpino",
                CapFatturazione = "83031",
                ProvinciaFatturazione = "AV",
                CodiceFiscaleFatturazione = "RSSMRA80A01H501U",
                Iban = "IT60X0542811101000000123456",
                RowVersion = db.NuovaVersione()
            });

            db.DatiPagamentoUtenti.Add(new DatiPagamentoUtente
            {
                Id = 2,
                UtenteId = 6,
                RagioneSociale = "Bianchi Arredamenti S.r.l.",
                IndirizzoFatturazione = "Via Nazionale 44",
                CittaFatturazione = "Grottaminarda",
                CapFatturazione = "83035",
                ProvinciaFatturazione = "AV",
                PartitaIvaFatturazione = "01234567890",
                Pec = "bianchi.arredamenti@pec.example.com",
                CodiceSdi = "0000000",
                RowVersion = db.NuovaVersione()
            });
        }

        private static void AggiungiUtente(
            MockDataStore db, int id, string email, string ruolo, bool abilitato,
            string nome, string cognome, string telefono,
            string indirizzo, string citta, string cap, string provincia,
            string? codiceFiscale = null)
        {
            db.Utenti.Add(new Utente
            {
                Id = id,
                Email = email,
                Role = ruolo,
                IsEnabled = abilitato
            });

            db.Password[id] = PasswordComune;

            db.AnagraficheUtenti.Add(new AnagraficaUtente
            {
                Id = id,
                UtenteId = id,
                Nome = nome,
                Cognome = cognome,
                Telefono = telefono,
                Indirizzo = indirizzo,
                Citta = citta,
                Cap = cap,
                Provincia = provincia,
                CodiceFiscale = codiceFiscale,
                DataCreazione = Data(2025, 1, 10),
                RowVersion = db.NuovaVersione()
            });
        }

        // ------------------------------------------------------------------
        // Cataloghi: tipi impianto, tipologie ticket, materiali
        // ------------------------------------------------------------------
        private static void AggiungiCataloghi(MockDataStore db)
        {
            db.TipiImpianto.AddRange(
            [
                new TipoImpianto { Id = 1, Nome = "Fotovoltaico", Descrizione = "Produzione di energia da pannelli solari" },
                new TipoImpianto { Id = 2, Nome = "Elettrico civile", Descrizione = "Impianto elettrico residenziale o commerciale" },
                new TipoImpianto { Id = 3, Nome = "Antintrusione", Descrizione = "Allarme e videosorveglianza" },
                new TipoImpianto { Id = 4, Nome = "Domotica", Descrizione = "Automazione e controllo smart di luci e tapparelle" },
                new TipoImpianto { Id = 5, Nome = "Citofonia", Descrizione = "Citofoni e videocitofoni", IsAttivo = false }
            ]);

            db.TicketAnagrafiche.AddRange(
            [
                new TicketAnagrafica { Id = 1, Nome = "Installazione", Descrizione = "Nuova installazione di un impianto" },
                new TicketAnagrafica { Id = 2, Nome = "Manutenzione ordinaria", Descrizione = "Controllo periodico programmato" },
                new TicketAnagrafica { Id = 3, Nome = "Guasto", Descrizione = "Intervento su malfunzionamento" },
                new TicketAnagrafica { Id = 4, Nome = "Sopralluogo", Descrizione = "Verifica preliminare presso il cliente" }
            ]);

            db.Materiali.AddRange(
            [
                new Materiale { Id = 1, Codice = "CAV-FG16-2.5", Nome = "Cavo FG16OR16 3G2,5", PrezzoUnitario = 1.85m, UnitaMisura = "m" },
                new Materiale { Id = 2, Codice = "INT-MT-16A", Nome = "Interruttore magnetotermico 16A", PrezzoUnitario = 12.40m },
                new Materiale { Id = 3, Codice = "PAN-FV-410", Nome = "Pannello fotovoltaico 410W", PrezzoUnitario = 165.00m },
                new Materiale { Id = 4, Codice = "INV-IBR-5KW", Nome = "Inverter ibrido 5kW", PrezzoUnitario = 1150.00m },
                new Materiale { Id = 5, Codice = "SEN-PIR", Nome = "Sensore di movimento PIR", PrezzoUnitario = 28.90m },
                new Materiale { Id = 6, Codice = "REL-PP", Nome = "Rele' passo-passo", Descrizione = "Fuori produzione", PrezzoUnitario = 9.50m, IsAttivo = false }
            ]);

            foreach (var materiale in db.Materiali)
            {
                materiale.RowVersion = db.NuovaVersione();
            }
        }

        // ------------------------------------------------------------------
        // Impianti dei clienti
        // ------------------------------------------------------------------
        private static void AggiungiImpianti(MockDataStore db)
        {
            db.Impianti.AddRange(
            [
                new Impianto
                {
                    Id = 1, Nome = "Fotovoltaico tetto", Descrizione = "12 pannelli da 410W con inverter ibrido",
                    IndirizzoInstallazione = "Via Garibaldi 12, Ariano Irpino", DataInstallazione = Data(2025, 6, 12),
                    Stato = StatoImpianto.Attivo, TipoImpiantoId = 1, ProprietarioId = 5
                },
                new Impianto
                {
                    Id = 2, Nome = "Impianto elettrico appartamento",
                    IndirizzoInstallazione = "Via Garibaldi 12, Ariano Irpino", DataInstallazione = Data(2024, 11, 3),
                    Stato = StatoImpianto.Attivo, TipoImpiantoId = 2, ProprietarioId = 5
                },
                new Impianto
                {
                    Id = 3, Nome = "Antifurto showroom", Descrizione = "Da installare dopo il sopralluogo",
                    IndirizzoInstallazione = "Via Nazionale 44, Grottaminarda", DataInstallazione = Data(2026, 10, 20),
                    Stato = StatoImpianto.Bozza, TipoImpiantoId = 3, ProprietarioId = 6
                },
                new Impianto
                {
                    Id = 4, Nome = "Domotica uffici", Descrizione = "Luci e tapparelle gestite da app",
                    IndirizzoInstallazione = "Via Nazionale 44, Grottaminarda", DataInstallazione = Data(2025, 2, 18),
                    Stato = StatoImpianto.Attivo, TipoImpiantoId = 4, ProprietarioId = 6
                },
                new Impianto
                {
                    Id = 5, Nome = "Fotovoltaico capannone", Descrizione = "Impianto rimosso, cliente perso",
                    IndirizzoInstallazione = "Via dei Mille 3, Napoli", DataInstallazione = Data(2022, 4, 7),
                    Stato = StatoImpianto.Dismesso, TipoImpiantoId = 1, ProprietarioId = 7
                }
            ]);

            foreach (var impianto in db.Impianti)
            {
                impianto.RowVersion = db.NuovaVersione();
            }
        }

        // ------------------------------------------------------------------
        // Ticket, operatori assegnati, operazioni e materiali utilizzati
        // ------------------------------------------------------------------
        private static void AggiungiTicket(MockDataStore db)
        {
            db.Tickets.AddRange(
            [
                // Installazione completata e pagata.
                // Totale = materiali 3202,00 (12x165 + 40x1,80 + 1x1150) + manodopera 1350,00
                new Ticket
                {
                    Id = 1, Codice = "TCK-2025-0001", TicketAnagraficaId = 1, ImpiantoId = 1, UtenteCreatoreId = 5,
                    DataCreazione = Data(2025, 5, 20), DataChiusura = Data(2025, 6, 12),
                    Stato = StatoTicket.Completo,
                    StatoPagamento = StatoPagamento.Pagato, MetodoPagamento = MetodoPagamento.Bonifico,
                    DataPagamento = Data(2025, 6, 20), ImportoTotale = 4552.00m, ImportoPagato = 4552.00m,
                    DataConfermaImporto = Data(2025, 6, 13)
                },
                // Manutenzione in corso: un'operazione iniziata ma non completata.
                new Ticket
                {
                    Id = 2, Codice = "TCK-2026-0002", TicketAnagraficaId = 2, ImpiantoId = 2, UtenteCreatoreId = 5,
                    DataCreazione = Data(2026, 11, 28), Stato = StatoTicket.InEvasione,
                    Note = "Controllo annuale del quadro elettrico"
                },
                // Guasto appena aperto: nessun operatore assegnato.
                new Ticket
                {
                    Id = 3, Codice = "TCK-2026-0003", TicketAnagraficaId = 3, ImpiantoId = 4, UtenteCreatoreId = 6,
                    DataCreazione = Data(2026, 12, 8), Stato = StatoTicket.Pending,
                    Note = "Le tapparelle del secondo piano non rispondono ai comandi dall'app"
                },
                // Sopralluogo annullato dal cliente.
                new Ticket
                {
                    Id = 4, Codice = "TCK-2026-0004", TicketAnagraficaId = 4, ImpiantoId = 3, UtenteCreatoreId = 6,
                    DataCreazione = Data(2026, 10, 1), DataChiusura = Data(2026, 10, 3),
                    Stato = StatoTicket.Annullato, Note = "Annullato su richiesta del cliente"
                },
                // Guasto risolto, pagato solo in parte.
                // Totale = materiali 12,40 + manodopera 120,00
                new Ticket
                {
                    Id = 5, Codice = "TCK-2026-0005", TicketAnagraficaId = 3, ImpiantoId = 1, UtenteCreatoreId = 5,
                    DataCreazione = Data(2026, 9, 12), DataChiusura = Data(2026, 9, 14),
                    Stato = StatoTicket.Completo,
                    StatoPagamento = StatoPagamento.PagatoParziale, MetodoPagamento = MetodoPagamento.Contanti,
                    DataPagamento = Data(2026, 9, 14), ImportoTotale = 132.40m, ImportoPagato = 100.00m,
                    DataConfermaImporto = Data(2026, 9, 14)
                }
            ]);

            foreach (var ticket in db.Tickets)
            {
                ticket.RowVersion = db.NuovaVersione();
            }

            db.TicketOperatori.AddRange(
            [
                new TicketOperatore { TicketId = 1, UtenteId = 3, IsResponsabilePrincipale = true, DataAssegnazione = Data(2025, 5, 21) },
                new TicketOperatore { TicketId = 1, UtenteId = 4, DataAssegnazione = Data(2025, 5, 21) },
                new TicketOperatore { TicketId = 2, UtenteId = 4, IsResponsabilePrincipale = true, DataAssegnazione = Data(2026, 11, 29) },
                new TicketOperatore { TicketId = 5, UtenteId = 3, IsResponsabilePrincipale = true, DataAssegnazione = Data(2026, 9, 13) }
            ]);

            db.Pagamenti.AddRange(
            [
                new Pagamento { Id = 1, TicketId = 1, Importo = 4552.00m, Metodo = MetodoPagamento.Bonifico, Data = Data(2025, 6, 20), DataRegistrazione = Data(2025, 6, 20), RegistratoDaId = 2 },
                new Pagamento { Id = 2, TicketId = 5, Importo = 100.00m, Metodo = MetodoPagamento.Contanti, Data = Data(2026, 9, 14), DataRegistrazione = Data(2026, 9, 14), RegistratoDaId = 2 }
            ]);

            db.Operazioni.AddRange(
            [
                new Operazione
                {
                    Id = 1, TicketId = 1, Descrizione = "Posa pannelli e cablaggio stringhe",
                    DataIntervento = Data(2025, 6, 10), DataCompletamento = Data(2025, 6, 10), CostoManodopera = 900.00m
                },
                new Operazione
                {
                    Id = 2, TicketId = 1, Descrizione = "Installazione inverter e collaudo",
                    DataIntervento = Data(2025, 6, 12), DataCompletamento = Data(2025, 6, 12), CostoManodopera = 450.00m
                },
                new Operazione
                {
                    Id = 3, TicketId = 2, Descrizione = "Verifica quadro elettrico e differenziali",
                    DataIntervento = Data(2026, 12, 5), Note = "Da completare: manca la prova dei differenziali"
                },
                new Operazione
                {
                    Id = 4, TicketId = 5, Descrizione = "Sostituzione magnetotermico guasto",
                    DataIntervento = Data(2026, 9, 14), DataCompletamento = Data(2026, 9, 14), CostoManodopera = 120.00m
                }
            ]);

            foreach (var operazione in db.Operazioni)
            {
                operazione.RowVersion = db.NuovaVersione();
            }

            db.MaterialiUtilizzati.AddRange(
            [
                new MaterialeUtilizzato { Id = 1, OperazioneId = 1, MaterialeId = 3, Quantita = 12m, PrezzoUnitarioStorico = 165.00m },
                // Prezzo storico diverso dal listino attuale (1,85): il cavo e' stato pagato 1,80 al metro.
                new MaterialeUtilizzato { Id = 2, OperazioneId = 1, MaterialeId = 1, Quantita = 40m, PrezzoUnitarioStorico = 1.80m },
                new MaterialeUtilizzato { Id = 3, OperazioneId = 2, MaterialeId = 4, Quantita = 1m, PrezzoUnitarioStorico = 1150.00m },
                new MaterialeUtilizzato { Id = 4, OperazioneId = 4, MaterialeId = 2, Quantita = 1m, PrezzoUnitarioStorico = 12.40m }
            ]);
        }

        // ------------------------------------------------------------------
        // Collega le navigation property usando le FK, come farebbe EF con Include:
        // cosi' i servizi mock possono usare utente.AnagraficaUtente, ticket.Impianto, ecc.
        // ------------------------------------------------------------------
        private static void CollegaRelazioni(MockDataStore db)
        {
            var utenti = db.Utenti.ToDictionary(u => u.Id);

            foreach (var anagrafica in db.AnagraficheUtenti)
            {
                anagrafica.Utente = utenti[anagrafica.UtenteId];
                anagrafica.Utente.AnagraficaUtente = anagrafica;
            }

            foreach (var pagamento in db.DatiPagamentoUtenti)
            {
                pagamento.Utente = utenti[pagamento.UtenteId];
                pagamento.Utente.DatiPagamentoUtente = pagamento;
            }

            var tipiImpianto = db.TipiImpianto.ToDictionary(t => t.Id);

            foreach (var impianto in db.Impianti)
            {
                impianto.TipoImpianto = tipiImpianto[impianto.TipoImpiantoId];
                impianto.TipoImpianto.Impianti.Add(impianto);

                impianto.Proprietario = utenti[impianto.ProprietarioId];
                impianto.Proprietario.Impianti.Add(impianto);
            }

            var impianti = db.Impianti.ToDictionary(i => i.Id);
            var tipologieTicket = db.TicketAnagrafiche.ToDictionary(t => t.Id);

            foreach (var ticket in db.Tickets)
            {
                ticket.TicketAnagrafica = tipologieTicket[ticket.TicketAnagraficaId];
                ticket.TicketAnagrafica.Ticket.Add(ticket);

                ticket.Impianto = impianti[ticket.ImpiantoId];
                ticket.Impianto.Ticket.Add(ticket);

                ticket.UtenteCreatore = utenti[ticket.UtenteCreatoreId];
                ticket.UtenteCreatore.TicketCreati.Add(ticket);
            }

            var tickets = db.Tickets.ToDictionary(t => t.Id);

            foreach (var assegnazione in db.TicketOperatori)
            {
                assegnazione.Ticket = tickets[assegnazione.TicketId];
                assegnazione.Ticket.Operatori.Add(assegnazione);

                assegnazione.Utente = utenti[assegnazione.UtenteId];
                assegnazione.Utente.TicketAssegnati.Add(assegnazione);
            }

            foreach (var pagamento in db.Pagamenti)
            {
                pagamento.Ticket = tickets[pagamento.TicketId];
                pagamento.Ticket.Pagamenti.Add(pagamento);

                pagamento.RegistratoDa = db.Utenti.Find(u => u.Id == pagamento.RegistratoDaId);
                pagamento.RegistratoDa?.PagamentiRegistrati.Add(pagamento);
            }

            foreach (var operazione in db.Operazioni)
            {
                operazione.Ticket = tickets[operazione.TicketId];
                operazione.Ticket.Operazioni.Add(operazione);
            }

            var operazioni = db.Operazioni.ToDictionary(o => o.Id);
            var materiali = db.Materiali.ToDictionary(m => m.Id);

            foreach (var utilizzo in db.MaterialiUtilizzati)
            {
                utilizzo.Operazione = operazioni[utilizzo.OperazioneId];
                utilizzo.Operazione.MaterialiUtilizzati.Add(utilizzo);

                utilizzo.Materiale = materiali[utilizzo.MaterialeId];
                utilizzo.Materiale.MaterialiUtilizzati.Add(utilizzo);
            }
        }

        private static DateTime Data(int anno, int mese, int giorno) =>
            new(anno, mese, giorno, 9, 0, 0, DateTimeKind.Utc);
    }
}
