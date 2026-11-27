using System.Numerics;

namespace MohawkGame2D
{
    public partial class Game
    {
        private readonly PowerCell[] cells =
        {
            new PowerCell(120, 122),
            new PowerCell(305, 122),
            new PowerCell(495, 122),
            new PowerCell(680, 122)
        };

        private readonly Patrol[] patrols =
        {
            new Patrol(80, 198, 120),
            new Patrol(540, 276, -155),
            new Patrol(180, 354, 170),
            new Patrol(710, 432, -135)
        };

        private void ResetObjects()
        {
            for (int i = 0; i < cells.Length; i++)
            {
                cells[i].Reset();
            }

            for (int i = 0; i < patrols.Length; i++)
            {
                patrols[i].Reset();
            }
        }

        private void Step(float delta)
        {
            MovePlayer(delta);
            timeLeft -= delta;

            if (timeLeft <= 0)
            {
                loss = "Time ran out";
                return;
            }

            for (int i = 0; i < patrols.Length; i++)
            {
                patrols[i].Move(delta);
                if (patrols[i].Touches(player, PlayerRadius))
                {
                    loss = "A patrol caught you";
                    return;
                }
            }

            // Carry one cell at a time. It only counts when it reaches the dock.
            if (cargo != null)
            {
                if (Vector2.Distance(player, dock) <= PlayerRadius + 25)
                {
                    delivered++;
                    cargo = null;
                    won = delivered == cells.Length;
                }

                return;
            }

            for (int i = 0; i < cells.Length; i++)
            {
                if (cells[i].TryCollect(player, PlayerRadius))
                {
                    cargo = cells[i];
                    return;
                }
            }
        }
    }
}
