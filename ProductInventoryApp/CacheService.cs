using System;

// TRANSIENT LIFETIME DEMO:
// Every time someone asks for ICacheService, a BRAND NEW object
// is created - never reused, never shared.
public class CacheService : ICacheService
{
    private readonly Guid _instanceId = Guid.NewGuid();

    public void ShowCacheInfo()
    {
        Console.WriteLine($"[Cache - Instance:{_instanceId.ToString().Substring(0, 8)}] Temporary cache created.");
    }
}