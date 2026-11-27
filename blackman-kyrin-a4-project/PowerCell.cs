using System.Numerics;

namespace MohawkGame2D
{
    public class PowerCell
    {
        public const float Radius = 11;
        public Vector2 Position { get; }
        public bool Available { get; private set; }

        public PowerCell(float x, float y)
        {
            Position = new Vector2(x, y);
            Reset();
        }

        public void Reset()
        {
            Available = true;
        }

        public bool TryCollect(Vector2 player, float playerRadius)
        {
            if (!Available || Vector2.Distance(player, Position) > playerRadius + Radius)
            {
                return false;
            }

            Available = false;
            return true;
        }
    }
}
