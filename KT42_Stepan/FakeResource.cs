using System;

public class FakeResource
{
    private readonly int _id;

    public FakeResource(int id)
    {
        _id = id;
        Console.WriteLine($"[открыт] FakeResource {_id}");
    }

    ~FakeResource()
    {
        Console.WriteLine($"[финализатор] FakeResource {_id}");
    }
}
