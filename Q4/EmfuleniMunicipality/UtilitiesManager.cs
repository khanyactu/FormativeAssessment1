using System;

namespace EmfuleniMunicipality
{
    class UtilitiesManager
    {
        // this calculates how urgent a request is
        // higher priority and severity = higher urgency score
        public int CalculateUrgencyScore(ServiceRequest request)
        {
            int score = request.PriorityLevel * request.SeverityLevel;
            return score;
        }

        // this adjusts the resolution time based on urgency
        public int CalculateAdjustedResolution(ServiceRequest request)
        {
            int urgency = CalculateUrgencyScore(request);
            int adjusted = request.EstimatedResolutionHours;

            // if urgency is high, we add extra time
            if (urgency >= 30)
            {
                adjusted = adjusted + 4;
            }

            return adjusted;
        }

        // calculates household impact score
        public double CalculateHouseholdImpact(ServiceRequest request)
        {
            double impact = CalculateUrgencyScore(request) * request.AssignedResident.MonthlyUtilityUsage * 0.1;
            return impact;
        }

        // prints out the service report for a request
        public void GenerateReport(ServiceRequest request)
        {
            Console.WriteLine("\n==== Service Report ====");
            Console.WriteLine("Resident: " + request.AssignedResident.Name);
            Console.WriteLine("Service Type: " + request.RequestType);
            Console.WriteLine("Urgency Score: " + CalculateUrgencyScore(request));
            Console.WriteLine("Adjusted Resolution: " + CalculateAdjustedResolution(request) + " hours");
            Console.WriteLine("Household Impact Score: " + CalculateHouseholdImpact(request).ToString("F2"));
        }
    }
}