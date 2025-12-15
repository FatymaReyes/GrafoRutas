using System;
using System.Collections.Generic;

public class GrafoRutas
{
    // Usamos un Diccionario: Clave = Ciudad, Valor = Lista de ciudades conectadas
    private Dictionary<string, List<string>> adjList;

    public GrafoRutas()
    {
        adjList = new Dictionary<string, List<string>>();
    }

    // 1. Agregar un Vértice (Ciudad)
    public void AgregarCiudad(string ciudad)
    {
        if (!adjList.ContainsKey(ciudad))
        {
            adjList[ciudad] = new List<string>();
        }
    }

    // 2. Agregar una Arista (Ruta entre dos ciudades)
    // Es "no dirigido": si vas de A a B, puedes ir de B a A.
    public void AgregarRuta(string ciudadOrigen, string ciudadDestino)
    {
        // Asegurarnos de que ambas ciudades existan
        if (!adjList.ContainsKey(ciudadOrigen)) AgregarCiudad(ciudadOrigen);
        if (!adjList.ContainsKey(ciudadDestino)) AgregarCiudad(ciudadDestino);

        // Crear la conexión (ida y vuelta)
        adjList[ciudadOrigen].Add(ciudadDestino);
        adjList[ciudadDestino].Add(ciudadOrigen);
    }

    // 3. Algoritmo BFS: ¿Existe camino entre A y B?
    public bool ExisteRuta(string inicio, string fin)
    {
        if (!adjList.ContainsKey(inicio) || !adjList.ContainsKey(fin))
            return false;

        var visitados = new HashSet<string>();
        var cola = new Queue<string>();

        cola.Enqueue(inicio);
        visitados.Add(inicio);

        while (cola.Count > 0)
        {
            string actual = cola.Dequeue();

            if (actual == fin) return true; // ¡Llegamos!

            // Revisar vecinos
            foreach (var vecino in adjList[actual])
            {
                if (!visitados.Contains(vecino))
                {
                    visitados.Add(vecino);
                    cola.Enqueue(vecino);
                }
            }
        }
        return false;
    }

    public void ImprimirMapa()
    {
        foreach (var ciudad in adjList)
        {
            Console.Write($"{ciudad.Key} conecta con: ");
            Console.WriteLine(string.Join(", ", ciudad.Value));
        }
    }
}

class Program
{
    static void Main(string[] args)
    {
        GrafoRutas mapa = new GrafoRutas();

        // Construir el grafo (Mapa)
        mapa.AgregarRuta("Madrid", "Barcelona");
        mapa.AgregarRuta("Barcelona", "Paris");
        mapa.AgregarRuta("Madrid", "Lisboa");
        mapa.AgregarRuta("Paris", "Londres");
        mapa.AgregarRuta("Roma", "Milan"); // Roma y Milan están aisladas del resto

        Console.WriteLine("--- Mapa de Conexiones ---");
        mapa.ImprimirMapa();

        Console.WriteLine("\n--- Buscando Rutas ---");

        string origen = "Lisboa";
        string destino = "Londres";
        // Ruta esperada: Lisboa -> Madrid -> Barcelona -> Paris -> Londres
        bool esPosible = mapa.ExisteRuta(origen, destino);
        Console.WriteLine($"¿Es posible ir de {origen} a {destino}?: {esPosible}");

        origen = "Madrid";
        destino = "Roma";
        esPosible = mapa.ExisteRuta(origen, destino);
        Console.WriteLine($"¿Es posible ir de {origen} a {destino}?: {esPosible}");
    }
}