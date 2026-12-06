using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ex03.GarageLogic
{
    public class ElectricVehicle : Vehicle, IElectricVehicleAttributes
    {
        private float m_RemainingEngineTime;
        private  float m_MaxEngineTime;
        private  float m_MaxAirPressure;
        private  int m_NumberOfWheels;

        public ElectricVehicle(string i_LicenseID, string i_ModelName, float i_MaxEngineTime, float i_MaxAirPressure, int i_NumOfWheels)
                : base(i_LicenseID, i_ModelName)
        {
            m_MaxEngineTime = i_MaxEngineTime;
            m_MaxAirPressure = i_MaxAirPressure;
            m_NumberOfWheels = i_NumOfWheels;
        }

        public float RemainingEngineTime
        {
            get { return m_RemainingEngineTime; }
            set
            {
                if (value < 0 || value > m_MaxEngineTime)
                {
                    throw new ValueRangeExeption(m_MaxEngineTime, 0, "Your Remaining Engine Time doesnt make sense");
                }

                m_RemainingEngineTime = value;
            }
        }



        public float MaxEngineTime
        {
            get { return m_MaxEngineTime; }
        }

        public void ChargeVehicle(float i_AmountOfHoursToCharge)
        {
            if (i_AmountOfHoursToCharge < 0 || i_AmountOfHoursToCharge + m_RemainingEngineTime > m_MaxEngineTime)
            {
                throw new ValueRangeExeption(m_MaxEngineTime - m_RemainingEngineTime, 0, "Your charging of the vehicle doesnt make sense");
            }

            RemainingEngineTime += i_AmountOfHoursToCharge;
        }
        public override void CalculateCurrentEnergyLeft()
        {
            RemainingEngineTime = m_PercentageOfRemainingEnergy * m_MaxEngineTime / 100;
        }


        public override void SetupWheels(string i_ManufacturerName, float i_CurrentAirPressure)
        {
            base.CreateWheels(i_ManufacturerName, i_CurrentAirPressure, m_MaxAirPressure, m_NumberOfWheels);
        }

        public override List<string> GetRequirements()
        {
            List<string> requirements = base.GetRequirements();
            requirements.Add("Current battery engine amount:");
            requirements.Add("Wheels manufactor");
            requirements.Add("Current wheels air pressure");

            return requirements;
        }

        public override void SetRequirements(Dictionary<string, string> userAnswers)
        {
            if (userAnswers.TryGetValue("Current battery engine amount:", out string fuel))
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
