using System.Text.RegularExpressions;

namespace Inbox.Core;

public static class CaseMatcher
{
    public static CaseFile? FindCase(string messageText, List<CaseFile> caseFiles)
    {
        var caseNumber = ExtractCaseNumber(messageText);
        if (caseNumber is null)
        {
            return null;
        }
        return caseFiles.FirstOrDefault(item => item.Number == caseNumber);
    }

    public static string? ExtractCaseNumber(string messageText)
    {
        var match = Regex.Match(messageText, @"\bDEMO-[0-9]{4}\b");

        return match.Success ? match.Value : null;
    }
}
