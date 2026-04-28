using System;
using System.Collections.Generic;

namespace EmfuleniMunicipality
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== Welcome to Emfuleni Municipality Service Desk ===");

            // create manager to handle requests
            UtilitiesManager manager = new UtilitiesManager();

            // list to store residents and requests
            List<Resident> residents = new List<Resident>();
            List<ServiceRequest> requests = new List<ServiceRequest>();

            // ask how many residents to register
            Console.Write("How many residents do you want to register? ");
            int numResidents = int.Parse(Console.ReadLine());

            // loop to capture each resident
            for (int i = 1; i <= numResidents; i++)
            {
                Console.WriteLine("\n--- Resident " + i + " ---");

                Console.Write("Name: ");
                string name = Console.ReadLine();

                Console.Write("Address: ");
                string address = Console.ReadLine();

                Console.Write("Account Number: ");
                string accountNumber = Console.ReadLine();

                Console.Write("Monthly Utility Usage (kWh or litres): ");
                double usage = double.Parse(Console.ReadLine());

                // create resident and add to list
                Resident r = new Resident(name, address, accountNumber, usage);
                residents.Add(r);
            }

            // ask how many service requests
            Console.Write("\nHow many service requests do you want to log? ");
            int numRequests = int.Parse(Console.ReadLine());

            // loop to capture each request
            for (int i = 1; i <= numRequests; i++)
            {
                Console.WriteLine("\n--- Service Request " + i + " ---");

                // show residents to pick from
                Console.WriteLine("Select resident by number (1 to " + residents.Count + "): ");
                for (int j = 0; j < residents.Count; j++)
                {
                    Console.WriteLine((j + 1) + ". " + residents[j].Name);
                }
                int residentChoice = int.Parse(Console.ReadLine()) - 1;
                Resident chosenResident = residents[residentChoice];

                Console.Write("Request Type (e.g., Water Outage, Burst Pipe): ");
                string requestType = Console.ReadLine();

                Console.Write("Priority Level (1-5): ");
                int priority = int.Parse(Console.ReadLine());

                Console.Write("Severity Level (1-10): ");
                int severity = int.Parse(Console.ReadLine());

                Console.Write("Estimated Resolution Hours: ");
                int hours = int.Parse(Console.ReadLine());

                // create request and add to list
                ServiceRequest sr = new ServiceRequest(requestType, priority, severity, hours, chosenResident);
                requests.Add(sr);

                // generate report straight away
                manager.GenerateReport(sr);
            }

            // show final summary
            Console.WriteLine("\n==== FINAL MUNICIPAL SUMMARY ====");

            // find the highest urgency request
            ServiceRequest highestRequest = requests[0];
            foreach (ServiceRequest req in requests)
            {
                if (manager.CalculateUrgencyScore(req) > manager.CalculateUrgencyScore(highestRequest))
                {
                    highestRequest = req;
                }
            }

            Console.WriteLine("Highest priority issue:");
            Console.WriteLine("Resident: " + highestRequest.AssignedResident.Name);
            Console.WriteLine("Service Type: " + highestRequest.RequestType);
            Console.WriteLine("Urgency Score: " + manager.CalculateUrgencyScore(highestRequest));
            Console.WriteLine("Adjusted Resolution: " + manager.CalculateAdjustedResolution(highestRequest) + " hours");
            Console.WriteLine("Household Impact Score: " + manager.CalculateHouseholdImpact(highestRequest).ToString("F2"));

            Console.WriteLine("\nThank you for using the Emfuleni Municipality Service Desk.");
            Console.ReadKey();
        }
    }
}