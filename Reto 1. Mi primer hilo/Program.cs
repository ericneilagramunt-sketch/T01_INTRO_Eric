using System;
using System.Threading;

Console.WriteLine("Hilo principal ID: " + Environment.CurrentManagedThreadId);

var t = new Thread(() =>
{
    Console.WriteLine("Hilo secundario ID: " + Environment.CurrentManagedThreadId);
    for (int i = 1; i <= 5; i++)
    {
        Console.WriteLine("Hilo: " + i);
        Thread.Sleep(500);
    }
});

t.Start();

for (int i = 1; i <= 5; i++)
{
    Console.WriteLine("Main sigue: " + i);
    Thread.Sleep(500);
}

t.Join();
Console.WriteLine("Fin");