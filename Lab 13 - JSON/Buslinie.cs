using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab_13___JSON
{
    public class Buslinie
    {
        public string LinienNummer { get; set; }
        public string Fahrer { get; set; }
        public List<Haltestelle> Haltestellen { get; set; } = new List<Haltestelle>();
    }
    }
