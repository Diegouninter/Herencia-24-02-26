using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace Herencia
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Perro objPerro = new Perro();
            objPerro.Imprimir();

            Gato objGato = new Gato();
            objGato.Imprimir();

            Pollo objPollo = new Pollo();
            objPollo.Imprimir();
            Console.ReadKey();

        }
    }
}

public class Animal
{
    public string Nombre { get; set; }
    public int Edad { get; set; }
    public string Alimentacion { get; set; }

}
public class Perro : Animal
{
    public string Raza { get; set; }
    public Perro()
    { 
        Nombre = "Firulais";
        Edad = 5;
        Alimentacion = "croquetas";
    }
    public void Imprimir()
    {
        Console.WriteLine($"¡Soy un perro, me llamo {Nombre}, tengo {Edad} años, como {Alimentacion} y hago Guau!");
    }
}
public class Gato : Animal
{
    public string Color { get; set; }
    public Gato()
    {
        Nombre = "Michi";
        Edad = 3;
        Alimentacion = "pescado";
    }
    public void Imprimir()
    {
        Console.WriteLine($"¡Soy un gato, me llamo {Nombre}, tengo {Edad} años, como {Alimentacion} y hago miau!");
    }
}
public class Pollo : Animal
{
    public string Tipo { get; set; }
    public Pollo()
    {
        Nombre = "Pio";
        Edad = 2;
        Alimentacion = "granos";
    }
    public void Imprimir()
    {
        Console.WriteLine($"¡Soy un pollo, me llamo {Nombre}, tengo {Edad} años, como {Alimentacion} y hago kikiriki!");
    }
}


