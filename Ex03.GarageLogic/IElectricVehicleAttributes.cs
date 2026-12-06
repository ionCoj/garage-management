using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ex03.GarageLogic
{
    interface IElectricVehicleAttributes
    {
        float RemainingEngineTime { get; set; }
        float MaxEngineTime { get; }

        void ChargeVehicle(float i_AmountOfHoursToCharge);
    }
}
