using System;
using System.Threading;

int contador = 0;
object cerrojo = new object();

void Sumar()
{
    for (int i = 0; i < 100000; i++)
    {
        contador++;

        // lock (cerrojo) { contador++; }

        // Interlocked.Increment(ref contador);
    }
}

for (int j = 0; j < 5; j++)
{
    contador = 0;
    var a = new Thread(Sumar);
    var b = new Thread(Sumar);

    a.Start();
    b.Start();
    a.Join();
    b.Join();

    Console.WriteLine(contador);
}