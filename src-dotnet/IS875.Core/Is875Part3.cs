using System.Text.Json;

namespace IS875.Core;

public sealed record WallCpe(double A, double B, double C, double D);
public sealed record PitchedRoofCpe(double EF, double GH, double EG, double FH);
public sealed record WindPressureResult(
    double K1, double K2, double K3, double K4, double Ka,
    double VzMs, double PzKpa, double PdKpa);

/// <summary>
/// Native C# (.NET 8) lookup and interpolation engine reading the single-source-of-truth
/// data/is875_part3_2015.json dataset (IS 875 Part 3:2015 incl. Amendment 2).
/// </summary>
public sealed class Is875Part3
{
    private readonly JsonDocument _doc;

    public Is875Part3(string? jsonPath = null)
    {
        var path = jsonPath ?? ResolveDefaultDataPath();
        _doc = JsonDocument.Parse(File.ReadAllText(path));
    }

    private static string ResolveDefaultDataPath()
    {
        var baseDir = AppContext.BaseDirectory;
        var local = Path.Combine(baseDir, "data", "is875_part3_2015.json");
        if (File.Exists(local)) return local;
        var dir = new DirectoryInfo(baseDir);
        while (dir is not null)
        {
            var cand = Path.Combine(dir.FullName, "data", "is875_part3_2015.json");
            if (File.Exists(cand)) return cand;
            dir = dir.Parent;
        }
        throw new FileNotFoundException("Could not locate data/is875_part3_2015.json");
    }

    public string Standard => _doc.RootElement.GetProperty("metadata").GetProperty("standard").GetString()!;
    public string Edition => _doc.RootElement.GetProperty("metadata").GetProperty("edition").GetString()!;
    public string Amendment => _doc.RootElement.GetProperty("metadata").GetProperty("amendment").GetString()!;

    private static double[] ReadDoubleArray(JsonElement arr)
    {
        var list = new double[arr.GetArrayLength()];
        int i = 0;
        foreach (var el in arr.EnumerateArray()) list[i++] = el.GetDouble();
        return list;
    }

    private static double Interp1D(ReadOnlySpan<double> xs, ReadOnlySpan<double> ys, double x)
    {
        if (x <= xs[0]) return ys[0];
        if (x >= xs[^1]) return ys[^1];
        for (int i = 0; i < xs.Length - 1; i++)
        {
            if (xs[i] <= x && x <= xs[i + 1])
            {
                double t = (x - xs[i]) / (xs[i + 1] - xs[i]);
                return ys[i] + t * (ys[i + 1] - ys[i]);
            }
        }
        return ys[^1];
    }

    public double GetK1(double vbMs, string structureClass = "general_50yr")
    {
        var tbl = _doc.RootElement.GetProperty("table_1_k1");
        var xs = ReadDoubleArray(tbl.GetProperty("wind_speeds_ms"));
        var classes = tbl.GetProperty("classes");
        if (!classes.TryGetProperty(structureClass, out var ysEl))
            throw new ArgumentException($"Unknown structureClass '{structureClass}'.", nameof(structureClass));
        return Interp1D(xs, ReadDoubleArray(ysEl), vbMs);
    }

    public double GetK2(double heightM, int terrainCategory)
    {
        if (heightM <= 0) throw new ArgumentOutOfRangeException(nameof(heightM), "heightM must be positive.");
        var tbl = _doc.RootElement.GetProperty("table_2_k2");
        var xs = ReadDoubleArray(tbl.GetProperty("heights_m"));
        var cats = tbl.GetProperty("categories");
        if (!cats.TryGetProperty(terrainCategory.ToString(), out var ysEl))
            throw new ArgumentOutOfRangeException(nameof(terrainCategory), "terrainCategory must be 1..4.");
        return Interp1D(xs, ReadDoubleArray(ysEl), heightM);
    }

    public double GetK4(string structureType = "other")
    {
        var vals = _doc.RootElement.GetProperty("k4_cyclonic").GetProperty("values");
        if (!vals.TryGetProperty(structureType, out var v))
            throw new ArgumentException($"Unknown structureType '{structureType}'.", nameof(structureType));
        return v.GetDouble();
    }

    public double GetKa(double tributaryAreaM2)
    {
        if (tributaryAreaM2 <= 0) throw new ArgumentOutOfRangeException(nameof(tributaryAreaM2), "Area must be positive.");
        var tbl = _doc.RootElement.GetProperty("table_4_ka");
        return Interp1D(ReadDoubleArray(tbl.GetProperty("areas_m2")), ReadDoubleArray(tbl.GetProperty("factors")), tributaryAreaM2);
    }

    public WallCpe GetWallCpe(double hOverW, double lOverW, int windAngleDeg = 0)
    {
        if (hOverW <= 0 || lOverW < 1.0)
            throw new ArgumentOutOfRangeException(nameof(hOverW), "Expected h/w > 0 and l/w >= 1.0.");
        if (windAngleDeg != 0 && windAngleDeg != 90)
            throw new ArgumentOutOfRangeException(nameof(windAngleDeg), "windAngleDeg must be 0 or 90.");

        var rows = _doc.RootElement.GetProperty("table_5_wall_cpe").GetProperty("rows");
        double lw = Math.Min(lOverW, 4.0);
        string angleKey = $"deg_{windAngleDeg}";
        JsonElement matched = default;
        bool found = false;
        foreach (var row in rows.EnumerateArray())
        {
            double hwMax = row.GetProperty("hw_max").GetDouble();
            double lwMin = row.GetProperty("lw_min").GetDouble();
            double lwMax = row.GetProperty("lw_max").GetDouble();
            bool hwOk = hwMax < 6.0 ? hOverW <= hwMax : (Math.Abs(hwMax - 6.0) < 1e-9 ? hOverW < 6.0 : true);
            if (hwOk && lwMin <= lw && lw <= lwMax)
            {
                matched = row.GetProperty(angleKey);
                found = true;
                break;
            }
            matched = row.GetProperty(angleKey);
        }
        _ = found;
        return new WallCpe(
            matched.GetProperty("A").GetDouble(),
            matched.GetProperty("B").GetDouble(),
            matched.GetProperty("C").GetDouble(),
            matched.GetProperty("D").GetDouble());
    }

    public PitchedRoofCpe GetPitchedRoofCpe(double hOverW, double roofAngleDeg)
    {
        if (hOverW <= 0) throw new ArgumentOutOfRangeException(nameof(hOverW), "h/w must be positive.");
        if (roofAngleDeg < 0 || roofAngleDeg > 60)
            throw new ArgumentOutOfRangeException(nameof(roofAngleDeg), "roofAngleDeg must be in [0, 60].");
        var bands = _doc.RootElement.GetProperty("table_6_pitched_roof_cpe").GetProperty("bands");
        string bandKey = hOverW <= 0.5 ? "hw_le_0.5"
            : hOverW <= 1.5 ? "hw_0.5_to_1.5"
            : hOverW < 6.0 ? "hw_1.5_to_6.0"
            : throw new ArgumentOutOfRangeException(nameof(hOverW), "Table 6 applies only for h/w < 6.");
        var band = bands.GetProperty(bandKey);
        var angles = ReadDoubleArray(band.GetProperty("angles_deg"));
        return new PitchedRoofCpe(
            Interp1D(angles, ReadDoubleArray(band.GetProperty("EF")), roofAngleDeg),
            Interp1D(angles, ReadDoubleArray(band.GetProperty("GH")), roofAngleDeg),
            Interp1D(angles, ReadDoubleArray(band.GetProperty("EG")), roofAngleDeg),
            Interp1D(angles, ReadDoubleArray(band.GetProperty("FH")), roofAngleDeg));
    }

    public WindPressureResult DesignWindPressure(
        double vbMs, double heightM, int terrainCategory,
        string structureClass = "general_50yr", double k3 = 1.0, string k4Type = "other",
        double kd = 0.9, double tributaryAreaM2 = 25.0, double kc = 0.9)
    {
        double k1 = GetK1(vbMs, structureClass);
        double k2 = GetK2(heightM, terrainCategory);
        double k4 = GetK4(k4Type);
        double ka = GetKa(tributaryAreaM2);
        double vz = vbMs * k1 * k2 * k3 * k4;
        double pz = 0.6 * vz * vz / 1000.0;
        double pd = Math.Max(kd * ka * kc * pz, 0.7 * pz);
        return new WindPressureResult(k1, k2, k3, k4, ka, vz, pz, pd);
    }
}
