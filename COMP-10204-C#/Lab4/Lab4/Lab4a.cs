using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab1
/// <summary>
/// I, Churchill Daniel, 000983683 certify that this material is my original work.
/// No other person's work has been used without due acknowledgement.
/// </summary>
{
    internal class Lab4a
    {
        /// <summary>
        /// The Main method reads the txt file calls the read method that gets back the array
        /// runs a while loop that then gets choice from the user and continues to run till the user enters 6 to exit
        /// <param name="args">(unused)</param>
        /// </summary>
        private static void Main(string[] args)
        {
            string path = "..//..//employees.txt";

            List<Employee> employees = Read(path);

            bool running = true;
            while (running)
            {
                string choice = DisplayMenu();

                switch (choice)
                {
                    case "1": 
                    case "2":
                    case "3":
                    case "4":
                    case "5":
                        Employee.SortNum = choice;
                        employees.Sort();
                        DisplayTable(employees);
                        break;
                    case "6":
                        running = false;
                        break;

                    default:
                        Console.WriteLine("Invalid choice please enter a number between 1 to 6.");
                        break;
                }
            }
        }

        /// <summary>
        /// Display's the choice screen for the user to select what
        /// action is to be made
        /// it returns a string 
        /// </summary>
        static string DisplayMenu()
        {
            string choice;
            Console.WriteLine();
            Console.WriteLine("1. Sort by Employee Name");
            Console.WriteLine("2. Sort by Employee Number");
            Console.WriteLine("3. Sort by Employee Pay Rate");
            Console.WriteLine("4. Sort by Employee Hours");
            Console.WriteLine("5. Sort by Employee Gross Pay");
            Console.WriteLine();
            Console.WriteLine("6. Exit");
            Console.Write("Enter choice: ");
            choice = Console.ReadLine();
            Console.WriteLine();
            return choice;
        }

        /// <summary>
        /// Read method
        /// uses the built-in file IO creates an array of type Employee with a size of 100
        /// and inserts the content of the txt into the array and returns an array
        ///<param name="path">String type to the file path of the txt</param>
        /// </summary>
        static List<Employee> Read(string path)
        {
            
            List<Employee> employee = new List<Employee>();


            try
            {
                StreamReader reader = new StreamReader(path);
                while (!reader.EndOfStream)
                {
                    string line = reader.ReadLine();
                    string[] explode = line.Split(',');

                    string name = explode[0];
                    int number = int.Parse(explode[1]);
                    decimal rate = decimal.Parse(explode[2]);
                    double hours = double.Parse(explode[3]);

                    Employee e = new Employee(name, number, rate, hours);
                    employee.Add(e);
                    
                }
            }
            catch (Exception e)
            {
                Console.WriteLine(e);
            }

            return employee;
        }

        /// <summary>
        /// Display's a formatted out-put of the table to show the sort
        /// <param name="employees">The array that is to be displayed</param>
        /// </summary>
        private static void DisplayTable(List<Employee> employees)
        {
            Console.WriteLine();
            Console.WriteLine($"{"Name",-20}{"Number",-10}{"Rate",-10}{"Hours",-10}{"Gross Pay",-12}");
            Console.WriteLine(new string('-', 62));

            foreach (Employee e in employees)
            {
                if (e == null)
                {
                    break;
                }

                Console.WriteLine(
                    $"{e.Name,-20}{e.Number,-10}{e.Rate,-10:C}{e.Hours,-10:F2}{e.Gross,-12:C}"
                );
            }
        }
    }
}
