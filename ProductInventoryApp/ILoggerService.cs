// Simple logging contract - used to demonstrate SINGLETON lifetime.
// One single LoggerService instance will be shared across the ENTIRE app.
public interface ILoggerService
{
    void Log(string message);
}