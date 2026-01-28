using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClinicPatientManagementSystem
{
    class Patient
    {
        public string Name { get; set; }
        public int Age { get; set; }
        public string MedicalCondition { get; set; }


        public void Display()
        {
            Console.WriteLine($"Name: {Name}, Age: {Age}, Condition: {MedicalCondition}");
        }

    }
    internal class Program
    {
        static List<Patient> patients = new List<Patient>();

        static void Main(string[] args)
        {
            bool running = true;

            while (running)
            {
                Console.Clear();
                Console.WriteLine("=== Welcome to RANDS Health Clinic ===");
                Console.WriteLine("1. Add Patient");
                Console.WriteLine("2. Remove Patient");
                Console.WriteLine("3. Search Patient");
                Console.WriteLine("4. Display All Patients");
                Console.WriteLine("5. Exit");
                Console.Write("Please select an option (1-5): ");

                string choice = Console.ReadLine();
                switch (choice)
                {
                    case "1":
                        AddPatient();
                        break;
                    case "2":
                        RemovePatient();
                        break;
                    case "3":
                        SearchPatient();
                        break;
                    case "4":
                        DisplayAllPatients();
                        break;
                    case "5":
                        ExitSystem();
                        running = false;
                        break;
                    default:
                        Console.WriteLine("Invalid option. Press Enter to try again.");
                        Console.ReadLine();
                        break;
                }
            }
        }

        static void AddPatient()
        {
            Console.WriteLine("\n-- Add New Patient --");
            Console.Write("Enter name: ");
            string name = Console.ReadLine();
            Console.Write("Enter age: ");
            int age = int.Parse(Console.ReadLine());
            Console.Write("Enter medical condition: ");
            string condition = Console.ReadLine();

            patients.Add(new Patient { Name = name, Age = age, MedicalCondition = condition });
            Console.WriteLine("Patient added successfully!");
            Pause();
        }

        static void RemovePatient()
        {
            Console.WriteLine("\n-- Remove Patient --");
            Console.Write("Enter name of patient to remove: ");
            string name = Console.ReadLine();
            Patient found = patients.Find(p => p.Name.Equals(name, StringComparison.OrdinalIgnoreCase));

            if (found != null)
            {
                patients.Remove(found);
                Console.WriteLine("Patient removed successfully.");
            }
            else
            {
                Console.WriteLine("Patient not found.");
            }
            Pause();
        }

        static void SearchPatient()
        {
            Console.WriteLine("\n-- Search Patient --");
            Console.Write("Enter name of patient to search: ");
            string name = Console.ReadLine();
            Patient found = patients.Find(p => p.Name.Equals(name, StringComparison.OrdinalIgnoreCase));

            if (found != null)
            {
                Console.WriteLine("Patient found:");
                found.Display();
            }
            else
            {
                Console.WriteLine("Patient not found.");
            }
            Pause();
        }

        static void DisplayAllPatients()
        {
            Console.WriteLine("\n-- Patient List --");

            if (patients.Count == 0)
            {
                Console.WriteLine("No patient records to display.");
            }
            else
            {
                foreach (var patient in patients)
                {
                    patient.Display();
                }
            }
            Pause();
        }

        static void ExitSystem()
        {
            Console.WriteLine("\nThank you for using RANDS Health Clinic System.");
            Console.WriteLine("Goodbye!");
        }

        static void Pause()
        {
            Console.WriteLine("\nPress Enter to return to the main menu...");
            Console.ReadLine();
        }
    }
}
