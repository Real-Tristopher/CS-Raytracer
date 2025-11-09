using System;

namespace rt
{
    public class Vector(double x, double y, double z)
    {
        public static Vector I = new Vector(1, 0, 0);
        public static Vector J = new Vector(0, 1, 0);
        public static Vector K = new Vector(0, 0, 1);
        
        public double X { get; set; } = x;
        public double Y { get; set; } = y;
        public double Z { get; set; } = z;

        public Vector() : this(0, 0, 0)
        {
        }

        public Vector(Vector v) : this(v.X, v.Y, v.Z)
        {
        }

        public static Vector operator +(Vector a, Vector b)
        {
            return new Vector(a.X + b.X, a.Y + b.Y, a.Z + b.Z);
        }

        public static Vector operator -(Vector a, Vector b)
        {
            return new Vector(a.X - b.X, a.Y - b.Y, a.Z - b.Z);
        }

        public static double operator *(Vector v, Vector b)
        {
            return v.X * b.X + v.Y * b.Y + v.Z * b.Z;
        }

        public static Vector operator ^(Vector a, Vector b)
        {
            return new Vector(a.Y * b.Z - a.Z * b.Y, a.Z * b.X - a.X * b.Z, a.X * b.Y - a.Y * b.X);
        }

        public static Vector operator *(Vector v, double k)
        {
            return new Vector(v.X * k, v.Y * k, v.Z * k);
        }
        public static Vector operator *(double k, Vector v)
        {
            return new Vector(v.X * k, v.Y * k, v.Z * k);
        }

        public static Vector operator /(Vector v, double k)
        {
            return new Vector(v.X / k, v.Y / k, v.Z / k);
        }

        public void Multiply(Vector k)
        {
            X *= k.X;
            Y *= k.Y;
            Z *= k.Z;
        }

        public Vector Divide(Vector k)
        {
            X /= k.X;
            Y /= k.Y;
            Z /= k.Z;
            return this;
        }

        public double Length2()
        {
            return X * X + Y * Y + Z * Z;
        }

        public double Length()
        {
            return  Math.Sqrt(Length2());
        }

        public Vector Normalize()
        {
            var norm = Length();
            if (norm > 0.0)
            {
                X /= norm;
                Y /= norm;
                Z /= norm;
            }
            return this;
        }

        // https://www.3dgep.com/understanding-quaternions/#Quaternion_Products
        // the formula for vector rotation by a given quaternion is
        // qfinal = q * vq * qinv where
        // qfinal - quaternion containing xyz of rotated vector
        // q - unit quaternion to rotate by
        // vq - v expressed as a pure quaternion
        // qinv - inverse of the given unit quaternion q
        // qinv in this case will be equal to q* (conjugate of q) because q is a unit vector
        // general formula for qinv is q^-1 = q*/|q|^2
        public void Rotate(Quaternion q)
        {
            Quaternion vq = new Quaternion(0, X, Y, Z);
            Quaternion qinv = new Quaternion(q.W, -q.X, -q.Y, -q.Z);
            Quaternion qfinal = q * vq * qinv;
            X = qfinal.X;
            Y = qfinal.Y;
            Z = qfinal.Z;
        }
    }
}