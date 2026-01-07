using System;
using System.Collections.Generic;
using System.Text;

namespace _20260107.Utils
{
    public static class TextExtensions
    {
        public static void Print (this string text, ConsoleColor color = ConsoleColor.Gray)
        {
            if(color != ConsoleColor.Gray) Console.ForegroundColor = color;

            
            Console.Write(text);

            if(color != ConsoleColor.Gray) Console.ResetColor
        }
        
    }
}
