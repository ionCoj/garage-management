using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using Ex03.GarageLogic;

namespace Ex03.ConsoleUI
{
    class Program
    {
        public readonly static string path = "VehiclesDB.txt";
        public static void Main()
        {
            UserInterface UI = new UserInterface();
            UI.Run();
        }

        

    }
}
