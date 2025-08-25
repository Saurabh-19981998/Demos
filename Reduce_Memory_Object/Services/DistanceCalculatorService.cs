using Microsoft.AspNetCore.DataProtection.XmlEncryption;
using Reduce_Memory_Object.Models;
using System.Drawing;

namespace Reduce_Memory_Object.Services
{
    public class DistanceCalculatorService
    {
        public double CalculateDistance(in Coordinate p1, in Coordinate p2)
        {
            // Both p1 and p2 are passed by read-only reference,
            // avoiding a copy of the struct.
            double dx = p1.X - p2.X;
            double dy = p1.Y - p2.Y;
            return Math.Sqrt(dx * dx + dy * dy);
        }

        public Coordinate FindNearest(in Coordinate reference, in Coordinate[] points)
        {
            double minDistance = double.MaxValue;
            Coordinate nearest = default;

            foreach ( var point in points)
            {
                double distance = CalculateDistance(in reference, in point);
                if (distance < minDistance)
                {
                    minDistance = distance;
                    nearest = point;
                }
            }
            return nearest;
        }
    }
}
