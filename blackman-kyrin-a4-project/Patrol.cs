using System.Numerics;

namespace MohawkGame2D
{
    public class Patrol
    {
        public const float Radius = 15;
        private const float LeftLimit = 56;
        private const float RightLimit = 744;

        private readonly Vector2 start;
        private readonly Vector2 startVelocity;
        private Vector2 velocity;

        public Vector2 Position { get; private set; }

        public Patrol(float x, float y, float speed)
        {
            start = new Vector2(x, y);
            startVelocity = new Vector2(speed, 0);
            Reset();
        }

        public void Reset()
        {
            Position = start;
            velocity = startVelocity;
        }

        public void Move(float delta)
        {
            Vector2 next = Position + velocity * delta;

            // Keep the leftover distance when a patrol turns at an edge.
            if (next.X < LeftLimit)
            {
                next.X = 2 * LeftLimit - next.X;
                velocity = -velocity;
            }
            else if (next.X > RightLimit)
            {
                next.X = 2 * RightLimit - next.X;
                velocity = -velocity;
            }

            Position = next;
        }

        public bool Touches(Vector2 player, float playerRadius)
        {
            return Vector2.Distance(player, Position) <= playerRadius + Radius;
        }
    }
}
