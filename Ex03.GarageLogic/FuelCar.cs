using System;
using System.Collections.Generic;

namespace Ex03.GarageLogic
{
    class FuelCar : FuelVehicle , ICarAttributes 
    {
        private eCarColors m_CarColors;
        private int m_Doors;
        private const eFuelType k_FuelType = eFuelType.Octen95;
        private const float k_MaxFuelAmount = 47f;
        private const int k_NumberOfWheels = 5;
        private const float k_MaxAirPressure = 33f;

        public FuelCar(string i_LicenseID, string i_ModelName)
                    : base(i_LicenseID, i_ModelName, k_FuelType, k_MaxFuelAmount, k_MaxAirPressure, k_NumberOfWheels)
        {

        }

        public eCarColors CarColors
        {
            get { return m_CarColors; }
            set 
            {
                CheckEnumValue((int)value, typeof(eCarColors));
                m_CarColors = value; 
            }
        }
        public int Doors
        {
            get { return m_Doors; } 
            set 
            {
                if (value < 2 || value > 5)
                {
                    throw new ValueRangeExeption(5, 2, "Your number of doors need to be between 2 and 5");
                }

                m_Doors = value;
            } 
        }

        public override List<string> GetRequirements()
        {
            List<string> requirements = base.GetRequirements();
            requirements.Add("Car Color, 0-Blue, 1-Green, 2-White, 3-Black");
            requirements.Add("Number of doors, write a number between 2 and 5");

            return requirements;
        }

        public override void SetRequirements(Dictionary<string, string> userAnswers)
        {
            base.SetRequirements(userAnswers);

            if (userAnswers.TryGetValue("Car Color, 0-Blue, 1-Green, 2-White, 3-Black", out string color))
            {
                CarColors = (eCarColors)Enum.Parse(typeof(eCarColors), color);
            }

            if (userAnswers.TryGetValue("Number of doors, write a number between 2 and 5", out string doors))
            {
                Doors = int.Parse(doors);
            }
        }



        public override string ToString()
        {
            string fuelCarInfo = string.Format(
                @"
                License ID: {0}
                Model Name: {1}
                Color: {2}
                Number of Doors: {3}
                Fuel Status: {4} / {5}
                Percentage of fuel: {6}%
                Fuel Type: {7}

                Wheels Information:",
                m_LicenseID,
                m_ModelName,
                m_CarColors,
                m_Doors,
                CurrentFuelAmount,
                MaxFuelAmount,
                m_PercentageOfRemainingEnergy,
                FuelType);
            string whellInfo = "";
            whellInfo = string.Format(@"
                Number of wheels: {0}
                information:
                {1}", k_NumberOfWheels, m_Wheels[0].ToString());

            return fuelCarInfo + whellInfo;
        }
    }
}