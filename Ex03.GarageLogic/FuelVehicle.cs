using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;

namespace Ex03.GarageLogic
{
    public class FuelVehicle : Vehicle, IFuelVehicleAttributes
    {
        private float m_MaxFuelAmount;
        private float m_CurrentFuelAmount;
        private eFuelType m_FuelType;
        private float m_MaxAirPressure;
        private int m_NumberOfWheels;

        public FuelVehicle(string i_LicenseID, string i_ModelName, eFuelType i_FuelType, float i_MaxFuelAmount, float i_MaxAirPressure, int i_NumOfWheels)
                : base(i_LicenseID, i_ModelName)
        {
            m_FuelType = i_FuelType;
            m_MaxFuelAmount = i_MaxFuelAmount;
            m_MaxAirPressure = i_MaxAirPressure;
            m_NumberOfWheels = i_NumOfWheels;
        }

        public eFuelType FuelType
        {
            get { return m_FuelType; }
        }

        public float CurrentFuelAmount
        {
            get { return m_CurrentFuelAmount; }
            set
            {
                if (value < 0 || value > m_MaxFuelAmount)
                {
                    throw new ValueRangeExeption(m_MaxFuelAmount, 0, "Your current fuel amount doesnt make sense");
                }

                m_CurrentFuelAmount = value;
            }
        }

        public float MaxFuelAmount
        {
            get { return  m_MaxFuelAmount; }
        }

        public void AddFuelToVehicle(float i_AmountToFill)
        {
            if (i_AmountToFill + m_CurrentFuelAmount > m_MaxFuelAmount || i_AmountToFill < 0)
            {
                throw new ValueRangeExeption(m_MaxFuelAmount - m_CurrentFuelAmount, 0, "Your amount to fill doesnt make sense");
            }

            CurrentFuelAmount += i_AmountToFill;
        }

        public override void CalculateCurrentEnergyLeft()
        {
            CurrentFuelAmount = m_PercentageOfRemainingEnergy * m_MaxFuelAmount / 100;
        }

        public override void SetupWheels(string i_ManufacturerName, float i_CurrentAirPressure)
        {
            base.CreateWheels(i_ManufacturerName, i_CurrentAirPressure, m_MaxAirPressure, m_NumberOfWheels);
        }

         
        public override List<string> GetRequirements()
        {
            List<string> requirements = base.GetRequirements();
            requirements.Add("Current Fuel Amount");
            requirements.Add("Wheels manufactor");
            requirements.Add("Current wheels air pressure");

            return requirements;
        }

        public override void SetRequirements(Dictionary<string, string> userAnswers)
        {
            if (userAnswers.TryGetValue("Current Fuel Amount", out string fuel))
            {
                PercentageOfRemainingEnergy = float.Parse(fuel);
                CalculateCurrentEnergyLeft();
            }

            userAnswers.TryGetValue("Wheels manufactor", out string manufacturerName);
            if (userAnswers.TryGetValue("Current wheels air pressure", out string currentAirPressure))
            {
                float currentAirPressureFloat = float.Parse(currentAirPressure);
                SetupWheels(manufacturerName, currentAirPressureFloat);
            }
        }
    }
}
