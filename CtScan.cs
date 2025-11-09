using System;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;

namespace rt;

public class CtScan: Geometry
{
    private readonly Vector _position;
    private readonly double _scale;
    private readonly ColorMap _colorMap;
    private readonly byte[] _data;

    private readonly int[] _resolution = new int[3];
    private readonly double[] _thickness = new double[3];
    private readonly Vector _v0;
    private readonly Vector _v1;

    public CtScan(string datFile, string rawFile, Vector position, double scale, ColorMap colorMap) : base(Color.NONE)
    {
        _position = position;
        _scale = scale;
        _colorMap = colorMap;

        var lines = File.ReadLines(datFile);
        foreach (var line in lines)
        {
            var kv = Regex.Replace(line, "[:\\t ]+", ":").Split(":");
            if (kv[0] == "Resolution")
            {
                _resolution[0] = Convert.ToInt32(kv[1]);
                _resolution[1] = Convert.ToInt32(kv[2]);
                _resolution[2] = Convert.ToInt32(kv[3]);
            } else if (kv[0] == "SliceThickness")
            {
                _thickness[0] = Convert.ToDouble(kv[1]);
                _thickness[1] = Convert.ToDouble(kv[2]);
                _thickness[2] = Convert.ToDouble(kv[3]);
            }
        }

        _v0 = position;
        _v1 = position + new Vector(_resolution[0]*_thickness[0]*scale, _resolution[1]*_thickness[1]*scale, _resolution[2]*_thickness[2]*scale);

        var len = _resolution[0] * _resolution[1] * _resolution[2];
        _data = new byte[len];
        using FileStream f = new FileStream(rawFile, FileMode.Open, FileAccess.Read);
        if (f.Read(_data, 0, len) != len)
        {
            throw new InvalidDataException($"Failed to read the {len}-byte raw data");
        }
    }
    
    private ushort Value(int x, int y, int z)
    {
        if (x < 0 || y < 0 || z < 0 || x >= _resolution[0] || y >= _resolution[1] || z >= _resolution[2])
        {
            return 0;
        }

        return _data[z * _resolution[1] * _resolution[0] + y * _resolution[0] + x];
    }

    // AABB Intersection https://en.wikipedia.org/wiki/Slab_method
    // l = v0
    // h = v1
    public override Intersection GetIntersection(Line line, double minDist, double maxDist)
    {
        Vector tlow = (_v0 - line.X0).Divide(line.Dx);
        Vector thigh = (_v1 - line.X0).Divide(line.Dx);

        Vector tclose = new Vector(Math.Min(tlow.X, thigh.X), Math.Min(tlow.Y, thigh.Y),  Math.Min(tlow.Z, thigh.Z));
        Vector tfar = new Vector(Math.Max(tlow.X, thigh.X), Math.Max(tlow.Y, thigh.Y), Math.Max(tlow.Z, thigh.Z));

        double tcloseMax = new[] { tclose.X, tclose.Y, tclose.Z }.Max();
        double tfarMin = new[] { tfar.X, tfar.Y, tfar.Z }.Min();

        if (tcloseMax > tfarMin)
        {
            return Intersection.NONE;
        }

        Vector intersection = null;
        double t, step;
        for (t = tcloseMax, step = .1; t < tfarMin; t += step)
        {
            if (GetColor(line.CoordinateToPosition(t)) != Color.NONE)
            {
                intersection = line.CoordinateToPosition(t);
                break;
            }
        }
        
        return intersection != null 
            ? new Intersection(
                true, 
                true, 
                this,
                line,
                tcloseMax,
                GetNormal(intersection),
                Material.FromColor(GetColor(intersection)),
                GetColor(intersection)) 
            : Intersection.NONE;
    }
    
    private int[] GetIndexes(Vector v)
    {
        return new []{
            (int)Math.Floor((v.X - _position.X) / _thickness[0] / _scale), 
            (int)Math.Floor((v.Y - _position.Y) / _thickness[1] / _scale),
            (int)Math.Floor((v.Z - _position.Z) / _thickness[2] / _scale)};
    }
    private Color GetColor(Vector v)
    {
        int[] idx = GetIndexes(v);

        ushort value = Value(idx[0], idx[1], idx[2]);
        return _colorMap.GetColor(value);
    }

    private Vector GetNormal(Vector v)
    {
        int[] idx = GetIndexes(v);
        double x0 = Value(idx[0] - 1, idx[1], idx[2]);
        double x1 = Value(idx[0] + 1, idx[1], idx[2]);
        double y0 = Value(idx[0], idx[1] - 1, idx[2]);
        double y1 = Value(idx[0], idx[1] + 1, idx[2]);
        double z0 = Value(idx[0], idx[1], idx[2] - 1);
        double z1 = Value(idx[0], idx[1], idx[2] + 1);

        return new Vector(x1 - x0, y1 - y0, z1 - z0).Normalize();
    }
}