using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Net.Mail;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Schema;

namespace Section_B_Q1_Emfuleni_Manicipality_CAPP
{

    class Resident
    {
        public string Name;
        public string Address;
        public string AccountNumber;
        public double MonthlyUtilityUsage;

        public Resident(string name,string address,string accountNumber,double usage)
        {
           Name = name;
          Address = address;
           AccountNumber = accountNumber;
           MonthlyUtilityUsage = usage;
        }
    }

    class ServiceRequest
    {

        public Resident Resident;
        public string RequestType;
        public int Priority;
        public int Severity;
        public int EstimatedHours;

        // calculate the values

        public int UrgencyScore;
        public int AdjustedResolutionReport;
        public int AdjustedResolutionSummary;
        public double HouseholdImpactScore;

        public ServiceRequest(Resident resident,string type,int priority,int severity,int hours)

        {
            Resident = resident;
            RequestType = type;
            Priority = priority;
            Severity = severity;
            EstimatedHours = hours;

            // simple calculations
            
            UrgencyScore = priority * severity * 2;                        // 4 × 8 × 2 = 64
            AdjustedResolutionReport = hours + priority;                    // 5 + 4 = 9         //add priority to time
            AdjustedResolutionSummary = hours + (severity / 4);            // 5 + 2 = 7
            HouseholdImpactScore = resident.MonthlyUtilityUsage * 0.8;     // 450 × 0.8 = 360   //impact based on usage

        }
    }

    class program
    {
        static void Main(string[] args)

        {
           Console.WriteLine("=== Welcom to Emfuleni Municipality Service Desk ===");

            //resident section

           Console.Write("How many residents do you want to register? ");
         int residentCount = int.Parse(Console.ReadLine());

            List<Resident> residents = new List<Resident>();

           for 

           (int i = 0; i < residentCount; i++)

            {

                Console.WriteLine($"\n---- Resident {i + 1} ----");
               Console.Write("Name: ");

                string name = Console.ReadLine();

              Console.Write("Address: ");
               string address = Console.ReadLine();

                Console.Write("Account Number: ");
              string account = Console.ReadLine();

            Console.Write("Monthly Utility Usage (kWh or litres): ");
                double usage = double.Parse(Console.ReadLine());

                residents.Add(new Resident(name,address,account,usage));

            }

           //add resident to list

            Console.Write("\nHow many service requests do you want to log? ");
            int requestCount = int.Parse(Console.ReadLine());

            List<ServiceRequest> resolvedRequests = new List<ServiceRequest>();

            for 
             (int i = 0; i < requestCount; i++)

            {

                Console.WriteLine($"\n---- Service Request {i + 1} ----");

              Console.Write($"Select resident by number (1 to {residents.Count}): ");
               int residentIndex = int.Parse(Console.ReadLine()) - 1;

               Console.Write("Request Type (e.g. Water Outage, Burst Pipe): ");
              string type = Console.ReadLine();

              Console.Write("Priority Level (1-5): ");         //1to 5
               int priority = int.Parse(Console.ReadLine());

                Console.Write("Severity Level (1-10): ");         //1 to 10
              int severity = int.Parse(Console.ReadLine());

               Console.Write("Estimated Resolution Hours: ");
             int hours = int.Parse(Console.ReadLine());

                //create request output

               ServiceRequest request = new ServiceRequest(residents[residentIndex],type,priority,severity,hours);

                // === SERVICE REPORT === //print out

               Console.WriteLine("\n==== Service Report ====");
              Console.WriteLine($"Resident: {request.Resident.Name}");
               Console.WriteLine($"Service Type: {request.RequestType}");
               Console.WriteLine($"Urgency Score: {request.UrgencyScore}");
                Console.WriteLine($"Adjusted Resolution: {request.AdjustedResolutionReport} hours");
              Console.WriteLine($"Household Impact Score: {request.HouseholdImpactScore:0.00}");

                //store the request

                resolvedRequests.Add(request);

            }
             
            // === FINAL SUMMARY === //print out
            
            Console.WriteLine("\n==== FINAL MUNICIPAL SUMMARY ====");

           ServiceRequest highest = resolvedRequests.OrderByDescending(r => r.UrgencyScore).First();

          Console.WriteLine("Highest priority issue:");
           Console.WriteLine($"Resident: {highest.Resident.Name}");
            Console.WriteLine($"Service Type: {highest.RequestType}");
           Console.WriteLine($"Urgency Score: {highest.UrgencyScore}");
          Console.WriteLine($"Adjusted Resolution: {highest.AdjustedResolutionSummary}hours");
            Console.WriteLine($"Household Impact Score: {highest.HouseholdImpactScore:0.00}");

           Console.WriteLine("\nThank you for using the  Emfuleni Municipality Service Desk.");
            Console.ReadLine();

        }
    }
}
