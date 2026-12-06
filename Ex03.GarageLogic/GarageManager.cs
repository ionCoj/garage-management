using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ex03.GarageLogic
{
    public class GarageManager
    {
        private Dictionary<string, GarageCard> m_VehicleInGarage = new Dictionary<string, GarageCard>();

        public bool IsVehicleInGarage(string i_LicenseID)
        {
            return m_VehicleInGarage.ContainsKey(i_LicenseID);
        }

        public Dictionary<string, GarageCard> VehicleInGarage
        {
            get {  return m_VehicleInGarage; }
        }

        public void AddToGarage(GarageCard i_NewUserInformationCard)
        {
                m_VehicleInGarage.Add(i_NewUserInformationCard.Vehicle.LicenseID, i_NewUserInformationCard);
        }

        public GarageCard GetGarageCard(string i_LicenseID)
        {
            if (m_VehicleInGarage.TryGetValue(i_LicenseID, out GarageCard Card))
            {
                return Card;
            }
            else
            {
                throw new ArgumentException($"License ID {i_LicenseID} does not exist in the garage system.");
            }
        }
    }
}
