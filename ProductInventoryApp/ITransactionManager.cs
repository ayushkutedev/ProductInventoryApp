// Used to demonstrate SCOPED lifetime.
// In a real web app, "scoped" means one instance per HTTP request.
// In our console app, we simulate this with manually created scopes.
public interface ITransactionManager
{
    void StartTransaction();
}