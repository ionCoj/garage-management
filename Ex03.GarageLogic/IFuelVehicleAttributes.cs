using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ex03.GarageLogic
{
    interface IFuelVehicleAttributes
    {
        eFuelType FuelType {  get; }

        float CurrentFuelAmount { get; set; }

        float MaxFuelAmount { get; }

        void AddFuelToVehicle(float i_AmountToFill); 
    }
}
