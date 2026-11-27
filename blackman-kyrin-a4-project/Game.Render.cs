using System;

namespace MohawkGame2D
{
    public partial class Game
    {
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
