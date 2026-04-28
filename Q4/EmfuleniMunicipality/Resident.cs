using System;

namespace EmfuleniMunicipality
{
    class Resident
    {
        // these are the details we need for each resident
        public string Name;
        public string Address;
        public string AccountNumber;
        public double MonthlyUtilityUsage;

        // constructor to set up the resident when we create them
        public Resident(string name, string address, string accountNumber, double usage)
        {
            Name = name;
            Address = address;
            AccountNumber = accountNumber;
            MonthlyUtilityUsage = usage;
        }
    }
}