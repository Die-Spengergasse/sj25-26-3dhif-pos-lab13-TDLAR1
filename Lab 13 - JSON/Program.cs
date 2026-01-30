using Lab_13___JSON;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;

class Program
{
    static void Main()
    {
        // 1. JSON-Datei einlesen
        string jsonText = File.ReadAllText("busnetz.json");

        // 2. In C#-Objekte umwandeln
        Busnetz busnetz = JsonSerializer.Deserialize<Busnetz>(jsonText);

        // 3. Neue Haltestellen hinzufügen
        busnetz.Buslinien[0].Haltestellen.Add(new Haltestelle
        {
            Name = "Freizeitpark",
            Zeit = "08:10"
        });

        busnetz.Buslinien[1].Haltestellen.Add(new Haltestelle
        {
            Name = "Zoo",
            Zeit = "09:15"
        });

        busnetz.Buslinien[1].Haltestellen.Add(new Haltestelle
        {
            Name = "Stadion",
            Zeit = "09:22"
        });

        // Neue Buslinie mit neuem Fahrer hinzufügen
        busnetz.Buslinien.Add(new Buslinie
        {
            LinienNummer = "77",
            Fahrer = "Herr Schneider",
            Haltestellen = new List<Haltestelle>
            {
                new Haltestelle { Name = "Rathaus", Zeit = "10:00" },
                new Haltestelle { Name = "Bergstraße", Zeit = "10:05" },
                new Haltestelle { Name = "Parkallee", Zeit = "10:12" }
            }
        });

        // 4. Als neue JSON-Datei speichern
        var options = new JsonSerializerOptions { WriteIndented = true };
        string neuesJson = JsonSerializer.Serialize(busnetz, options);
        File.WriteAllText("busnetz_neu.json", neuesJson);

        // 5. Ausgabe aller Buslinien
        Console.WriteLine("Busnetz – vollständige Übersicht:");
        Console.WriteLine();

        foreach (var linie in busnetz.Buslinien)
        {
            Console.WriteLine($"Linie {linie.LinienNummer} – Fahrer: {linie.Fahrer}");
            Console.WriteLine("Haltestellen:");

            foreach (var haltestelle in linie.Haltestellen)
            {
                Console.WriteLine($" - {haltestelle.Name} um {haltestelle.Zeit}");
            }

            Console.WriteLine();
        }

        string pfad = Path.GetFullPath("busnetz_neu.json");
        Console.WriteLine($"Neue Datei gespeichert unter:");
        Console.WriteLine(pfad);

        // 6. LINQ-Abfrage testen
        Console.WriteLine();
        Console.WriteLine("LINQ-Test: Haltestellen von Herr Müller:");
        var haltestellen = GetHaltestellenVonFahrer(busnetz, "Herr Müller");
        foreach (var h in haltestellen)
        {
            Console.WriteLine($" - {h.Name} um {h.Zeit}");
        }
    }

    // LINQ-Methode
    public static List<Haltestelle> GetHaltestellenVonFahrer(Busnetz busnetz, string fahrer)
    {
        return busnetz.Buslinien
            .Where(l => l.Fahrer == fahrer)
            .SelectMany(l => l.Haltestellen)
            .ToList();
    }
}