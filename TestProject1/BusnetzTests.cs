namespace TestProject1

{
    using Xunit;
    using System.Collections.Generic;
    using System.Linq;
    using Lab_13___JSON;
    public class BusnetzTests
    {
        [Fact]
        public void Test_Datenklassen_Erstellen()
        {
            // Arrange & Act
            var haltestelle = new Haltestelle
            {
                Name = "Testplatz",
                Zeit = "10:00"
            };

            var buslinie = new Buslinie
            {
                LinienNummer = "99",
                Fahrer = "Test Fahrer",
                Haltestellen = new List<Haltestelle> { haltestelle }
            };

            var busnetz = new Busnetz
            {
                Buslinien = new List<Buslinie> { buslinie }
            };

            // Assert
            Assert.Equal("99", busnetz.Buslinien[0].LinienNummer);
            Assert.Equal("Test Fahrer", busnetz.Buslinien[0].Fahrer);
            Assert.Equal(1, busnetz.Buslinien[0].Haltestellen.Count);
            Assert.Equal("Testplatz", busnetz.Buslinien[0].Haltestellen[0].Name);
        }

        [Fact]
        public void Test_GetHaltestellenVonFahrer_GibtKorrekteAnzahl()
        {
            // Arrange
            var busnetz = new Busnetz
            {
                Buslinien = new List<Buslinie>
            {
                new Buslinie
                {
                    LinienNummer = "42",
                    Fahrer = "Herr Müller",
                    Haltestellen = new List<Haltestelle>
                    {
                        new Haltestelle { Name = "Zentralplatz", Zeit = "08:00" },
                        new Haltestelle { Name = "Schulzentrum", Zeit = "08:05" }
                    }
                },
                new Buslinie
                {
                    LinienNummer = "55",
                    Fahrer = "Frau Becker",
                    Haltestellen = new List<Haltestelle>
                    {
                        new Haltestelle { Name = "Hauptbahnhof", Zeit = "09:00" }
                    }
                }
            }
            };

            // Act
            var haltestellen = GetHaltestellenVonFahrer(busnetz, "Herr Müller");

            // Assert
            Assert.Equal(2, haltestellen.Count);
            Assert.Contains(haltestellen, h => h.Name == "Zentralplatz");
            Assert.Contains(haltestellen, h => h.Name == "Schulzentrum");
        }

        [Fact]
        public void Test_GetHaltestellenVonFahrer_FahrerNichtGefunden()
        {
            // Arrange
            var busnetz = new Busnetz
            {
                Buslinien = new List<Buslinie>
            {
                new Buslinie
                {
                    LinienNummer = "42",
                    Fahrer = "Herr Müller",
                    Haltestellen = new List<Haltestelle>()
                }
            }
            };

            // Act
            var haltestellen = GetHaltestellenVonFahrer(busnetz, "Herr Schmidt");

            // Assert
            Assert.Equal(0, haltestellen.Count);
        }

        // LINQ-Methode (gleiche wie in Program.cs)
        private List<Haltestelle> GetHaltestellenVonFahrer(Busnetz busnetz, string fahrer)
        {
            return busnetz.Buslinien
                .Where(l => l.Fahrer == fahrer)
                .SelectMany(l => l.Haltestellen)
                .ToList();
        }
    }
}
