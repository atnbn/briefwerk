# Briefwerk · Digitaler Posteingang

Eine Nachricht enthält das Aktenzeichen **DEMO-1042**. Briefwerk sucht den passenden Vorgang und bietet ihn zur Zuordnung an. Erst ein Klick speichert die Entscheidung. Ohne Aktenzeichen lässt sich der Vorgang manuell auswählen.

**React 19 · TypeScript · ASP.NET Core 10 · Entity Framework Core · PostgreSQL 17**

## Zwei Wege zur Zuordnung

| Text mit Aktenzeichen | Manuelle Auswahl |
| --- | --- |
| ![Offene Nachricht mit Zuordnungsvorschlag](docs/vorschlag.jpg) | ![Offene Nachricht ohne Aktenzeichen](docs/manuell.jpg) |

Die Screenshots zeigen die schmale Ansicht mit Beispieldaten. Auf breiten Bildschirmen stehen Liste und Details nebeneinander.

## Lokal starten

Voraussetzungen sind Docker Compose v2, .NET SDK 10, Node.js 22.13+ mit npm und PowerShell. Die Befehle beginnen jeweils im Projektverzeichnis. Die Ports 5433 und 5123 müssen frei sein.

### 1. Datenbank und API

Für eine neue Datenbank ein eigenes lokales Passwort aus Buchstaben und Zahlen verwenden. Beim Neustart mit demselben Docker-Volume das ursprüngliche Passwort eingeben.

```powershell
$env:POSTGRES_PASSWORD = Read-Host "Lokales Demo-Passwort"
$env:ConnectionStrings__InboxDatabase = "Host=localhost;Port=5433;Database=inbox;Username=inbox;Password=$env:POSTGRES_PASSWORD"
docker compose up -d --wait
dotnet tool restore
dotnet ef database update --project src/Inbox.Api
dotnet run --project src/Inbox.Api --launch-profile http
```

Die Migrationen legen 18 Nachrichten, 18 Vorgänge und sieben Beispielzuordnungen an. Die API ist unter [localhost:5123/messages](http://localhost:5123/messages) erreichbar.

### 2. Oberfläche in einem zweiten Terminal

```powershell
cd src/Inbox.Frontend
npm ci
npm run dev
```

Den von Vite ausgegebenen Link öffnen. Vite leitet Anfragen unter `/api` an Port 5123 weiter.

### 3. Ablauf ausprobieren

1. Nachricht 1 öffnen und den Vorschlag DEMO-1042 übernehmen.
2. Manuell auf DEMO-2057 ändern. Neu laden und die gespeicherte Zuordnung mit dem weiterhin sichtbaren Vorschlag vergleichen.
3. Die Zuordnung entfernen. Nachricht und Vorgang bleiben erhalten.
4. Nachricht 2 hat kein Aktenzeichen. Den Rückruf manuell zuordnen.
5. Zwischen **Alle**, **Offen** und **Zugeordnet** wechseln. Die Suche berücksichtigt den Nachrichtentext und das gespeicherte Aktenzeichen. Nach erfolgreichem Speichern aktualisiert sich der Filter sofort.

## Aufbau und Entscheidungen

- **InboxPage** hält die ausgewählte ID. Die Detailansicht erhält beim Wechsel einen neuen React-Key. Der Hook `useSuggestion` bricht ausstehende Vorschlagsanfragen beim Wechsel ab. Die manuelle Auswahl bleibt auch bei einem Fehler im Vorschlagsdienst verfügbar.
- **CaseMatcher** extrahiert das erste Aktenzeichen im Format DEMO-1234 per Regex. Die API sucht den zugehörigen Vorgang in PostgreSQL. Die Erkennung ist regelbasiert.
- **AssignmentService** ändert das Aktenzeichen mit einem einzelnen UPDATE. So entsteht beim Wechsel keine Lücke zwischen Löschen und Neuanlegen.
- **Grenzen** Die Demo lädt die vollständigen Nachrichten- und Vorgangslisten. Bei größeren Beständen wären serverseitige Suche und Paginierung sinnvoll. Benutzerverwaltung und Versionsprüfung für parallele Änderungen fehlen. Nur mit lokalen Beispieldaten verwenden.

Die Liste enthält pro Nachricht das aktuell gespeicherte Aktenzeichen als `caseNumber` oder `null`. EF Core ermittelt es in derselben SQL-Abfrage. Die Oberfläche lädt die Vorgangsliste einmal beim Öffnen des Posteingangs. Änderungen aus anderen Sitzungen erscheinen nach einem Neuladen.

## API

| Anfrage | Ergebnis |
| --- | --- |
| GET /messages oder /cases | Liste |
| GET /messages/{id}/suggestion | 200 mit suggestedCase oder suggestedCase gleich null, 404 bei fehlender Nachricht |
| GET /messages/{id}/assignment | 200 mit Zuordnung oder 404 |
| POST /messages/{id}/assignment | 201 mit Location-Header bei Erfolg, 409 bei Doppelzuordnung |
| PATCH /messages/{id}/assignment | 204 bei Erfolg, 404 bei fehlender Zuordnung |
| DELETE /messages/{id}/assignment | 204 auch bei bereits entfernter Zuordnung, 404 bei fehlender Nachricht |

POST und PATCH erwarten JSON wie `{"caseNumber":"DEMO-1042"}`. Leere Aktenzeichen ergeben 400, unbekannte Vorgänge 404.

Alle Fehler kommen einheitlich als [ProblemDetails](https://www.rfc-editor.org/rfc/rfc9457) mit `Content-Type: application/problem+json`. Der `title` nennt, was fehlt, etwa „Nachricht nicht gefunden“ oder „Vorgang nicht gefunden“. Das hilft, wenn eine Anfrage aus mehreren Gründen 404 ergeben kann. Die Oberfläche zeigt `detail` als Fehlermeldung an. Unbehandelte Ausnahmen liefern 500 ohne interne Details.

```json
{
  "type": "https://tools.ietf.org/html/rfc9110#section-15.5.5",
  "title": "Vorgang nicht gefunden",
  "status": 404,
  "detail": "Es gibt keinen Vorgang mit dem Aktenzeichen DEMO-9999.",
  "traceId": "00-…"
}
```

## Prüfungen

```powershell
dotnet test tests/Inbox.Core.Tests
dotnet build src/Inbox.Api
cd src/Inbox.Frontend
npm run lint
npm run build
```

### API-Integrationstests

Der Workflow [Briefwerk CI](.github/workflows/ci.yml) baut die .NET-Projekte und das Frontend, führt ESLint und die Unit-Tests aus und prüft die HTTP-Endpunkte mit einer frischen PostgreSQL-17-Datenbank. Er startet bei Push und Pull Request.

Für einen lokalen Testlauf eine eigene leere Datenbank verwenden. In einem separaten PowerShell-Fenster nach dem Setzen der obigen Verbindungsvariablen den Datenbanknamen wechseln. Die Tests erwarten den unveränderten Demobestand und ändern vorübergehend die Zuordnung von Nachricht 2.

```powershell
$env:ConnectionStrings__InboxDatabase = "Host=localhost;Port=5433;Database=briefwerk_test;Username=inbox;Password=$env:POSTGRES_PASSWORD"
dotnet ef database update --project src/Inbox.Api
dotnet run --no-launch-profile --project src/Inbox.Api --urls http://127.0.0.1:5138
```

Im zweiten Terminal vom Projektverzeichnis aus `node --test tests/api.test.mjs` ausführen. Die Tests prüfen unter anderem ungültige Eingaben, Konflikte, den Erhalt der bisherigen Zuordnung bei Fehlern und wiederholtes Entfernen.

Das Projekt entstand als Lernprojekt mit KI-Unterstützung bei Implementierung, Prüfung und Dokumentation.
