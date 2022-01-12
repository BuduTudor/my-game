namespace MyGame.Api.Models
{
    public class GameSessionTimer
    {
        public GameSessionTimer(int seconds)
        {
            TimeRemaining = seconds * 1000;
            TotalTime = seconds * 1000;
            StartedAt = DateTime.UtcNow.AddMilliseconds(250);
        }

        public DateTime StartedAt { get; set; }
        public double TimeRemaining { get; set; }
        public double TotalTime { get; set; }

        public void Pause()
        {
            TimeRemaining = TimeRemaining - (DateTime.UtcNow - StartedAt).TotalMilliseconds;
        }

        public void Unpause()
        {
            StartedAt = DateTime.UtcNow.AddMilliseconds(250);
        }
    }
}
