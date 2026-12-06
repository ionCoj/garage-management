namespace Ex03.GarageLogic
{
    public class Wheel
    {
        private string m_ManufacturerName;
        private float m_CurrentAirPressure;
        private float m_MaxManufacturerAirPressure;

        public Wheel(string i_ManufacturerName, float i_CurrentAirPressure, float i_MaxManufacturerAirPressure)
        {
            m_ManufacturerName = i_ManufacturerName;
            m_CurrentAirPressure = i_CurrentAirPressure;
            m_MaxManufacturerAirPressure = i_MaxManufacturerAirPressure;
        }

        public string ManufacturerName
        {
            get { return m_ManufacturerName; }
        }

        public float CurrentAirPressure
        {
            get { return m_CurrentAirPressure; }
        }

        public float MaxAirPressure
        {
            get { return m_MaxManufacturerAirPressure; }
        }

        public void FillAirToWheelToMax(float i_MaxAir)
        {
            m_CurrentAirPressure = i_MaxAir;
        }

        public override string ToString()
        {
            string wheelsInfo = string.Format
               (@"Manufacturer Name: {0}
                CurrentAirPressure: {1}
                Max air pressure: {2}
                ", m_ManufacturerName, m_CurrentAirPressure, m_MaxManufacturerAirPressure);

            return wheelsInfo;
        }
    }
}