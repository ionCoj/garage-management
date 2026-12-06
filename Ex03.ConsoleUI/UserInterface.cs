using Ex03.GarageLogic;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Linq.Expressions;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;

namespace Ex03.ConsoleUI
{
    public class UserInterface
    {
        private GarageLogic.GarageManager m_GarageManager = new GarageLogic.GarageManager();

        public void Run()
        {
            DataBaseLoader();
            string optionChosen;
            bool isRunning = true;
            while (isRunning)
            {
                Console.WriteLine(@"Write a number between 1-8:
1) See all the vehicles.
2) Put a new vehicle in the garage.
3) Show vehicles by status in garage.
4) change status of vehicle in garage.
5) Inflate the wheels to max.
6) Fill gas to a fuel vehicle.
7) Fill power to electric vehicle
8) See full information about a vehicle
Or write c/C to clear the console.
Or write q/Q to quit the program
Write your choice:");
                optionChosen = Console.ReadLine();
                switch (optionChosen)
                {
                    case "1":
                        PrintAllVehicles();
                        break;
                    case "2":
                        AddOrCheckNewVehicle();
                        break;
                    case "3":
                        ShowCarStatus();
                        break;
                    case "4":
                        ChangeStatusOfVehicle();
                        break;
                    case "5":
                        InflateWheelsToMax();
                        break;
                    case "6":
                        PutFuelInFuelVehicle();
                        break;
                    case "7":
                        PutPowerInElectricVehicle();
                        break;
                    case "8":
                        ShowSpecificVehicleByID();
                        break;
                    case "Q":
                    case "q":
                        isRunning = false;
                        break;
                    case "C":
                    case "c":
                        Console.Clear();
                        break;
                    default:
                        Console.WriteLine($"Error: '{optionChosen}' is not a valid option. Please enter a number between 1 and 8 or c/q.");
                        break;
                }
            }
        }

        public void PrintAllVehicles()
        {
            foreach (GarageCard card in m_GarageManager.VehicleInGarage.Values)
            {
                Console.WriteLine(card.ToString());
            }
        }

        private void DataBaseLoader()
        {
            string dataBaseName = "VehiclesDB.txt";
            try
            {
                if (File.Exists(dataBaseName))
                {
                    string[] allTheData = File.ReadAllLines(dataBaseName);
                    foreach (string oneUserData in allTheData)
                    {
                        try
                        {
                            InsertDBToGarage(oneUserData);
                        }
                        catch (Exception ex)
                        {
                            Console.WriteLine($"Error loading line: {oneUserData}. Reason: {ex.Message}");
                        }
                    }
                }
            }
            catch (IOException ex)
            {
                Console.WriteLine($"Could not read the file: {ex.Message}");
            }

            catch (UnauthorizedAccessException ex)
            {
                Console.WriteLine("Error: You don't have permission to access the database file.");
            }

            catch (Exception ex)
            {
                Console.WriteLine($"An unexpected error occurred during DB load: {ex.Message}");
            }
        }

        private void InsertDBToGarage(string i_oneUserData)
        {
            string[] separatedOneUserData = i_oneUserData.Split(',');
            string vehicleType = separatedOneUserData[0];
            string licenseID = separatedOneUserData[1].Trim();
            string modelName = separatedOneUserData[2];
            string ownerName = separatedOneUserData[6];
            string ownerPhone = separatedOneUserData[7];
            string currentField;
           

            Vehicle currentVehicle = VehicleCreator.CreateVehicle(vehicleType, licenseID, modelName);
            List<string> requirementsNedeed = currentVehicle.GetRequirements();
            Dictionary<string, string> informationFromDB = new Dictionary<string, string>();
            int dataIndex = 3;
            foreach (string requirement in requirementsNedeed)
            {
                currentField = separatedOneUserData[dataIndex++];
                informationFromDB.Add(requirement, currentField);
                if(dataIndex == 6)
                {
                    dataIndex = 8;
                }
            }
            currentVehicle.SetRequirements(informationFromDB);
            GarageCard currentGarageCard = new GarageCard(ownerName, ownerPhone, currentVehicle);
            m_GarageManager.AddToGarage(currentGarageCard);
        }

        public void AddOrCheckNewVehicle()
        {
            Console.WriteLine("Enter a LicenseID: ");
            string licenseID = Console.ReadLine();
            if (m_GarageManager.IsVehicleInGarage(licenseID))
            {
                Console.WriteLine("License is in File");
                GarageCard currentExistingVehicleCard = m_GarageManager.GetGarageCard(licenseID);
                Console.WriteLine(currentExistingVehicleCard.ToString());
            }
            else
            {
                try
                {
                    Console.WriteLine("Enter owener name: ");
                    string name = Console.ReadLine();
                    Console.WriteLine("Enter Phone number: ");
                    string phone = Console.ReadLine();
                    Console.WriteLine("Choose the type of Vehicle you want to insert to the garage:");
                    List<string> options = VehicleCreator.SupportedTypes;
                    int numberOfChoices = options.Count;
                    for (int i = 0; i < numberOfChoices; i++)
                    {
                        Console.WriteLine("{0}) {1}", i + 1, options[i]);
                    }
                    string vehicleChoice = Console.ReadLine();
                    if (int.TryParse(vehicleChoice, out int choice) && choice >= 1 && choice <= numberOfChoices)
                    {
                        string selectedType = options[choice - 1];
                        Console.WriteLine("Enter model name:");
                        string modelName = Console.ReadLine();
                        Vehicle newVehicle = VehicleCreator.CreateVehicle(selectedType, licenseID, modelName);
                        List<string> questions = newVehicle.GetRequirements();
                        Dictionary<string, string> userAnswers = new Dictionary<string, string>();
                        foreach (string question in questions)
                        {
                            Console.WriteLine("Enter: {0}", question);
                            string input = Console.ReadLine();
                            userAnswers.Add(question, input);
                        }

                        newVehicle.SetRequirements(userAnswers);
                        GarageCard newGarageCard = new GarageCard(name, phone, newVehicle);
                        m_GarageManager.AddToGarage(newGarageCard);
                        Console.WriteLine("The vehicle added:" + newGarageCard.ToString());
                    }
                }
                catch (ValueRangeExeption e)
                {
                    Console.WriteLine($"Range Error: {e.Message} (Valid range: {e.MinValue} - {e.MaxValue})");
                }
                catch (FormatException e)
                {
                    Console.WriteLine("Input Error: One of the fields was not in the correct format (e.g. letters instead of numbers).");
                }
                catch (ArgumentException e)
                {
                    Console.WriteLine($"Logic Error: {e.Message}");
                }
                catch (Exception e)
                {
                    Console.WriteLine($"An unexpected error occurred: {e.Message}");
                }
            }
        }

        public void ShowCarStatus()
        {
            Console.WriteLine("Write the next numbers if you want to see the vehicles licence number by their status or see all: \n" +
                "0 - In Rapair, 1 - Rapaired, 2 - Paid, 3 - All Vehicles");
            try
            {
                int usersChoice = int.Parse(Console.ReadLine());
                if (usersChoice >= 0 && usersChoice <= 2)
                {
                    Console.WriteLine(@"The status you chose: {0}", (eVehicleStatus)usersChoice);
                    foreach (GarageCard item in m_GarageManager.VehicleInGarage.Values)
                    {
                        if ((int)item.VehicleStatus == usersChoice)
                        {
                            Console.WriteLine(item.Vehicle.LicenseID);
                        }
                    }
                }
                else if (usersChoice == 3)
                {
                    Console.WriteLine(@"The status you chose: All Vehicles");
                    foreach (GarageCard item in m_GarageManager.VehicleInGarage.Values)
                    {
                        Console.WriteLine(@"{0} - {1}", item.Vehicle.LicenseID, item.VehicleStatus);
                    }
                }
                else
                {
                    throw new FormatException($"The choice '{usersChoice}' is out of range.");
                }
            }
            catch (FormatException e)
            {

                Console.WriteLine("Invalid input." + e.Message);
            }
            
        }

        public void ChangeStatusOfVehicle()
        {
            Console.WriteLine("Write the vehicle's License Plate Number");
            string LicenseID = Console.ReadLine().Trim();
            if (m_GarageManager.IsVehicleInGarage(LicenseID))
            {
                GarageCard garageCardOfVehicleChosenByTheUser = m_GarageManager.GetGarageCard(LicenseID);
                Console.WriteLine("Write the new state of vehicle in garage: 0 - InRepair, 1 - Rapaired, 2 - Paid");
                try
                {
                    int newState = int.Parse(Console.ReadLine());
                    if (!Enum.IsDefined(typeof(eVehicleStatus), newState))
                    {
                        throw new ArgumentException($"The value '{newState}' is not a valid status.");
                    }
                    garageCardOfVehicleChosenByTheUser.VehicleStatus = (eVehicleStatus)newState;
                }
                catch (FormatException e)
                {
                    Console.WriteLine("Invalid input." + e.Message);
                }
                catch (ArgumentException e)
                {
                    Console.WriteLine("Invalid input." + e.Message);
                }
            }
            else
            {
                Console.WriteLine("Invalid Licence!");
            }
        }

        public void InflateWheelsToMax()
        {
            Console.WriteLine("Write the vehicle's License Plate Number");
            string LicenseID = Console.ReadLine().Trim();
            if (m_GarageManager.IsVehicleInGarage(LicenseID))
            {
                List<Wheel> WheelsOfVehicleChosenByTheUser = m_GarageManager.GetGarageCard(LicenseID).Vehicle.Wheels;
                foreach (Wheel currentWheel in WheelsOfVehicleChosenByTheUser)
                {
                    currentWheel.FillAirToWheelToMax(currentWheel.MaxAirPressure);
                }
            }
            else
            {
                Console.WriteLine("Invalid Licence!");
            }
        }

        public void PutFuelInFuelVehicle()
        {
            Console.WriteLine("Write the vehicle's License Plate Number");
            string LicenseID = Console.ReadLine().Trim();
            if (m_GarageManager.IsVehicleInGarage(LicenseID))
            {

                try
                {
                    Vehicle vehicleUserChose = m_GarageManager.GetGarageCard(LicenseID).Vehicle;
                    if (!(vehicleUserChose is FuelVehicle))
                    {
                        Console.WriteLine("The Vehicle you chose dooesnt work on fuel");
                        return;
                    }
                    Console.WriteLine("Write the fuel you want to add: 0 - soler, 1 - Octen95, 2 - Octen97, 3 - Octen98");
                    int fuelChosen = int.Parse(Console.ReadLine());
                    if (!Enum.IsDefined(typeof(eFuelType), fuelChosen))
                    {
                        throw new ArgumentException($"The value '{fuelChosen}' is not a valid status.");
                    }
                    else if (vehicleUserChose is FuelVehicle)
                    {
                        FuelVehicle fuelVehicle = (FuelVehicle)vehicleUserChose;
                        if (fuelVehicle.FuelType != (eFuelType)fuelChosen)
                        {
                            throw new ArgumentException("You chose the wrong fuel");
                        }
                        else
                        {
                            Console.WriteLine("Write the amount of fuel you want to add");
                            float amountOfFuelToAdd = float.Parse(Console.ReadLine());
                            fuelVehicle.AddFuelToVehicle(amountOfFuelToAdd);
                            fuelVehicle.PercentageOfRemainingEnergy = fuelVehicle.CurrentFuelAmount / fuelVehicle.MaxFuelAmount * 100;
                        }
                    }
                }
                catch (FormatException e)
                {
                    Console.WriteLine("Invalid input." + e.Message);
                }
                catch (ArgumentException e)
                {
                    Console.WriteLine("Invalid input." + e.Message);
                }
                catch (ValueRangeExeption e)
                {
                    Console.WriteLine(@"Invalid input. {0} the range should be between {1} and {2}", e.Message, e.MinValue, e.MaxValue);
                }

            }
            else
            {
                Console.WriteLine("Invalid Licence!");
            }
        }

        public void PutPowerInElectricVehicle()
        {
            Console.WriteLine("Write the vehicle's License Plate Number");
            string LicenseID = Console.ReadLine().Trim();
            if (m_GarageManager.IsVehicleInGarage(LicenseID))
            {

                try
                {
                    Vehicle vehicleUserChose = m_GarageManager.GetGarageCard(LicenseID).Vehicle;
                    if (!(vehicleUserChose is ElectricVehicle))
                    {
                        Console.WriteLine("The Vehicle you chose dooesnt work on electricity");
                        return;
                    }
                    else
                    {
                        ElectricVehicle electricVehicle = (ElectricVehicle)vehicleUserChose;
                        Console.WriteLine("Write the amount of power you want to add");
                        float amountOfFuelToAdd = float.Parse(Console.ReadLine());
                        electricVehicle.ChargeVehicle(amountOfFuelToAdd);
                        electricVehicle.PercentageOfRemainingEnergy = electricVehicle.RemainingEngineTime / electricVehicle.MaxEngineTime * 100;
                    }
                }
                catch (ValueRangeExeption e)
                {
                    Console.WriteLine(@"Invalid input. {0} the range should be between {1} and {2}", e.Message, e.MinValue, e.MaxValue);
                }
                catch (FormatException e)
                {
                    Console.WriteLine(e.Message);
                }
            }
            else
            {
                Console.WriteLine("Invalid Licence!");
            }
        }

        public void ShowSpecificVehicleByID()
        {
            Console.WriteLine("Write the vehicle's License Plate Number");
            string LicenseID = Console.ReadLine();
            if (m_GarageManager.IsVehicleInGarage(LicenseID))
            {
                Console.WriteLine(m_GarageManager.GetGarageCard(LicenseID).ToString());
            }
            else
            {
                Console.WriteLine("Invalid Licence!");
            }
        }
    }
}
