using System;

class Program
{
    // Delegate que no devuelve nada (void) — ideal para multicast
    delegate void Registro(string mensaje);

    static void GuerdarEnArchivo(string msg)
    {
        Console.WriteLine($" Guardar el Archivo: {msg}");
    }

    static void ImprimirEnConsola(string msg)
    {
        Console.WriteLine($"📱 Imprimir en Consola: {msg}");
    }

    static void EnviarAlAdmin(string msg)
    {
        Console.WriteLine($"🖥️  Enviar al Admin: {msg}");
    }

    static void Main()
    {
        // Creamos el delegate apuntando al primer método
        Registro notificar = EnviarAlAdmin;

        // Agregamos más métodos con +=
        notificar += ImprimirEnConsola;
        notificar += GuerdarEnArchivo;

        // Una sola llamada ejecuta los 3 métodos
        notificar("¡Sistema iniciado correctamente!");

        Console.WriteLine("\n-- Quitamos el SMS --");
        notificar -= EnviarAlAdmin;   // removemos uno

        notificar("Segunda notificación");
    }
}
