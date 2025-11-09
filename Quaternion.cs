using System;

namespace rt;

public class Quaternion(double w, double x, double y, double z)
{
    public static readonly Quaternion NONE = new(0, 1, 0, 0);
    public double W { get; set; } = w;
    public double X { get; set; } = x;
    public double Y { get; set; } = y;
    public double Z { get; set; } = z;

    public Quaternion Normalize()
    {
        var a = Math.Sqrt(W*W+X*X+Y*Y+Z*Z);
        W /= a;
        X /= a;
        Y /= a;
        Z /= a;
        return this;
    }
    
    // Formula to get quaternion from a given axis https://www.3dgep.com/understanding-quaternions/#Quaternion_Products
    public static Quaternion FromAxisAngle(double aa, Vector axis)
    {
        double w = Math.Cos(aa / 2);
        double x = axis.X * Math.Sin(aa / 2);
        double y = axis.Y * Math.Sin(aa / 2);
        double z = axis.Z * Math.Sin(aa / 2);
        return new Quaternion(w, x, y, z);
    }

    public static Quaternion operator *(Quaternion a, Quaternion b)
    {
        Vector va = new Vector(a.X, a.Y, a.Z);
        Vector vb = new Vector(b.X, b.Y, b.Z);
        Vector vres = (a.W * vb) + (b.W * va) + (va ^ vb);
        return new Quaternion(a.W * b.W - (va * vb), vres.X, vres.Y, vres.Z);
    }
}