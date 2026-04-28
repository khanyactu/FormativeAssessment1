using System;

namespace HomeAffairsDigitalIdentityProcessor
{
    class CitizenProfile
    {
        // properties to store person details
        public string FullName;
        public string IDNumber;
        public int Age;
        public string CitizenshipStatus;

        // constructor - sets up the profile and calculates age
        public CitizenProfile(string name, string idNumber, string citizenship)
        {
            FullName = name;
            IDNumber = idNumber;
            CitizenshipStatus = citizenship;

            // calculate age when profile is created
            Age = CalculateAge(idNumber);
        }

        // this method works out the age from the ID number
        // first 6 digits are YYMMDD
        private int CalculateAge(string id)
        {
            // make sure id is long enough first
            if (id.Length < 6)
                return 0;

            // get the year, month and day from id
            int year = int.Parse(id.Substring(0, 2));
            int month = int.Parse(id.Substring(2, 2));
            int day = int.Parse(id.Substring(4, 2));

            // figure out if born in 1900s or 2000s
            // if year is greater than current year last 2 digits = 1900s
            int currentYear = DateTime.Now.Year % 100;
            if (year > currentYear)
            {
                year = 1900 + year;
            }
            else
            {
                year = 2000 + year;
            }

            // create the birthdate and calculate age
            DateTime birthDate = new DateTime(year, month, day);
            int age = DateTime.Now.Year - birthDate.Year;

            // adjust if birthday hasnt happened yet this year
            if (DateTime.Now < birthDate.AddYears(age))
                age--;

            return age;
        }

        // this checks if the id number is valid
        public string ValidateID()
        {
            // check if id is exactly 13 digits
            if (IDNumber.Length != 13)
            {
                return "Invalid ID. Must be exactly 13 digits.";
            }

            // check if id is all numbers
            foreach (char c in IDNumber)
            {
                if (!char.IsDigit(c))
                {
                    return "Invalid ID. Must contain numbers only.";
                }
            }

            // check if age makes sense
            if (Age <= 0 || Age > 120)
            {
                return "Invalid ID. Age does not make sense.";
            }

            // all checks passed
            return "Valid ID. Citizen is " + Age + " years old.";
        }
    }
}