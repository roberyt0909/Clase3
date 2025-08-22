// See https://aka.ms/new-console-template for more information
// Console.WriteLine("Hello, World!");
// Aprendiendo estructura de datos
string[] dias_semana = { "lunes", "martes", "miercoles", "jueves", };
Console.WriteLine(dias_semana);
// recorrer toda la lista
for (int i = 0; i < dias_semana.Length; i++)
{
    Console.WriteLine($"el dia es: {i} - {dias_semana[i]} ");
}
// recorriendo con foreach
foreach (var x in dias_semana)
{
    Console.WriteLine($"desde foreach: {x} ");
}
// imprimiendo solo un dato
Console.WriteLine($"solo un dato: {dias_semana[1]}");

// un array vacio
int[] vacio = { };

// usando metodos de array
decimal[] precios = { 2.5m, 3.3m, 4.0m, 4.6m };
// ordenar de forma ascendente
Array.Sort(precios);
Console.WriteLine($"ordenando: {string.Join(", ", precios)}");
//reveritr el array
Array.Reverse(precios);
Console.WriteLine($"revertido: {string.Join(", ", precios)}");

//Listas en c#
List<decimal> notas = new List<decimal>();
foreach (var item in notas)
{
    Console.Write($"mis notas: {item}");
}
// agregando notas
notas.Add(6.8m);
notas.Add(4.7m);
notas.Add(1.7m);

Console.WriteLine($"\n mis notas: {string.Join(", ", notas)}");
// promedio de notas
decimal promedio = notas.Average();
Console.WriteLine($"El promedio de notas es: {promedio:F2} ");

// aprendiendo diccionarios
Dictionary<string, int> estudiantes = new Dictionary<string, int>();
// agregando datos
estudiantes["Julio"] = 16;
estudiantes["Lucia"] = 19;
estudiantes["Juan"] = 18;
// recorrer todo el diccionario
foreach (var item in estudiantes)
{
    Console.WriteLine($" estudiante: {item.Key} - {item.Value} años ");
}

// buscar en base a la clave
if (estudiantes.ContainsKey("Juan"))
{
    Console.WriteLine("si existe");
}
else
{
    Console.WriteLine("No existe en la data");
}

//eliminar un dato
estudiantes.Remove("Juan");
foreach (var item in estudiantes)
{
    Console.WriteLine($" estudiante: {item.Key} - {item.Value} años ");
}

// actualizar datos
estudiantes["Julio"] = 21;
foreach (var item in estudiantes)
{
    Console.WriteLine($" estudiante: {item.Key} - {item.Value} años ");
}

// creando un CRUD basico
    List<Dictionary<string, object>> productos = new List<Dictionary<string, object>>();
while (true)
{
    Console.WriteLine("Programa para productos");
    Console.WriteLine("1. Agregar producto");
    Console.WriteLine("2. Obtener todos los productos");
    Console.WriteLine("3. Actualizar un dato");
    Console.WriteLine("4. Eliminar un dato");
    Console.WriteLine("5. Salir");



    string opcion = Console.ReadLine()!;
    if (opcion == "1")
    {
        Console.WriteLine("Bienvenido a agregar producto");
        Console.WriteLine("agregar producto: ");
        string nombre = Console.ReadLine()!;
        Console.WriteLine("agregar precio");
        decimal precio = decimal.Parse(Console.ReadLine()!);
        Console.WriteLine("Agregar cantidad");
        int cantidad = int.Parse(Console.ReadLine()!);
        var producto = new Dictionary<string, object>();
        producto["nombre"] = nombre;
        producto["precio"] = precio;
        producto["cantidad"] = cantidad;
        productos.Add(producto);
        Console.WriteLine("producto");
    }
    else if (opcion == "2")
    {
        Console.WriteLine("Bienvenido a obtener producto");
        foreach (var item in productos)
        {
            Console.WriteLine($"nombre: {item["nombre"]} - {item["precio"]} - {item["cantidad"]} ");
        }
    }
    else if (opcion == "3")
    {
        Console.WriteLine("Bienvenido a actualizar producto");
    }
    else if (opcion == "4")
    {
        Console.WriteLine("Bienvenido a eliminar producto");
    }
    else if (opcion == "5")
    {
        Console.WriteLine("Bienvenido a salir");
        break;
    }
    else
    {
        Console.WriteLine("Datos invalidos, elige uno correcto");
    }
}