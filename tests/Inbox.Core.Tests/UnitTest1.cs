using Inbox.Core;
using Xunit;

namespace Inbox.Core.Tests;

public class CaseMatcherTests
{
    [Fact]
    public void FindCase_ReturnsMatchingCase()
    {
        // Arrange · Testdaten vorbereiten
        var caseFiles = new List<CaseFile> { new CaseFile("DEMO-1042", "Zahlungsanfrage") };

        // Act · Die Methode aufrufen
        var result = CaseMatcher.FindCase("Mein Aktenzeichen ist DEMO-1042.", caseFiles);

        // Assert · Hier kommt deine Prüfung hin.
        // Erster wert ist die erwartete Nummer
        // Zweiter wert ist die tatsachlich gefundene Nummer
        Assert.Equal("DEMO-1042", result?.Number);
    }

    [Fact]
    public void FindCase_ReturnsNull_WhenCaseDoesNotExist()
    {
        var caseFiles = new List<CaseFile> { new CaseFile("DEMO-1042", "Zahlungsanfrage") };

        var result = CaseMatcher.FindCase("Mein Aktenzeichen ist DEMO-9999.", caseFiles);

        Assert.Null(result);
    }

    [Fact]
    public void FindCase_ReturnsNull_WhenMessageHasNoCaseNumber()
    {
        var caseFiles = new List<CaseFile> { new CaseFile("DEMO-1042", "Zahlungsanfrage") };

        var result = CaseMatcher.FindCase("Bitte rufen Sie mich zurück", caseFiles);

        Assert.Null(result);
    }
}
