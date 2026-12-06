using System.Collections.Generic;
using System;

namespace Ex03.GarageLogic
{
    class FuelTruck : FuelVehicle, ITruckAttributes
    {
        private const int k_NumberOfWheels = 12;
        private const float k_MaxAirPressure = 26f;
        private const eFuelType k_FuelType = eFuelType.Soler;
        private const float k_MaxFuelAmount = 140f;
        private bool m_HasDangerousSubstances;
        private float m_CargoVolume;

        public FuelTruck(string i_LicenseID, string i_ModelName)
            : base(i_LicenseID, i_ModelName, k_FuelType, k_MaxFuelAmount, k_MaxAirPressure, k_NumberOfWheels)
        {

        }

        public bool HasDangerousSubstances
        {
            get { return m_HasDangerousSubstances; }
            set { m_HasDangerousSubstances = value; }
        }

        public float CargoVolume
        {
            get { return m_CargoVolume; }
            set { m_CargoVolume = value; }
        }

        public override List<string> GetRequirements()
        {
            List<string> requirements = base.GetRequirements();

            requirements.Add("Has Dangerous Substances? write true or false");
            requirements.Add("CargoVolume");

            return requirements;
        }

        public override void SetRequirements(Dictionary<string, string> userAnswers)
        {
            base.SetRequirements(userAnswers);

            if (userAnswers.TryGetValue("Has Dangerous Substances? write true or false", out string dangerous))
            {
                try
                {
                    m_HasDangerousSubstances = bool.Parse(dangerous);
                }
                catch (FormatException e)
                {

                    throw new FormatException("You need to write true or false");
                }
            }

            if (userAnswers.TryGetValue("CargoVolume", out string volume))
            {
                m_CargoVolume = float.Parse(volume);
            }
        }

        public override string ToString()
        {
            string fuelTruckInfo = string.Format(
                @"
                License ID: {0}
                Model Name: {1}
                Has dengerous substances: {2}
                Cargo volume {3}:
                Fuel Status: {4} / {5}
                Percentage of fuel: {6}%
                Fuel Type: {7}

                Wheels Information:",
                m_LicenseID,
                m_ModelName,
                m_HasDangerousSubstances,
                m_CargoVolume,
                CurrentFuelAmount,
                MaxFuelAmount,
                m_PercentageOfRemainingEnergy,
                FuelType);
            string whellInfo = "";
            whellInfo = string.Format(@"
                Number of wheels: {0}
                information:
                {1}", k_NumberOfWheels, m_Wheels[0].ToString());

            return fuelTruckInfo + whellInfo;
        }
    }
}