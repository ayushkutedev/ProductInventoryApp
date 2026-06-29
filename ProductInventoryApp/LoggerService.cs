using System;

// SINGLETON LIFETIME DEMO:
// Only ONE instance of this class will ever be created for the whole app.
// Every part of the app that asks for ILoggerService gets the SAME object.
public class LoggerService : ILoggerService
{
    // A unique ID generated once, when this object is FIRST created.
    // If this is truly a Singleton, this ID will NEVER change,
    // no matter how many times we ask the DI container for it.
    private readonly Guid _instanceId = Guid.NewGuid();

    public void Log(string message)
    {
        Console.WriteLine($"[LOG - Instance:{_instanceId.ToString().Substring(0, 8)}] {message}");
    }
}