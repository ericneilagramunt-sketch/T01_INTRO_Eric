using System;
using System.Diagnostics;
using System.Threading.Tasks;

async Task Descargar(string nombre, int tiempo)
{
    await Task.Delay(tiempo * 1000);
    Console.WriteLine(nombre + " terminada");
}

var sw = Stopwatch.StartNew();

await Descargar("Descarga 1", 1);
await Descargar("Descarga 2", 2);
await Descargar("Descarga 3", 3);

sw.Stop();
Console.WriteLine("Tiempo secuencial: " + sw.ElapsedMilliseconds + " ms");

sw.Restart();

var t1 = Descargar("Descarga 1", 1);
var t2 = Descargar("Descarga 2", 2);
var t3 = Descargar("Descarga 3", 3);

await Task.WhenAll(t1, t2, t3);

sw.Stop();
Console.WriteLine("Tiempo a la vez: " + sw.ElapsedMilliseconds + " ms");