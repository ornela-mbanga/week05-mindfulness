using System;
using System.Threading;

public abstract class Activity
{
    private string _activityName;
    private string _description;
    private int _duration;

    public Activity(string activityName, string description)
    {
        _activityName = activityName;
        _description = description;
    }

    public void Start()
    {
        Console.Clear();
        DisplayStartingMessage();
        SetDuration();
        Console.WriteLine("Get ready...");
        ShowSpinner(3);

        DoActivity();

        DisplayEndingMessage();
    }

    private void DisplayStartingMessage()
    {
        Console.WriteLine($"--- {_activityName} ---");
        Console.WriteLine(_description);
    }

    private void SetDuration()
    {
        Console.Write("Enter duration in seconds: ");
        while (!int.TryParse(Console.ReadLine(), out _duration) || _duration <= 0)
        {
            Console.Write("Please enter a valid positive number: ");
        }
    }

    protected abstract void DoActivity();

    protected void DisplayEndingMessage()
    {
        Console.WriteLine("Well done!");
        Console.WriteLine($"You have completed the {_activityName} for {_duration} seconds.");
        ShowSpinner(3);
    }

    protected void ShowSpinner(int seconds)
    {
        for (int i = 0; i < seconds * 4; i++)
        {
            switch (i % 4)
            {
                case 0: Console.Write("/"); break;
                case 1: Console.Write("-"); break;
                case 2: Console.Write("\\"); break;
                case 3: Console.Write("|"); break;
            }
            Console.SetCursorPosition(Console.CursorLeft - 1, Console.CursorTop);
            Thread.Sleep(250);
        }
        Console.WriteLine();
    }

    protected int Duration => _duration;
}
