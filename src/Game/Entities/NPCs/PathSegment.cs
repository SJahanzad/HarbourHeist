using Microsoft.Xna.Framework;

namespace GameLab
{
    public class PathSegment
    {
        public Vector2 Start { get; }
        public Vector2 End { get; }

        // Length of the segment
        public float Length { get; }

        // Unit vector in the direction of the segment
        public float DirectionX { get; }

        public PathSegment(Vector2 start, Vector2 end)
        {
            Start = start;
            End = end;
            Length = Vector2.Distance(start, end);
            DirectionX = (end.X - start.X) / Length;
        }

        // public Vector2 GetPoint(float t)
        // {
        //     return Vector2.Lerp(Start, End, t);
        // }
    }
}
