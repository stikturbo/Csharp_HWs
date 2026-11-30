using System;

public class GameTimer
{
    public int seconds;

    public event Action? TimeUp;

    public void Tick()
    {
        if (seconds <= 0) return;

        seconds -= 1;
        if (seconds == 0)
        {
            TimeUp?.Invoke();
        }
    }

    public GameTimer(int sec)
    {
        seconds = sec;
    }
}


public class Program
{
    public static void Main()
    {
        GameTimer timer = new GameTimer(3);

        timer.TimeUp += () => Console.WriteLine("время вышло!");

        timer.Tick();
        timer.Tick();
        timer.Tick();
    }
}
