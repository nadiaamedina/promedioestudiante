using System;

// Clase base Persona
class Persona
{
    public string Nombre { get; set; }

    public Persona(string nombre)
    {
        Nombre = nombre;
    }

    public override string ToString()
    {
        return $"Persona: {Nombre}";
    }
}

// Clase Estudiante que hereda de Persona
class Estudiante : Persona
{
    public double[] Notas { get; set; }

    public Estudiante(string nombre, double[] notas) : base(nombre)
    {
        Notas = notas;
    }

    // Método para calcular el promedio
    public double CalcularPromedio()
    {
        double suma = 0;
        foreach (double nota in Notas)
        {
            suma += nota;
        }
        return suma / Notas.Length;
    }

    // Determinar si aprueba o reprueba
    public string ObtenerResultado()
    {
        return CalcularPromedio() >= 6 ? "aprobada" : "reprobada";
    }

    // Polimorfismo: sobrescribir ToString
    public override string ToString()
    {
        double promedio = CalcularPromedio();
        string resultado = ObtenerResultado();
        return $"{Nombre} tiene un promedio de {promedio:F2} y está {resultado}";
    }
}

class Program
{
    static void Main(string[] args)
    {
        // Pedir nombre
        Console.Write("Ingrese el nombre del estudiante: ");
        string nombre = Console.ReadLine();

        // Pedir 3 notas
        double[] notas = new double[3];
        for (int i = 0; i < 3; i++)
        {
            Console.Write($"Ingrese nota {i + 1}: ");
            notas[i] = double.Parse(Console.ReadLine());
        }

        // Crear objeto Estudiante
        Estudiante estudiante = new Estudiante(nombre, notas);

        // Mostrar resultado usando ToString (polimorfismo)
        Console.WriteLine(estudiante.ToString());
    }
}