namespace Electro.Domain.Shared
{
    public record VistaTicket(bool NoteOperazioni, bool PrezziDaConfermare, bool Pagamenti, bool AutorePagamenti)
    {
        public static readonly VistaTicket Ufficio = new(NoteOperazioni: true, PrezziDaConfermare: true, Pagamenti: true, AutorePagamenti: true);

        public static readonly VistaTicket Tecnico = new(NoteOperazioni: true, PrezziDaConfermare: true, Pagamenti: false, AutorePagamenti: false);

        public static readonly VistaTicket Cliente = new(NoteOperazioni: false, PrezziDaConfermare: false, Pagamenti: true, AutorePagamenti: false);
    }
}
