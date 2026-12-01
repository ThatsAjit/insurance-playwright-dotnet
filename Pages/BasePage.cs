using Microsoft.Playwright;

namespace TricentisTests.Pages;

public abstract class BasePage
{
    protected BasePage(IPage page)
    {
        Page = page;
    }

    public IPage Page { get; }

    public string Url => Page.Url;
}
