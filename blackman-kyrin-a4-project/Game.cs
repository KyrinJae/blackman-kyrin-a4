using System;
using System.Numerics;

namespace MohawkGame2D
{
    public class Game
    {
        private const int Width = 800;
        private const int Height = 600;
        private const float PlayerRadius = 12;
        private const float PlayerSpeed = 240;
        private const float RoundSeconds = 45;

        private readonly Vector2 dock = new Vector2(400, 530);
        private Vector2 player;
        private float timeLeft;
        private int delivered;
        private PowerCell? cargo;
        private bool won;
        private string loss = "";

        public void Setup()
        {
            Window.SetSize(Width, Height);
            Window.SetTitle("Relay Run");
            Window.TargetFPS = 60;
            Draw.SetLineSize(0);
            Reset();
        }

        private void Reset()
        {
            player = dock;
            timeLeft = RoundSeconds;
            delivered = 0;
            cargo = null;
            won = false;
            loss = "";
            ResetObjects();
        }

        public void Update()
        {
            if (Input.IsKeyboardKeyPressed(KeyboardKey.R))
            {
                Reset();
            }

            if (!won && loss == "")
            {
                Step(Time.DeltaTime);
            }

            Render();
        }

        private void MovePlayer(float delta)
        {
            Vector2 direction = Vector2.Zero;
            if (Input.IsKeyboardKeyDown(KeyboardKey.Left)) direction.X--;
            if (Input.IsKeyboardKeyDown(KeyboardKey.Right)) direction.X++;
            if (Input.IsKeyboardKeyDown(KeyboardKey.Up)) direction.Y--;
            if (Input.IsKeyboardKeyDown(KeyboardKey.Down)) direction.Y++;

            // Normalize so a diagonal step is as fast as a horizontal step.
            if (direction != Vector2.Zero)
            {
                player += Vector2.Normalize(direction) * PlayerSpeed * delta;
            }

            player.X = Math.Clamp(player.X, 24 + PlayerRadius, Width - 24 - PlayerRadius);
            player.Y = Math.Clamp(player.Y, 82 + PlayerRadius, Height - 22 - PlayerRadius);
        }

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
            timeLeft -= delta;

            if (timeLeft <= 0)
            {
                loss = "Time ran out";
                return;
            }

            // Limit position jumps during slow frames without extending the countdown.
            float movementStep = Math.Min(delta, 0.05f);
            MovePlayer(movementStep);

            for (int i = 0; i < patrols.Length; i++)
            {
                patrols[i].Move(movementStep);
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

        private void Render()
        {
            Window.ClearBackground(new Color("#101927"));

            Draw.SetFillColor("#182638");
            Draw.Rectangle(24, 82, 752, 496);

            // The four stripes show the paths that the orange patrols follow.
            for (int i = 0; i < patrols.Length; i++)
            {
                Patrol patrol = patrols[i];
                Draw.SetFillColor("#23354A");
                Draw.Rectangle(24, patrol.Position.Y - 18, 752, 36);
                Draw.SetFillColor("#FF795C");
                Draw.Circle(patrol.Position, Patrol.Radius);
                Draw.SetFillColor("#101927");
                Draw.Rectangle(patrol.Position.X - 7, patrol.Position.Y - 3, 14, 6);
            }

            Draw.SetFillColor("#275F59");
            Draw.Circle(dock, 25);
            Draw.SetFillColor("#8BE8BA");
            Draw.Circle(dock, 18);
            Label("DOCK", 374, 556, 16, "#ACF2CF");

            for (int i = 0; i < cells.Length; i++)
            {
                PowerCell cell = cells[i];
                if (cell.Available)
                {
                    Draw.SetFillColor("#FFD76C");
                    Draw.Circle(cell.Position, PowerCell.Radius);
                    Draw.SetFillColor("#4C3916");
                    Draw.Rectangle(cell.Position.X - 3, cell.Position.Y - 6, 6, 12);
                }
            }

            Draw.SetFillColor("#78C6FF");
            Draw.Circle(player, PlayerRadius);
            if (cargo != null)
            {
                Draw.SetFillColor("#FFD76C");
                Draw.Circle(player, 5);
            }

            Label("RELAY RUN", 24, 14, 28, "#EEF6FF");
            Label("Delivered " + delivered + "/" + cells.Length, 360, 18, 22, "#ACF2CF");
            Label(Math.Max(0, (int)Math.Ceiling(timeLeft)) + " seconds", 638, 18, 22, "#FFD76C");

            string objective = "Arrow keys to move. Collect a yellow cell.";
            if (cargo != null) objective = "Cell collected. Return it to the green dock.";
            Label(objective, 24, 50, 19, "#C7D7E9");
            Label("R  Restart", 663, 50, 19, "#C7D7E9");

            if (won || loss != "")
            {
                Draw.SetFillColor("#101927");
                Draw.Rectangle(188, 224, 424, 152);
                if (won)
                {
                    Label("YOU WIN", 218, 246, 34, "#ACF2CF");
                    Label("All four cells delivered.", 218, 294, 22, "#EEF6FF");
                }
                else
                {
                    Label("YOU LOSE", 218, 246, 34, "#FF795C");
                    Label(loss + ".", 218, 294, 22, "#EEF6FF");
                }

                Label("Press R to play again.", 218, 330, 20, "#C7D7E9");
            }
        }

        private void Label(string message, int x, int y, int size, string color)
        {
            Text.Color = new Color(color);
            Text.Size = size;
            Text.Draw(message, x, y);
        }
    }
}
