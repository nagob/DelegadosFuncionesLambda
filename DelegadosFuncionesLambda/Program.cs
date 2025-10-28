PrimerEjercicio();
Console.WriteLine("----------------");
SegundoEjercicio();
TercerEjercicio();
CuartoEjercicio();
Console.ReadLine();

void TercerEjercicio()
{
    Predicate<Empleado> filtroventas = x => x.Depto == "Ventas";
    Predicate<Empleado> filtroSalario = x => x.Salario > 50000;

    Action<Empleado> accionAumentoSalario = e =>
    {
        e.Salario *= 1.10m;
        Console.WriteLine($"{e.Nombre} su nuevo salior es {e.Salario}");
    };

    Action<Empleado> accionMensaje = e => Console.WriteLine($"{e.Nombre} le damos un Mensaje de Reconocimiento");


    GestorRRHH gestorRRHH = new GestorRRHH();
    gestorRRHH.AplicarCondicional(filtroventas, accionAumentoSalario);
    gestorRRHH.AplicarCondicional(filtroSalario, accionMensaje);

}

void CuartoEjercicio()
{
    List<EmpleadoReal> listado = [
        new() {
            Nombre = "Ramon",
            Depto = "Despacho",
            Salario = 50000,
            AñosAntiguedad = 3
        },
        new() {
            Nombre = "Jose",
            Depto = "Ventas",
            Salario = 20000,
            AñosAntiguedad = 5
       },
        new() {
            Nombre = "Juan",
            Depto = "Ventas",
            Salario = 70000,
            AñosAntiguedad = 3
        },
        new() {
            Nombre = "Alberto",
            Depto = "TI",
            Salario = 55000,
            AñosAntiguedad = 7
        },
        new() {
            Nombre = "Omar",
            Depto = "RRHH",
            Salario = 45000,
            AñosAntiguedad = 6
        }
    ];

    var veteranos = listado.Where(x => x.AñosAntiguedad >= 5);
    Func<EmpleadoReal, decimal> calculoBono = (e) =>
    {
        return (e.Salario *= 0.05m) + (e.AñosAntiguedad * 100m);
    };

    var reporteVeteranos = listado
         .Where(e => e.AñosAntiguedad >= 5)
         .Select(e => new
         {
             NombreVeterano = e.Nombre,
             Bono = calculoBono(e)
         }).ToList();

    foreach (var item in reporteVeteranos)
    {
        Console.WriteLine($"Veterano : {item.NombreVeterano}, Bono Total: {item.Bono}");
    }
}

void SegundoEjercicio()
{
    GestorEventos gestorEventos = new();
    SuscripcionEmail suscripcionEmail = new();
    SuscripcionSMS sms = new();

    gestorEventos.OnNotificar += suscripcionEmail.EnviarAlerta;
    gestorEventos.OnNotificar += sms.EnviarAlerta;

    gestorEventos.DispararNotificacion("Alerta Critica De Servidor");
    gestorEventos.DispararNotificacion("Servidor OK, Error corregido");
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
        List<int> result = [];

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
public class Empleado
{
    public string Nombre { get; set; }
    public string Depto { get; set; }
    public decimal Salario { get; set; }
}

public class EmpleadoReal : Empleado
{
    public int AñosAntiguedad { get; set; }
}

public class GestorRRHH
{
    List<Empleado> listado = [
        new() {
            Nombre = "Ramon",
            Depto = "Despacho",
            Salario = 50000
        },
        new() {
            Nombre = "Jose",
            Depto = "Ventas",
            Salario = 20000
       },
        new() {
            Nombre = "Juan",
            Depto = "Ventas",
            Salario = 70000
        },
        new() {
            Nombre = "Alberto",
            Depto = "TI",
            Salario = 55000
        },
        new() {
            Nombre = "Omar",
            Depto = "RRHH",
            Salario = 45000
        }
    ];

    public void AplicarCondicional(Predicate<Empleado> filtro, Action<Empleado> accion)
    {
        foreach (var item in listado)
        {
            if (filtro(item))
            {
                accion(item);
            }
        }
    }
}

