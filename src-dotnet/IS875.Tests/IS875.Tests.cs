using IS875.Core;
using Xunit;

namespace IS875.Tests;

public class Is875Part3Tests
{
    private readonly Is875Part3 _api = new();

    [Fact]
    public void Metadata_Matches_IS875_Part3_2015()
    {
        Assert.Equal("IS 875 (Part 3)", _api.Standard);
        Assert.Equal("2015", _api.Edition);
        Assert.Contains("Amendment 2", _api.Amendment);
    }

    [Fact]
    public void Table1_K1_Exact_Anchors()
    {
        Assert.Equal(1.0, _api.GetK1(44, "general_50yr"), 6);
        Assert.Equal(1.08, _api.GetK1(50, "important_100yr"), 6);
        Assert.Equal(0.82, _api.GetK1(33, "temporary_5yr"), 6);
        Assert.Equal(0.90, _api.GetK1(47, "low_hazard_25yr"), 6);
    }

    [Fact]
    public void Table2_K2_Interpolation_And_Clamping()
    {
        Assert.Equal(1.0, _api.GetK2(5.0, 2), 6);
        Assert.Equal(0.91, _api.GetK2(10.0, 3), 6);
        Assert.Equal(1.05, _api.GetK2(15.0, 2), 6);
        Assert.Equal(1.025, _api.GetK2(12.5, 2), 6);
        Assert.Equal(1.34, _api.GetK2(600.0, 4), 6);

        double[] heights = { 10, 15, 20, 30, 50, 100, 200, 500 };
        for (int cat = 1; cat <= 4; cat++)
        {
            double[] vals = heights.Select(z => _api.GetK2(z, cat)).ToArray();
            Assert.Equal(vals.OrderBy(v => v).ToArray(), vals);
        }
    }

    [Fact]
    public void Table4_Ka_Reproduces_IITK_GSDMA_Ex4()
    {
        Assert.Equal(1.0, _api.GetKa(5.0), 6);
        Assert.Equal(0.9, _api.GetKa(25.0), 6);
        Assert.Equal(0.8, _api.GetKa(150.0), 6);
        Assert.Equal(0.86432, _api.GetKa(51.76), 4);
    }

    [Fact]
    public void Table5_And_Table6_Cpe_Match_Python_Parity()
    {
        var w0 = _api.GetWallCpe(0.4, 2.0, 0);
        Assert.Equal(new WallCpe(0.7, -0.25, -0.6, -0.6), w0);
        var w90 = _api.GetWallCpe(1.0, 2.5, 90);
        Assert.Equal(new WallCpe(-0.5, -0.5, 0.7, -0.1), w90);

        var r75 = _api.GetPitchedRoofCpe(0.333, 7.5);
        Assert.Equal(-1.05, r75.EF, 6);
        Assert.Equal(-0.4, r75.GH, 6);
        Assert.Equal(-0.8, r75.EG, 6);
        Assert.Equal(-0.5, r75.FH, 6);
    }

    [Fact]
    public void DesignWindPressure_Applies_07_Floor()
    {
        var res = _api.DesignWindPressure(44.0, 10.0, 2, kd: 0.9, tributaryAreaM2: 100.0, kc: 0.9);
        Assert.Equal(44.0, res.VzMs, 4);
        Assert.Equal(1.1616, res.PzKpa, 4);
        Assert.Equal(0.7 * 1.1616, res.PdKpa, 4);
        Assert.Equal(1.15, _api.GetK4("industrial"), 6);
    }

    [Fact]
    public void Invalid_Inputs_Throw()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => _api.GetK2(0, 2));
        Assert.Throws<ArgumentOutOfRangeException>(() => _api.GetK2(10, 5));
        Assert.Throws<ArgumentOutOfRangeException>(() => _api.GetPitchedRoofCpe(6.5, 10.0));
    }
}
