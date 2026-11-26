using System;

public class ManagedResource : IDisposable
{
    private readonly string _name;
    private bool _disposed;

    public ManagedResource(string name)
    {
        _name = name;
        Console.WriteLine($"[открыт] ManagedResource {_name}");
    }

    public void Dispose()
    {
        if (_disposed)
        {
            return;
        }

        _disposed = true;
        Console.WriteLine($"[Dispose вызван] ManagedResource {_name}");
    }
}
