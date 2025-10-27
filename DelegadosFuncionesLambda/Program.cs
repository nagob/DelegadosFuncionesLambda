PrimerEjercicio();
Console.WriteLine("----------------");
SegundoEjercicio();
Console.ReadLine();
void SegundoEjercicio()
{
    GestorEventos gestorEventos = new();
    SuscripcionEmail suscripcionEmail = new();
    SuscripcionSMS sms = new();

    gestorEventos.OnNotificar += suscripcionEmail.EnviarAlerta;
    gestorEventos.OnNotificar += sms.EnviarAlerta;

    gestorEventos.DispararNotificacion("Alerta Critica De Servidor");
    gestorEventos.DispararNotificacion("Servidor OK, Error corregido");

    Console.ReadLine();
}

static void PrimerEjercicio()
{
    List<int> listaProcesar = new();
    Random ram = new();
    for (int i = 0; i < 4; i++)
    {
        listaProcesar.Add(ram.Next(1, 10));
    }

    procesarLista lista = new();
    var resultado1 = lista.Procesar(listaProcesar, x => x * 2);
    var resultado2 = lista.Procesar(listaProcesar, x => x + 10);
    var resultado3 = lista.Procesar(listaProcesar, x => x * x);

    foreach (var item in resultado1)
    {
        Console.WriteLine($"Duplicar {item}");
    }

    foreach (var item in resultado2)
    {
        Console.WriteLine($"SumarDiez {item}");
    }

    foreach (var item in resultado3)
    {
        Console.WriteLine($"Cuadrado {item}");
    }

}

public class procesarLista
{
    public List<int> Procesar (List<int> lista, Func<int, int> operacion)
    {
        List<int> result = new();

        foreach (int item in lista)
        {
            result.Add(operacion(item));
        }

        return result;
    }


}

public class GestorEventos
{
    public Action<string> OnNotificar;

    public void DispararNotificacion(string notificacion)
    {
        OnNotificar?.Invoke(notificacion);
    }
}

public class SuscripcionEmail
{
    public void EnviarAlerta(string notificacion)
    {
        Console.WriteLine($"Email Recibido :{notificacion}");
    }
}
public class SuscripcionSMS
{
    public void EnviarAlerta(string notificacion)
    {
        Console.WriteLine($"SMS Recibido :{notificacion}");
    }
}