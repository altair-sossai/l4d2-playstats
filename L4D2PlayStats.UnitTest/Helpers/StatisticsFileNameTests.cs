using L4D2PlayStats.Helpers;

namespace L4D2PlayStats.UnitTest.Helpers;

[TestClass]
public class StatisticsFileNameTests
{
    [TestMethod]
    [DataRow("pt-BR")]
    [DataRow("th-TH")]
    [DataRow("fa-IR")]
    public void TheDateTheRoundAndTheMapAreReadInAnyCulture(string cultureName)
    {
        using var _ = new CultureScope(cultureName);

        const string fileName = "2023-02-04_03-13_0011_c8m1_apartment.txt";

        Assert.IsTrue(StatisticsFileName.TryParse(fileName, out var parsed));
        Assert.AreEqual(new DateTime(2023, 2, 4, 3, 13, 0), parsed!.When);
        Assert.AreEqual(11, parsed.Round);
        Assert.AreEqual("c8m1_apartment", parsed.MapName);
        Assert.AreEqual(fileName, parsed.ToString());
    }

    [TestMethod]
    [DataRow(null)]
    [DataRow("")]
    [DataRow("readme.txt")]
    [DataRow("2023-02-04_03-13_0011_c8m1_apartment.log")]
    [DataRow("2023-02-04_03-13_0011_.txt")]
    [DataRow("2023-02-04_03-13_11_c8m1_apartment.txt")]
    [DataRow("2023-13-04_03-13_0011_c8m1_apartment.txt")]
    [DataRow("2023-02-30_03-13_0011_c8m1_apartment.txt")]
    [DataRow("2023-02-04_24-00_0011_c8m1_apartment.txt")]
    [DataRow("2023-02-04_03-60_0011_c8m1_apartment.txt")]
    [DataRow("0000-02-04_03-13_0011_c8m1_apartment.txt")]
    [DataRow("../2023-02-04_03-13_0011_c8m1_apartment.txt")]
    public void AnyOtherNameIsRefused(string? fileName)
    {
        Assert.IsFalse(StatisticsFileName.TryParse(fileName, out var parsed));
        Assert.IsNull(parsed);
    }
}
