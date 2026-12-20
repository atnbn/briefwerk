using Inbox.Api.Data.Entities;
using Microsoft.EntityFrameworkCore;

namespace Inbox.Api.Data;

internal static class DemoData
{
    internal static void AddExamples(this ModelBuilder model)
    {
        model.Entity<MessageEntity>().HasData(
            new MessageEntity { Id = 3, Text = "Ich bin umgezogen. Bitte aktualisieren Sie die Anschrift für DEMO-3101." },
            new MessageEntity { Id = 4, Text = "Zu DEMO-3102 benötige ich zwei weitere Wochen für die Unterlagen." },
            new MessageEntity { Id = 5, Text = "Könnten Sie mir bitte eine Kopie meines Vertrags zusenden?" },
            new MessageEntity { Id = 6, Text = "Ist eine Zahlung in drei Raten möglich? Mein Zeichen lautet DEMO-3104." },
            new MessageEntity { Id = 7, Text = "Bitte bestätigen Sie den Eingang der Dokumente zu DEMO-3105." },
            new MessageEntity { Id = 8, Text = "Den Termin am Freitag kann ich leider nicht wahrnehmen." },
            new MessageEntity { Id = 9, Text = "Bei Ihrem Schreiben zu DEMO-3107 fehlt die zweite Anlage." },
            new MessageEntity { Id = 10, Text = "Die unterschriebene Vollmacht für DEMO-3108 reiche ich hiermit nach." },
            new MessageEntity { Id = 11, Text = "Die Rechnung zu DEMO-3109 enthält die Versandkosten doppelt." },
            new MessageEntity { Id = 12, Text = "Wie weit ist die Bearbeitung meines Antrags?" },
            new MessageEntity { Id = 13, Text = "Für DEMO-3111 möchte ich eine Namensänderung melden. Welche Nachweise brauchen Sie?" },
            new MessageEntity { Id = 14, Text = "Hiermit widerrufe ich meinen Antrag mit dem Zeichen DEMO-3112." },
            new MessageEntity { Id = 15, Text = "Ich benötige eine Bescheinigung für meine Unterlagen." },
            new MessageEntity { Id = 16, Text = "Wann wird die Gutschrift zu DEMO-3114 überwiesen?" },
            new MessageEntity { Id = 17, Text = "Der angegebene Vorgang DEMO-9999 lässt sich im Portal nicht öffnen." },
            new MessageEntity { Id = 18, Text = "Vielen Dank. Bitte bestätigen Sie den Abschluss von DEMO-3116." }
        );
        model.Entity<CaseEntity>().HasData(
            new CaseEntity { Number = "DEMO-3101", Title = "Adressänderung" },
            new CaseEntity { Number = "DEMO-3102", Title = "Fristverlängerung" },
            new CaseEntity { Number = "DEMO-3103", Title = "Vertragskopie" },
            new CaseEntity { Number = "DEMO-3104", Title = "Ratenzahlung" },
            new CaseEntity { Number = "DEMO-3105", Title = "Eingangsbestätigung" },
            new CaseEntity { Number = "DEMO-3106", Title = "Terminverschiebung" },
            new CaseEntity { Number = "DEMO-3107", Title = "Fehlende Anlage" },
            new CaseEntity { Number = "DEMO-3108", Title = "Vollmacht" },
            new CaseEntity { Number = "DEMO-3109", Title = "Rechnungsprüfung" },
            new CaseEntity { Number = "DEMO-3110", Title = "Statusanfrage" },
            new CaseEntity { Number = "DEMO-3111", Title = "Namensänderung" },
            new CaseEntity { Number = "DEMO-3112", Title = "Widerruf" },
            new CaseEntity { Number = "DEMO-3113", Title = "Bescheinigung" },
            new CaseEntity { Number = "DEMO-3114", Title = "Erstattung" },
            new CaseEntity { Number = "DEMO-3115", Title = "Liefernachweis" },
            new CaseEntity { Number = "DEMO-3116", Title = "Abschlussbestätigung" }
        );
        model.Entity<AssignmentEntity>().HasData(
            new AssignmentEntity { MessageId = 4, CaseNumber = "DEMO-3102" },
            new AssignmentEntity { MessageId = 5, CaseNumber = "DEMO-3103" },
            new AssignmentEntity { MessageId = 8, CaseNumber = "DEMO-3106" },
            new AssignmentEntity { MessageId = 11, CaseNumber = "DEMO-3109" },
            new AssignmentEntity { MessageId = 14, CaseNumber = "DEMO-3112" },
            new AssignmentEntity { MessageId = 16, CaseNumber = "DEMO-3114" },
            new AssignmentEntity { MessageId = 18, CaseNumber = "DEMO-3116" }
        );
    }
}
