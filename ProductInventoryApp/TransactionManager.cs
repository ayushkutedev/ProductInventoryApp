using System;

// SCOPED LIFETIME DEMO:
// One instance per "scope" - within the SAME scope, everyone shares
// the same object. A NEW scope gets a brand new object.
public class TransactionManager : ITransactionManager
{
    private readonly Guid _instanceId = Guid.NewGuid();

    public void StartTransaction()
    {
        Console.WriteLine($"[Transaction - Instance:{_instanceId.ToString().Substring(0, 8)}] Transaction started.");
    }
}