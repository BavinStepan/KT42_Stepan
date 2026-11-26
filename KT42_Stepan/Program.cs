using System;

class Program
{
    static void Main()
    {
        Console.WriteLine("3. Несколько FakeResource в отдельном методе");
        CreateFakeResources();
        Console.WriteLine("[метод завершён] финализаторы ещё не вызывались");
        Console.WriteLine();

        Console.WriteLine("GC.Collect() + GC.WaitForPendingFinalizers()");
        GC.Collect();
        GC.WaitForPendingFinalizers();
        Console.WriteLine("[сборка завершена] финализаторы вызваны");
        Console.WriteLine();

        Console.WriteLine("4. ManagedResource в using-блоке");
        using (var resource = new ManagedResource("using"))
        {
            Console.WriteLine("[внутри блока] Dispose ещё не вызывался");
        }
        Console.WriteLine("[после блока] Dispose вызван в конце блока");
        Console.WriteLine();

        Console.WriteLine("Повторный вызов Dispose()");
        var repeated = new ManagedResource("повторный");
        repeated.Dispose();
        repeated.Dispose();
        repeated.Dispose();
        Console.WriteLine("[после трёх вызовов] сообщение напечатано один раз");
        Console.WriteLine();

        Console.WriteLine("5. ManagedResource без using");
        CreateManagedResourceWithoutDispose();
        Console.WriteLine("[метод завершён] Dispose не вызывался, ресурс открыт");
        GC.Collect();
        GC.WaitForPendingFinalizers();
        Console.WriteLine("[сборка завершена] Dispose так и не вызван");
    }

    static void CreateFakeResources()
    {
        for (int i = 1; i <= 3; i++)
        {
            _ = new FakeResource(i);
        }
    }

    static void CreateManagedResourceWithoutDispose()
    {
        _ = new ManagedResource("без using");
    }
}
