using System;
using System.Linq;
using System.Reflection.Metadata;


namespace rt
{
    public class Ellipsoid : Geometry
    {
        private Vector Center { get; }
        private Vector SemiAxesLength { get; }
        private double Radius { get; }
        
        public Quaternion Rotation { get; set;  } = Quaternion.NONE;
        
        public Ellipsoid(Vector center, Vector semiAxesLength, double radius, Material material, Color color) : base(material, color)
        {
            Center = center;
            SemiAxesLength = semiAxesLength;
            Radius = radius;
        }

        public Ellipsoid(Vector center, Vector semiAxesLength, double radius, Color color) : base(color)
        {
            Center = center;
            SemiAxesLength = semiAxesLength;
            Radius = radius;
        }

        public Ellipsoid (Ellipsoid e) : this(new Vector(e.Center), new Vector(e.SemiAxesLength), e.Radius, new Material(e.Material), new Color(e.Color))
        {
        }

        public override Intersection GetIntersection(Line line, double minDist, double maxDist)
        {
            Vector semiAxesLengthPow2 = new Vector(SemiAxesLength);
            semiAxesLengthPow2.Multiply(SemiAxesLength);
            
            Vector translatedCenter = line.X0 - Center;
            translatedCenter.Rotate(Rotation);
            translatedCenter.Divide(SemiAxesLength);

            Vector translatedDirection = new Vector(line.Dx);
            translatedDirection.Rotate(Rotation);
            translatedDirection.Divide(SemiAxesLength);

            double A = translatedDirection * translatedDirection;
            double B = 2 * (translatedDirection * translatedCenter);
            double C = translatedCenter * translatedCenter - Math.Pow(Radius, 2); 
            double delta = Math.Pow(B, 2) - 4 * A * C;

            double t = 0;
            switch (delta)
            {
                case < 0:
                {
                    return Intersection.NONE;
                }
                case 0:
                {
                    t = (-B + Math.Sqrt(delta)) / (2 * A);
                    if (!(minDist <= t && t <= maxDist))
                    {
                        return Intersection.NONE;
                    }
                    break;
                }
                case > 0:
                {
                    double t1 = (-B + Math.Sqrt(delta)) / (2 * A);
                    double t2 = (-B - Math.Sqrt(delta)) / (2 * A);
                    t = new[] {t1, t2}.Where(t => minDist <= t && t <= maxDist).DefaultIfEmpty(maxDist + 1).Min();
                    if (t > maxDist)
                    {
                        return Intersection.NONE;
                    }
                    break;
                }
            }
            Vector intersectionPoint = line.CoordinateToPosition(t);
            Vector normal = (2 * (intersectionPoint - Center)).Divide(semiAxesLengthPow2).Normalize();
            return new Intersection(true, true, this, line, t, normal, Material, Color);
        }
    }
}
