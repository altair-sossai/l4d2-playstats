using System.Text;

namespace L4D2PlayStats.UnitTest.Helpers;

/// <summary>The complete statistics file embedded in the tests.</summary>
public static class SampleFile
{
    private const string ResourceName = "L4D2PlayStats.UnitTest.Statistics.2023-02-04_03-13_0011_c8m1_apartment.txt";

    public static string Content()
    {
        using var stream = typeof(SampleFile).Assembly.GetManifestResourceStream(ResourceName)!;
        using var streamReader = new StreamReader(stream, Encoding.UTF8);

        return streamReader.ReadToEnd();
    }

    public static Statistics Read()
    {
        return new Statistics(Content());
    }
}
