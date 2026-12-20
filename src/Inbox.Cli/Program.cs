using Inbox.Core;

var caseFile = new CaseFile("DEMO-1042", "Zahlungsanfrage");

var caseFiles = new List<CaseFile>
{
    caseFile,
    new CaseFile("DEMO-2057", "Bitte um Rückruf"),
    new CaseFile("DEMO-2058", "Bitte um Geld"),
};

var foundCase = CaseMatcher.FindCase("Bitte rufen Sie mich zurück.", caseFiles);

Console.WriteLine(foundCase?.Title ?? "(keiner)");

var message = new InboxMessage(1, "Mein Aktenzeichen ist DEMO-1042");
