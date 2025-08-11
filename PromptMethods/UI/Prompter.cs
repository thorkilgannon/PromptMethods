using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PromptMethods.UI
{
    /// <summary>
    /// Contains methods for prompting users.
    /// </summary>
    public static class Prompter
    {
        /// <summary>
        /// Prompts the user for a non-zero length string.
        /// </summary>
        /// <param name="prompt">The text you want to display to the user as a prompt.</param>
        /// <returns>A non-zero length string.</returns>
        public static string GetRequiredString(string prompt)
        {
            string result;

            do 
            {
                Console.Write(prompt);
                result = Console.ReadLine().Trim();

                if (!string.IsNullOrEmpty(result))
                {
                    return result;
                }
                else
                {
                    Console.WriteLine("You must enter at least one character!");
                }
            }
            while (true);
        }
        public static DateTime GetPastDate(string prompt)
        {
            bool isDateTime;
            DateTime result;

            do 
            {
                Console.Write(prompt);
                string input = Console.ReadLine();

                isDateTime = DateTime.TryParseExact(
                    input,
                    "dd/MM/yyyy",
                    null,
                    System.Globalization.DateTimeStyles.None,
                    out result 
                );

                if (isDateTime && result < DateTime.Now)
                    return result;
                else
                    Console.WriteLine("Please enter a valid past date (dd-mm-yyyy).");
            }
            while(true);
        }
        public static int GetIntInRange(string prompt, int min, int max)
        {
            int result;

            do
            {
                Console.Write(prompt);
                int.TryParse(Console.ReadLine(), out result);

                if (result >= min && result <= max)
                    return result;
                else
                    Console.WriteLine("Please enter a valid age.");

            } while (true);
        }
        public static string GetMaritalStatus()
        {
            string result;

            do
            {
                Console.Write("Marital Status (S)ingle, (M)arried: ");
                result = Console.ReadLine();

                if (!string.IsNullOrEmpty(result) && result.ToLower() == "s" )
                {
                    return "Single";
                }
                else if (!string.IsNullOrEmpty(result) && result.ToLower() == "m")
                {
                    return "Married";
                }
                else
                {
                    Console.WriteLine("You must enter 'S' or 'M'.");
                }
            }
            while (true);
        }
    }
}
