using System;
using System.Collections.Generic;
using System.Text;

namespace ClassCOS
{
    public static class Global
    {
        public static int ClassSizeX = 0;
        public static int ClassSizeY = 0;

        public struct Seat
        {
            public int X;
            public int Y;
            public string State;
        }

        public static void Write() 
        {
            // This method is currently empty and can be implemented to write global settings or data as needed.
        }
        public static void Read()
        {
            // This method is currently empty and can be implemented to read global settings or data as needed.
        }
    }
}