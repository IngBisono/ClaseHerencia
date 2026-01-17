using System;

//TODO primary class
public class Empleado
{
    public string Nombre { get; set; }
    public double Salario { get; set; }

    public void Saludar()
    {
        Console.WriteLine($"Hola, mi nombre es {Nombre}. ");
    }

}

//TODO inherited class FROM Empleado
public class Desarrollador : Empleado
{
    public string LenguajePrincipal { get; set; }

    public void MostrarStack()
    {
        Console.WriteLine($"Especialidad: " + $"Programación en {LenguajePrincipal}.");
        Console.WriteLine($"Mi salario es: {Salario}");
    }
}

//Esta clase captura los datos, y los envía a la clase instanciada.
class Program
{
    static void Main(string[] args)
    {
        Desarrollador dev = new Desarrollador();  //instanciacion: crea un objeto que contine una clase.

        dev.Nombre = "Josefa";
        dev.Salario = 3500;

        dev.LenguajePrincipal = "C#";

        dev.Saludar();
        dev.MostrarStack();

    }

}