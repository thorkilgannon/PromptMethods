using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PromptMethods.UI
{
    public class Printer
    {
        public static void PrintHeader()
        {
            Console.Clear();
            Console.WriteLine("About you");
            Console.WriteLine("============================");
        }
        public static void PrintAboutMe(string fname, string lname, DateTime dob, int age, string status)
        {
            Console.WriteLine($"Name: {lname}, {fname}");
            Console.WriteLine($"Age: {age}");
            Console.WriteLine($"DOB: {dob:d}");
            Console.WriteLine($"Marital Status: {status}");
        }
    }
}