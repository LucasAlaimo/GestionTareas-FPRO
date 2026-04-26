using GestionTareas;

List<Tarea> tareas = new List<Tarea>();
int siguienteId = 1;
string rutaArchivo = "tareas.txt";

int opcion;

do
{
    Console.WriteLine("\n--- GESTIÓN DE TAREAS ---");
    Console.WriteLine("1. Crear tarea");
    Console.WriteLine("2. Buscar tareas por tipo");
    Console.WriteLine("3. Eliminar tarea");
    Console.WriteLine("4. Exportar tareas");
    Console.WriteLine("5. Importar tareas");
    Console.WriteLine("6. Mostrar todas las tareas");
    Console.WriteLine("0. Salir");
    Console.Write("Elige una opción: ");

    bool opcionValida = int.TryParse(Console.ReadLine(), out opcion);

    if (!opcionValida)
    {
        Console.WriteLine("Introduce un número válido.");
        continue;
    }

    switch (opcion)
    {
        case 1:
            CrearTarea();
            break;

        case 2:
            BuscarPorTipo();
            break;

        case 3:
            EliminarTarea();
            break;

        case 4:
            ExportarTareas();
            break;

        case 5:
            ImportarTareas();
            break;

        case 6:
            MostrarTareas();
            break;

        case 0:
            Console.WriteLine("Saliendo del programa...");
            break;

        default:
            Console.WriteLine("Opción no válida.");
            break;
    }

} while (opcion != 0);


void CrearTarea()
{
    Console.Write("Nombre de la tarea: ");
    string nombre = Console.ReadLine() ?? "";

    Console.Write("Descripción de la tarea: ");
    string descripcion = Console.ReadLine() ?? "";

    TipoTarea tipo = PedirTipo();

    Console.Write("¿Es prioritaria? true/false: ");
    bool prioridad;

    while (!bool.TryParse(Console.ReadLine(), out prioridad))
    {
        Console.Write("Valor incorrecto. Escribe true o false: ");
    }

    Tarea nuevaTarea = new Tarea(siguienteId, nombre, descripcion, tipo, prioridad);
    tareas.Add(nuevaTarea);
    siguienteId++;

    Console.WriteLine("Tarea creada correctamente.");
}


TipoTarea PedirTipo()
{
    TipoTarea tipo;

    Console.Write("Tipo de tarea persona/trabajo/ocio: ");

    while (!Enum.TryParse(Console.ReadLine(), true, out tipo) ||
           !Enum.IsDefined(typeof(TipoTarea), tipo))
    {
        Console.Write("Tipo incorrecto. Escribe persona, trabajo u ocio: ");
    }

    return tipo;
}


void BuscarPorTipo()
{
    TipoTarea tipoBuscado = PedirTipo();

    List<Tarea> tareasEncontradas = tareas
        .Where(t => t.Tipo == tipoBuscado)
        .ToList();

    if (tareasEncontradas.Count == 0)
    {
        Console.WriteLine("No hay tareas de ese tipo.");
        return;
    }

    foreach (Tarea tarea in tareasEncontradas)
    {
        Console.WriteLine(tarea);
    }
}


void EliminarTarea()
{
    Console.Write("Introduce el ID de la tarea a eliminar: ");
    int id;

    while (!int.TryParse(Console.ReadLine(), out id))
    {
        Console.Write("ID incorrecto. Introduce un número: ");
    }

    Tarea? tareaEliminar = tareas.FirstOrDefault(t => t.Id == id);

    if (tareaEliminar == null)
    {
        Console.WriteLine("No existe una tarea con ese ID.");
        return;
    }

    tareas.Remove(tareaEliminar);
    Console.WriteLine("Tarea eliminada correctamente.");
}


void ExportarTareas()
{
    using StreamWriter writer = new StreamWriter(rutaArchivo);

    foreach (Tarea tarea in tareas)
    {
        writer.WriteLine($"{tarea.Id};{tarea.Nombre};{tarea.Descripcion};{tarea.Tipo};{tarea.Prioridad}");
    }

    Console.WriteLine("Tareas exportadas correctamente en tareas.txt.");
}


void ImportarTareas()
{
    if (!File.Exists(rutaArchivo))
    {
        Console.WriteLine("No existe el archivo tareas.txt.");
        return;
    }

    tareas.Clear();

    string[] lineas = File.ReadAllLines(rutaArchivo);

    foreach (string linea in lineas)
    {
        string[] datos = linea.Split(';');

        if (datos.Length == 5)
        {
            int id = int.Parse(datos[0]);
            string nombre = datos[1];
            string descripcion = datos[2];
            TipoTarea tipo = Enum.Parse<TipoTarea>(datos[3]);
            bool prioridad = bool.Parse(datos[4]);

            Tarea tarea = new Tarea(id, nombre, descripcion, tipo, prioridad);
            tareas.Add(tarea);

            if (id >= siguienteId)
            {
                siguienteId = id + 1;
            }
        }
    }

    Console.WriteLine("Tareas importadas correctamente.");
}


void MostrarTareas()
{
    if (tareas.Count == 0)
    {
        Console.WriteLine("No hay tareas guardadas.");
        return;
    }

    foreach (Tarea tarea in tareas)
    {
        Console.WriteLine(tarea);
    }
}