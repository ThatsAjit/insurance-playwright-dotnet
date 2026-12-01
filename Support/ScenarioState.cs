using Microsoft.Playwright;
using Reqnroll;
using TricentisTests.Pages;

namespace TricentisTests.Support;

/// <summary>
/// State shared between step classes within one scenario. Reqnroll's context injection creates
/// a fresh instance per scenario and passes it to every binding class that takes it in its constructor.
/// </summary>
public class ScenarioState
{
    public IPage Page { get; set; } = null!;
    public QuotePage? Quote { get; set; }

    /// <summary>Messages from every JS alert raised during the scenario, most recent last.</summary>
    public List<string> Alerts { get; } = new();

    public QuotePage RequireQuote() => Quote ?? throw new InvalidOperationException("The insurance form has not been opened in this scenario.");

    /// <summary>Single-column table: Reqnroll treats the first row as a header, so include it.</summary>
    public static List<string> Column(DataTable table)
    {
        var list = new List<string> { table.Header.First() };
        list.AddRange(table.Rows.Select(r => r[0]));
        return list;
    }

    /// <summary>Two-column key/value table: Reqnroll treats the first row as a header, so include it.</summary>
    public static Dictionary<string, string> KeyValues(DataTable table)
    {
        var map = table.Rows.ToDictionary(r => r[0], r => r[1]);
        map[table.Header.ElementAt(0)] = table.Header.ElementAt(1);
        return map;
    }
}
