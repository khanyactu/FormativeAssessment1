using System;

namespace EmfuleniMunicipality
{
    class ServiceRequest
    {
        // details about the service request
        public string RequestType;
        public int PriorityLevel;
        public int SeverityLevel;
        public int EstimatedResolutionHours;
        public Resident AssignedResident;

        // constructor to set up the request
        public ServiceRequest(string requestType, int priority, int severity, int hours, Resident resident)
        {
            RequestType = requestType;
            PriorityLevel = priority;
            SeverityLevel = severity;
            EstimatedResolutionHours = hours;
            AssignedResident = resident;
        }
    }
}