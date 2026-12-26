using Inbox.Core;
using Xunit;

namespace Inbox.Core.Tests;

public class CaseMatcherTests
{
    [Fact]
    public void FindCase_ReturnsMatchingCase()
    {
        var caseFiles = new List<CaseFile> { new CaseFile("DEMO-1042", "Zahlungsanfrage") };

        var result = CaseMatcher.FindCase("Mein Aktenzeichen ist DEMO-1042.", caseFiles);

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

    [Theory]
    [InlineData("Mein Zeichen: DEMO-1042.", "DEMO-1042")]
    [InlineData("DEMO-1042 am Anfang", "DEMO-1042")]
    [InlineData("Erst DEMO-1042, dann DEMO-2057", "DEMO-1042")] // das erste gewinnt
    [InlineData("(DEMO-3101)", "DEMO-3101")]
    public void ExtractCaseNumber_FindsFirstCaseNumber(string text, string expected)
    {
        Assert.Equal(expected, CaseMatcher.ExtractCaseNumber(text));
    }

    [Theory]
    [InlineData("")]
    [InlineData("Kein Aktenzeichen hier")]
    [InlineData("DEMO-104")] // zu kurz
    [InlineData("DEMO-10423")] // zu lang
    [InlineData("XDEMO-1042")] // kein Wortanfang
    [InlineData("demo-1042")] // Kleinschreibung wird nicht erkannt
    public void ExtractCaseNumber_ReturnsNull_ForInvalidFormats(string text)
    {
        Assert.Null(CaseMatcher.ExtractCaseNumber(text));
    }
}
