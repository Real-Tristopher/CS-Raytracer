using System;
using System.Globalization;

namespace rt
{
    class RayTracer(Geometry[] geometries, Light[] lights)
    {
        private double ImageToViewPlane(int n, int imgSize, double viewPlaneSize)
        {
            return -n * viewPlaneSize / imgSize + viewPlaneSize / 2;
        }

        private Intersection FindFirstIntersection(Line ray, double minDist, double maxDist)
        {
            var intersection = Intersection.NONE;

            foreach (var geometry in geometries)
            {
                var intr = geometry.GetIntersection(ray, minDist, maxDist);

                if (!intr.Valid || !intr.Visible) continue;

                if (!intersection.Valid || !intersection.Visible)
                {
                    intersection = intr;
                }
                else if (intr.T < intersection.T)
                {
                    intersection = intr;
                }
            }

            return intersection;
        }
        
        private Intersection FindFirstIntersectionWithoutNut(Line ray, double minDist, double maxDist)
        {
            var intersection = Intersection.NONE;

            foreach (var geometry in geometries)
            {
                if (geometry is CtScan)
                {
                    continue;
                }
                var intr = geometry.GetIntersection(ray, minDist, maxDist);

                if (!intr.Valid || !intr.Visible) continue;

                if (!intersection.Valid || !intersection.Visible)
                {
                    intersection = intr;
                }
                else if (intr.T < intersection.T)
                {
                    intersection = intr;
                }
            }

            return intersection;
        }
        
        private bool IsLit(Vector point, Light light, double minDist, double maxDist)
        {
            return !FindFirstIntersectionWithoutNut(new Line(point, light.Position), minDist, maxDist).Valid;
        }

        // Imagine the camera perpendicular to the z axis
        // In this case, forward is something along the camera's direction that's gonna land us in the viewport's center,
        // right is something along X, and up (given from the camera) is something along Y
        // We're using the pixels translated from image to view plane (aspect ratio is the same) to scale the aforementioned direction vectors
        // (this will give us the location of a point from within the view plane)
        public void Render(Camera camera, int width, int height, string filename)
        {
            
            var background = new Color(0.2, 0.2, 0.2, 1.0);
            var image = new Image(width, height);

            for (var i = 0; i < width; i++)
            {
                for (var j = 0; j < height; j++)
                {
                    double xPlane = ImageToViewPlane(i, width, camera.ViewPlaneWidth);
                    double yPlane = ImageToViewPlane(j, height, camera.ViewPlaneHeight);
                    double zPlane = camera.ViewPlaneDistance;
                    Vector viewPlaneCenter = camera.Position + camera.Direction * zPlane;
                    Vector right = (camera.Up ^ camera.Direction).Normalize();
                    Vector pointToRender = viewPlaneCenter + camera.Up * yPlane + right * xPlane;
                    
                    var intersection = FindFirstIntersection(new Line(camera.Position, pointToRender), camera.FrontPlaneDistance, camera.BackPlaneDistance);
                    if (!intersection.Valid)
                    {
                        image.SetPixel(i, j, background);
                        continue;
                    }
                    
                    // Phong's algorithm for direct lighting
                    Vector intersectionPoint = intersection.Position;
                    Color finalColor = new Color(0, 0, 0, 1);
                    Array.ForEach(lights, light =>
                    {
                        finalColor += intersection.Material.Ambient * light.Ambient;
                        // The bias here's to offset the intersection point along the normal by a bit so that it doesn't intersect with origin geometry
                        if (IsLit(intersectionPoint + intersection.Normal * .0001, light,
                            0, 1000000))
                        {
                            Vector lightDirectionFromIntersection = (light.Position - intersectionPoint).Normalize();
                            finalColor += intersection.Material.Diffuse * light.Diffuse *
                                          Math.Max(0, lightDirectionFromIntersection * intersection.Normal);
                            
                            Vector viewDirection = (camera.Position - intersectionPoint).Normalize();
                            Vector reflectionDirection = intersection.Normal * (2 * (intersection.Normal * lightDirectionFromIntersection)) - lightDirectionFromIntersection;
                            if (viewDirection * reflectionDirection > 0)
                            {
                                double reflectionFactor = Math.Pow(viewDirection * reflectionDirection,
                                    intersection.Material.Shininess);
                                finalColor += intersection.Material.Specular * light.Specular * reflectionFactor;
                            }
                        }
                    });
                    image.SetPixel(i, j, finalColor);
                }
            }
            image.Store(filename);
        }
    }
}