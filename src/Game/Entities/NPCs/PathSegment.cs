using Microsoft.Xna.Framework;

namespace GameLab
{
    public class PathSegment
    {
        public Vector2 Start { get; }
        public Vector2 End { get; }

        // Length of the segment
        public float Length { get; }
        public float LengthSquared => Length * Length;

        // Unit vector in the direction of the segment
        public Vector2 Direction { get; }

        public PathSegment(Vector2 start, Vector2 end)
        {
            Start = start;
            End = end;
            Length = Vector2.Distance(start, end);
            Direction = (end - start) / Length;
        }

        public (float, Vector2) ClosestPoint(Vector2 point)
        {
            var startToPoint = point - Start;

            float proj = Vector2.Dot(startToPoint, Direction);
            proj = MathHelper.Clamp(proj, 0, 1);
            return (
                proj,
                Start + proj * Direction * Length
            );
        }

        public (float, bool, Vector2) NormalPoint(Vector2 point)
        {
            var startToPoint = point - Start;
            float proj = Vector2.Dot(startToPoint, Direction);

            return (
                proj,
                MathHelper.Clamp(proj, 0, 1) == proj,
                Start + proj * Direction * Length
            );
        }

        public bool IsPointOnSegment(Vector2 point)
        {
            var startToPoint = point - Start;
            float proj = Vector2.Dot(startToPoint, Direction);
            return MathHelper.Clamp(proj, 0, 1) == proj;
        }
    }
}
