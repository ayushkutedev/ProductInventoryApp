// Used to demonstrate TRANSIENT lifetime.
// A NEW instance is created EVERY single time this is requested.
public interface ICacheService
{
    void ShowCacheInfo();
}