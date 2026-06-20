using System;
class Mapas
{
    static void Main(string[] args)
    {
        Dictionary<string, int> Frutas = new Dictionary<string, int>();
        Frutas.Add("Banana", 10);
        Frutas.Add("Manza", 11);
        Frutas.Add("Naranja", 5);
        Console.WriteLine("Cantidad de Bananas: " + Frutas["Banana"]);
        Console.WriteLine("Cantidad de Manzanas: " + Frutas["Manza"]);
        Console.WriteLine("Cantidad de Naranjas: " + Frutas["Naranja"]);

        Console.WriteLine(Frutas["Banana"]);

        Console.WriteLine("------------------------------");
        
        Dictionary<string, string> Capitales = new Dictionary<string, string>();
        Capitales.Add("España", "Madrid");
        Capitales.Add("Francia", "París");
        Capitales.Add("Italia", "Roma");
        Console.WriteLine("Capital de España: " + Capitales["España"]);
        Console.WriteLine("Capital de Francia: " + Capitales["Francia"]);
        Console.WriteLine("Capital de Italia: " + Capitales["Italia"]);

        Console.WriteLine("------------------------------");

        foreach (var fruta in Frutas)
        {
            Console.WriteLine("Fruta: " + fruta.Key + ", Cantidad: " + fruta.Value);
        }

        Dictionary<int, string> Clave = new Dictionary<int, string>();
        Clave.Add(1, "Hola");
        Clave.Add(2, "Mundo");
        Console.WriteLine("Clave 1: " + Clave[1]);
        Console.WriteLine("Clave 2: " + Clave[2]);

        foreach(var claves in Clave)
        {
            Console.WriteLine("Clave: " + claves.Key + ", Valor: " + claves.Value);
        } 

        Console.WriteLine(Clave.ContainsKey(1));
        Console.WriteLine(Clave.Values.Contains("Hola"));
        Console.WriteLine(Clave.Count);
        Clave.Clear();

        Console.WriteLine("Lista de los mapas");
        List<int> Mapas = new List<int>();
        Mapas.Add(1);
        Mapas.Add(2);
        Mapas.Add(3);
        Mapas.Remove(1);
        foreach(var mapa in Mapas)
        {
            Console.WriteLine("Mapa: " + mapa);
        }
        Console.ReadKey();
    }
}