using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Inbox.Api.Migrations
{
    /// <inheritdoc />
    public partial class ExpandDemo : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Cases",
                columns: new[] { "Number", "Title" },
                values: new object[,]
                {
                    { "DEMO-3101", "Adressänderung" },
                    { "DEMO-3102", "Fristverlängerung" },
                    { "DEMO-3103", "Vertragskopie" },
                    { "DEMO-3104", "Ratenzahlung" },
                    { "DEMO-3105", "Eingangsbestätigung" },
                    { "DEMO-3106", "Terminverschiebung" },
                    { "DEMO-3107", "Fehlende Anlage" },
                    { "DEMO-3108", "Vollmacht" },
                    { "DEMO-3109", "Rechnungsprüfung" },
                    { "DEMO-3110", "Statusanfrage" },
                    { "DEMO-3111", "Namensänderung" },
                    { "DEMO-3112", "Widerruf" },
                    { "DEMO-3113", "Bescheinigung" },
                    { "DEMO-3114", "Erstattung" },
                    { "DEMO-3115", "Liefernachweis" },
                    { "DEMO-3116", "Abschlussbestätigung" }
                });

            migrationBuilder.InsertData(
                table: "Messages",
                columns: new[] { "Id", "Text" },
                values: new object[,]
                {
                    { 3, "Ich bin umgezogen. Bitte aktualisieren Sie die Anschrift für DEMO-3101." },
                    { 4, "Zu DEMO-3102 benötige ich zwei weitere Wochen für die Unterlagen." },
                    { 5, "Könnten Sie mir bitte eine Kopie meines Vertrags zusenden?" },
                    { 6, "Ist eine Zahlung in drei Raten möglich? Mein Zeichen lautet DEMO-3104." },
                    { 7, "Bitte bestätigen Sie den Eingang der Dokumente zu DEMO-3105." },
                    { 8, "Den Termin am Freitag kann ich leider nicht wahrnehmen." },
                    { 9, "Bei Ihrem Schreiben zu DEMO-3107 fehlt die zweite Anlage." },
                    { 10, "Die unterschriebene Vollmacht für DEMO-3108 reiche ich hiermit nach." },
                    { 11, "Die Rechnung zu DEMO-3109 enthält die Versandkosten doppelt." },
                    { 12, "Wie weit ist die Bearbeitung meines Antrags?" },
                    { 13, "Für DEMO-3111 möchte ich eine Namensänderung melden. Welche Nachweise brauchen Sie?" },
                    { 14, "Hiermit widerrufe ich meinen Antrag mit dem Zeichen DEMO-3112." },
                    { 15, "Ich benötige eine Bescheinigung für meine Unterlagen." },
                    { 16, "Wann wird die Gutschrift zu DEMO-3114 überwiesen?" },
                    { 17, "Der angegebene Vorgang DEMO-9999 lässt sich im Portal nicht öffnen." },
                    { 18, "Vielen Dank. Bitte bestätigen Sie den Abschluss von DEMO-3116." }
                });

            migrationBuilder.InsertData(
                table: "Assignments",
                columns: new[] { "MessageId", "CaseNumber" },
                values: new object[,]
                {
                    { 4, "DEMO-3102" },
                    { 5, "DEMO-3103" },
                    { 8, "DEMO-3106" },
                    { 11, "DEMO-3109" },
                    { 14, "DEMO-3112" },
                    { 16, "DEMO-3114" },
                    { 18, "DEMO-3116" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Assignments",
                keyColumn: "MessageId",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Assignments",
                keyColumn: "MessageId",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Assignments",
                keyColumn: "MessageId",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Assignments",
                keyColumn: "MessageId",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "Assignments",
                keyColumn: "MessageId",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "Assignments",
                keyColumn: "MessageId",
                keyValue: 16);

            migrationBuilder.DeleteData(
                table: "Assignments",
                keyColumn: "MessageId",
                keyValue: 18);

            migrationBuilder.DeleteData(
                table: "Cases",
                keyColumn: "Number",
                keyValue: "DEMO-3101");

            migrationBuilder.DeleteData(
                table: "Cases",
                keyColumn: "Number",
                keyValue: "DEMO-3104");

            migrationBuilder.DeleteData(
                table: "Cases",
                keyColumn: "Number",
                keyValue: "DEMO-3105");

            migrationBuilder.DeleteData(
                table: "Cases",
                keyColumn: "Number",
                keyValue: "DEMO-3107");

            migrationBuilder.DeleteData(
                table: "Cases",
                keyColumn: "Number",
                keyValue: "DEMO-3108");

            migrationBuilder.DeleteData(
                table: "Cases",
                keyColumn: "Number",
                keyValue: "DEMO-3110");

            migrationBuilder.DeleteData(
                table: "Cases",
                keyColumn: "Number",
                keyValue: "DEMO-3111");

            migrationBuilder.DeleteData(
                table: "Cases",
                keyColumn: "Number",
                keyValue: "DEMO-3113");

            migrationBuilder.DeleteData(
                table: "Cases",
                keyColumn: "Number",
                keyValue: "DEMO-3115");

            migrationBuilder.DeleteData(
                table: "Messages",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Messages",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Messages",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Messages",
                keyColumn: "Id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "Messages",
                keyColumn: "Id",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "Messages",
                keyColumn: "Id",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "Messages",
                keyColumn: "Id",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "Messages",
                keyColumn: "Id",
                keyValue: 15);

            migrationBuilder.DeleteData(
                table: "Messages",
                keyColumn: "Id",
                keyValue: 17);

            migrationBuilder.DeleteData(
                table: "Cases",
                keyColumn: "Number",
                keyValue: "DEMO-3102");

            migrationBuilder.DeleteData(
                table: "Cases",
                keyColumn: "Number",
                keyValue: "DEMO-3103");

            migrationBuilder.DeleteData(
                table: "Cases",
                keyColumn: "Number",
                keyValue: "DEMO-3106");

            migrationBuilder.DeleteData(
                table: "Cases",
                keyColumn: "Number",
                keyValue: "DEMO-3109");

            migrationBuilder.DeleteData(
                table: "Cases",
                keyColumn: "Number",
                keyValue: "DEMO-3112");

            migrationBuilder.DeleteData(
                table: "Cases",
                keyColumn: "Number",
                keyValue: "DEMO-3114");

            migrationBuilder.DeleteData(
                table: "Cases",
                keyColumn: "Number",
                keyValue: "DEMO-3116");

            migrationBuilder.DeleteData(
                table: "Messages",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Messages",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Messages",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Messages",
                keyColumn: "Id",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "Messages",
                keyColumn: "Id",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "Messages",
                keyColumn: "Id",
                keyValue: 16);

            migrationBuilder.DeleteData(
                table: "Messages",
                keyColumn: "Id",
                keyValue: 18);
        }
    }
}
