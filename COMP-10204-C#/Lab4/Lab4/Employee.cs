using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab1
/// <summary>
/// I, Churchill Daniel, 000983683 certify that this material is my original work.
/// No other person's work has been used without due acknowledgement.
///
/// This is a class called Employee used to handle the data gotten from the txt
/// </summary>
{
    internal class Employee : IComparable
    {
        public string Name { get;  set; }
        public int Number { get;  set; }
        public decimal Rate { get;  set; }
        public double Hours { get;  set; }
        public decimal Gross { get;  set; }

        public static string SortNum { get; set; } = "1";

        /// <summary>
        /// Constructor for the class to set the value
        /// when you make an instance of the class
        /// </summary>
        /// <param name="name">Employee's full name</param>
        /// <param name="number">Employee number</param>
        /// <param name="rate">Hourly pay rate</param>
        /// <param name="hours">Hours worked</param>
        public Employee(string name, int number, decimal rate, double hours)
        {
            Name = name;
            Number = number;
            Rate = rate;
            Hours = hours;
            CalculateGross();
        }

       

        /// <summary>
        /// This method uses the formula giving in the assignment not to calculate the Gross and assigns it
        /// when you make the class instance
        /// </summary>
        private void CalculateGross()
        {
            if (Hours > 40.0)
            {
                double overtimeHours = Hours - 40.0;
                Gross = (40.0m * Rate) + ((decimal)overtimeHours * Rate * 1.5m);
            }
            else
            {
                Gross = (decimal)Hours * Rate;
            }
        }

        /// <summary>
        /// Compares two employees based on the selected sort option.
        /// </summary>
        /// <param name="obj">The employee to compare with.</param>
        /// <returns>A number showing the sort order of the two employees.</returns>
        public int CompareTo(object obj)
        {
            if(obj == null)
            {
                return 1;
            }

            Employee other  = obj as Employee;

            if(other == null)
            {
                throw new ArgumentException("Object is not an Employee");
            }

            switch (SortNum)
            {
                case "2":
                    return Number.CompareTo(other.Number);
                case "3":
                    return other.Rate.CompareTo(Rate);
                case "4":
                    return other.Hours.CompareTo(Hours);
                case "5":
                    return other.Gross.CompareTo(Gross);
                default:
                    return Name.CompareTo(other.Name);
            }
        }

        /// <summary>
        /// Override the built-in ToString method
        /// </summary>
        /// <returns>A formatted string method</returns>
        public override string ToString()
        {
            return $"{Name}, {Number}, {Rate}, {Hours}, {Gross}";
        }
    }
}
