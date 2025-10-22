using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MACROMAKER
{
    internal class MacroEvent
    {
        public string Type { get; set; }       // "key" o "mouse"
        public string Action { get; set; }     // "down", "up", "click"
        public int X { get; set; }
        public int Y { get; set; }
        public int KeyCode { get; set; }
        public double Time { get; set; }
    }
}
