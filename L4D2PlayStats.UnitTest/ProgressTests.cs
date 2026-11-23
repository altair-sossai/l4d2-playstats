using L4D2PlayStats.UnitTest.Helpers;

namespace L4D2PlayStats.UnitTest;

[TestClass]
public class ProgressTests
{
    [TestMethod]
    public void GivenValidLineShouldBeAbleToExtractValues()
    {
        const string line = "0;A;0;400;11629.93;7333.72;9998.64;9998.64;7277.55;8428.84;8428.84;7926.63;9998.64;";

        var progress = new Progress(line);

        Assert.AreEqual(0, progress.Round);
        Assert.AreEqual('A', progress.Team);
        Assert.AreEqual(0, progress.Survived);
        Assert.AreEqual(400, progress.MaxCompletionScore);
        Assert.AreEqual(11629.93m, progress.MaxFlowDist);

        Assert.IsNotNull(progress.Flows);
        Assert.HasCount(4, progress.Flows);

        var flows = progress.Flows;

        Assert.AreEqual(7333.72m, flows[0].FarFlowDist);
        Assert.AreEqual(9998.64m, flows[0].CurFlowDist);

        Assert.AreEqual(9998.64m, flows[1].FarFlowDist);
        Assert.AreEqual(7277.55m, flows[1].CurFlowDist);

        Assert.AreEqual(8428.84m, flows[2].FarFlowDist);
        Assert.AreEqual(8428.84m, flows[2].CurFlowDist);

        Assert.AreEqual(7926.63m, flows[3].FarFlowDist);
        Assert.AreEqual(9998.64m, flows[3].CurFlowDist);

        Assert.AreEqual(line, progress.ToString());
    }

    [TestMethod]
    [DataRow("en-US")]
    [DataRow("pt-BR")]
    [DataRow("es-ES")]
    [DataRow("de-DE")]
    [DataRow("fa-IR")]
    public void ToStringShouldWriteDecimalsWithAPointWhateverTheCurrentCulture(string cultureName)
    {
        const string line = "0;A;0;400;11629.93;7333.72;9998.64;9998.64;7277.55;8428.84;8428.84;7926.63;9998.64;";

        using var _ = new CultureScope(cultureName);

        var progress = new Progress(line);
        var written = progress.ToString();
        var reread = new Progress(written);

        Assert.AreEqual(line, written);
        Assert.AreEqual(11629.93m, reread.MaxFlowDist);
        Assert.AreEqual(7333.72m, reread.Flows[0].FarFlowDist);
    }

    [TestMethod]
    [DataRow("0;A;0;400;11629,93;7333.72;9998.64;")]
    [DataRow("0;A;0;400;11,629.93;7333.72;9998.64;")]
    public void ShouldRejectADecimalWithAThousandsSeparatorOrAComma(string line)
    {
        Assert.ThrowsExactly<FormatException>(() => new Progress(line));
    }
}