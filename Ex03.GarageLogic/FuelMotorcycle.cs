using System;
using System.Collections.Generic;

namespace Ex03.GarageLogic
{
    class FuelMotorcycle : FuelVehicle, IMotorcycleAttributes
    {
        private const int k_NumberOfWheels = 2;
        private const float k_MaxAirPressure = 29f;
        private const float k_MaxFuelAmount = 6.8f;
        private const eFuelType k_FuelType = eFuelType.Octen98;
        private eVehicleCategory m_VehicleCategory;
        private int m_SizeOfEngine;

        public FuelMotorcycle(string i_LicenseID, string i_ModelName)
                    : base(i_LicenseID, i_ModelName, k_FuelType, k_MaxFuelAmount, k_MaxAirPressure, k_NumberOfWheels)
        {

        }

        public eVehicleCategory VehicleCategory
        {
            get { return m_VehicleCategory; }
            set
            {
                CheckEnumValue((int)value, typeof(eVehicleCategory));
                m_VehicleCategory = value;
            }
        }

        public int SizeOfEngine
        {
            get { return m_SizeOfEngine; }
            set { value = m_SizeOfEngine; }
        }

        public override List<string> GetRequirements()
        {
            List<string> requirements = base.GetRequirements();
            requirements.Add("Vehicle Category: 0-A1, 1-A2, 2-AA, 3-B");
            requirements.Add("Size of Engine");

            return requirements;
        }

        public override void SetRequirements(Dictionary<string, string> userAnswers)
        {
            base.SetRequirements(userAnswers);

            if (userAnswers.TryGetValue("Vehicle Category: 0-A1, 1-A2, 2-AA, 3-B", out string i_VehicleCat))
            {
                VehicleCategory = (eVehicleCategory)Enum.Parse(typeof(eVehicleCategory), i_VehicleCat);
            }

            if (userAnswers.TryGetValue("Size of Engine", out string i_SizeOfEngine))
            {
                SizeOfEngine = int.Parse(i_SizeOfEngine);
            }
        }

        public override string ToString()
        {
            string fuelmotorcycleInfo = string.Format(
                @"
                License ID: {0}
                Model Name: {1}
                Fuel Status: {2} / {3}
                Percentage of fuel: {4}%
                Vehicle Category {5}
                Size of Engine {6}
                Fuel Type: {7}

                Wheels info:",
                m_LicenseID,
                m_ModelName,
                CurrentFuelAmount,
                MaxFuelAmount,
                m_PercentageOfRemainingEnergy,
                m_VehicleCategory,
                m_SizeOfEngine,
                FuelType);
            string whellInfo = "";
            whellInfo = string.Format(@"
                Number of wheels: {0}
                information:
                {1}", k_NumberOfWheels, m_Wheels[0].ToString());

            return fuelmotorcycleInfo + whellInfo;
        }
    }
}


