using System.Globalization;

namespace L4D2PlayStats.UnitTest.Helpers;

/// <summary>Switches the current culture for the duration of a test and puts the previous one back when disposed.</summary>
public sealed class CultureScope : IDisposable
{
    private readonly CultureInfo _previousCulture = CultureInfo.CurrentCulture;

    public CultureScope(string cultureName)
    {
        CultureInfo.CurrentCulture = new CultureInfo(cultureName);
    }

    public void Dispose()
    {
        CultureInfo.CurrentCulture = _previousCulture;
    }
}
