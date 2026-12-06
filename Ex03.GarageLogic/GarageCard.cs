using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ex03.GarageLogic
{
    public class GarageCard
    {
        private string m_OwnerName;
        private string m_OwnerPhoneNumber;
        private eVehicleStatus m_VehicleStatus;
        private Vehicle m_Vehicle;

        public GarageCard(string i_OwenerName, string i_OwnerPhoneNumber, Vehicle i_Vehicle)
        {
            m_OwnerName = i_OwenerName;
            m_OwnerPhoneNumber = i_OwnerPhoneNumber;
            m_Vehicle = i_Vehicle;
            m_VehicleStatus = eVehicleStatus.InRepair;
        }

        public string OwnerName
        {
            get { return m_OwnerName; }
        }

        public string OwnerPhoneNumber
        {
            get { return m_OwnerPhoneNumber; }
        }

        public Vehicle Vehicle
        {
            get { return m_Vehicle; }
        }

        public eVehicleStatus VehicleStatus
        {
            get { return m_VehicleStatus; }
            set { m_VehicleStatus = value; }
        }

        public override string ToString()
        {
            StringBuilder garageCardInformation = new StringBuilder();
            garageCardInformation.AppendFormat("Owner name: {0}, Owner phone: {1}, vehicle type: {2}, vehicle status: {3}.", m_OwnerName, m_OwnerPhoneNumber, m_Vehicle.GetType().Name, m_VehicleStatus);
            garageCardInformation.AppendLine();
            garageCardInformation.AppendLine("Vehicle information:");
            garageCardInformation.AppendLine(m_Vehicle.ToString());

            return garageCardInformation.ToString();
        }
    }
}
