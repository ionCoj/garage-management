using System;
using System.Collections.Generic;

namespace Ex03.GarageLogic
{
    public abstract class Vehicle 
    {
        protected string m_LicenseID;
        protected string m_ModelName;
        protected float m_PercentageOfRemainingEnergy;
        protected List<Wheel> m_Wheels;

        public Vehicle(string i_LicenseID, string i_ModelName)
        {
            m_LicenseID = i_LicenseID;
            m_ModelName = i_ModelName;
            m_Wheels = new List<Wheel>(); 
        }

        public void CreateWheels(string i_ManufacturerName, float i_CurrentAirPressure, float maxAirPressure, int numOfWheels)
        {
            if (i_CurrentAirPressure < 0 || i_CurrentAirPressure > maxAirPressure)
            {
                throw new ValueRangeExeption(maxAirPressure, 0, "Current air pressure doesnt make sense");
            }

            for (int i = 0; i < numOfWheels; i++)
            {
                m_Wheels.Add(new Wheel(i_ManufacturerName, i_CurrentAirPressure, maxAirPressure));
            }
        }

        public string LicenseID
        {
            get { return m_LicenseID; }
        }

        public string ModelName
        {
            get { return m_ModelName; }
        }

        public float PercentageOfRemainingEnergy
        {
            get {return m_PercentageOfRemainingEnergy;}
            set 
            {
                if (value < 0 || value > 100)
                {
                    throw new ValueRangeExeption(100, 0, "Wrong Remaining power");
                }

                m_PercentageOfRemainingEnergy = value; 
            }
        }

        public List<Wheel> Wheels
        {
            get { return m_Wheels; }
        }

        public abstract void CalculateCurrentEnergyLeft();
        public abstract void SetupWheels(string i_ManufacturerName, float i_CurrentAirPressure);


        public static void CheckEnumValue(int i_CurrentEnumValue, Type i_TypeOfEnum)
        {
            int maxEnumValue = Enum.GetValues(i_TypeOfEnum).Length - 1;
            if (i_CurrentEnumValue < 0 || i_CurrentEnumValue > maxEnumValue)
            {
                string eNumMessage = string.Format("Wrong {0} value!", i_TypeOfEnum.Name);
                throw new ValueRangeExeption(maxEnumValue, 0, eNumMessage);
            }
        }


        public virtual List<string> GetRequirements()
        {

            return new List<string>();
        }
        public abstract void SetRequirements(Dictionary<string, string> userAnswers);

    }
}