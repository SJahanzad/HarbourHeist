using System.Collections.Generic;
using Microsoft.Xna.Framework;

namespace GameLab
{
    public class NPCPath
    {
        public List<Vector2> Points { get; private set; }
        public List<PathSegment> Segments { get; private set; }

        public Vector2 Start => Points[0];
        public Vector2 End => Points[Points.Count - 1];

        public float Radius { get; private set; }
        public float RadiusSquared => Radius * Radius;

        /*
         * Constructor
         * @param points: List of points in the path
         * @param radius: Radius of the path (in physics world units)
         */
        public NPCPath(List<Vector2> points, float radius)
        {
            Points = points;
            Segments = new List<PathSegment>();
            Radius = radius;

            var startPoint = points[0];
            for (int i = 1; i < points.Count; i++)
            {
                var endPoint = points[i];
                Segments.Add(new PathSegment(startPoint, endPoint));
                startPoint = endPoint;
            }
        }

        public void Draw(SpriteBatchWrapper spriteBatch)
        {
            foreach (var segment in Segments)
            {
                // Draw the path segments
                Utils.DrawLine(
                    spriteBatch,
                    segment.Start * Constants.TileSize,
                    segment.End * Constants.TileSize,
                    1,
                    Color.Black
                );

                // Illustrate radius
                // var thickness = (int) (Radius * Constants.TileSize);
                // Utils.DrawLine(
                //     spriteBatch,
                //     segment.Start * Constants.TileSize,
                //     segment.End * Constants.TileSize,
                //     (int) (Radius * Constants.TileSize),
                //     new Color(0, 0, 0, 0.5f)
                // );
            }
        }

        public Vector2 ClosestPoint(Vector2 point)
        {
            Vector2 closestPoint = point;
            float minDistanceSq = float.MaxValue;

            foreach (var segment in Segments)
            {
                var (_, segmentClosestPoint) = segment.ClosestPoint(point);
                var distanceSq = Vector2.DistanceSquared(point, segmentClosestPoint);

                if (distanceSq < minDistanceSq)
                {
                    minDistanceSq = distanceSq;
                    closestPoint = segmentClosestPoint;
                }
            }

            return closestPoint;
        } 

        public (float, int, PathSegment, Vector2) ClosestSegment(Vector2 point)
        {
            Vector2 closestPoint = point;
            float closestProgress = 0;
            int closestSegmentIndex = -1;
            float minDistanceSq = float.MaxValue;
            PathSegment closestSegment = null;

            for (int i = 0; i < Segments.Count; i++)
            {
                var segment = Segments[i];

                var (progress, normalPoint) = segment.ClosestPoint(point);
                var distanceSq = Vector2.DistanceSquared(point, normalPoint);

                if (distanceSq <= minDistanceSq)
                {
                    minDistanceSq = distanceSq;
                    closestPoint = normalPoint;
                    closestSegment = segment;
                    closestProgress = progress;
                    closestSegmentIndex = i;
                }
            }

            return (
                closestProgress,
                closestSegmentIndex,
                closestSegment,
                closestPoint
            );
        }

    }

}
