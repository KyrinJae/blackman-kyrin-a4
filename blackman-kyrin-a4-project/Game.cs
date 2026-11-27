using System;
using System.Numerics;

namespace MohawkGame2D
{
    public partial class Game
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
                Step(Math.Min(Time.DeltaTime, 0.05f));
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
    }
}
