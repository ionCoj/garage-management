# Garage Management System (C#)

A console app that runs a vehicle garage: check vehicles in, track their repair status, inflate tyres, refuel or recharge, and print full vehicle details.

Built as a two-person team project in a C# course at HIT (Holon Institute of Technology).

## What it models

- Cars, motorcycles and trucks, each in fuel or electric versions
- A shared `Vehicle` base class, with `FuelVehicle` and `ElectricVehicle` layers underneath
- Interfaces for the attributes each type adds (`ICarAttributes`, `ITruckAttributes`, ...)
- `VehicleCreator` builds the right vehicle type from the user's choice
- `ValueRangeExeption`, a custom exception for values outside their allowed range (fuel amount, battery charge, number of doors)

## Structure

| Project | What it holds |
|---------|---------------|
| `Ex03.GarageLogic` | All vehicle classes, the garage manager and the validation logic. No console code. |
| `Ex03.ConsoleUI` | The menu and user input. Loads sample vehicles from `VehiclesDB.txt` on startup. |

The logic and UI live in separate projects, so the garage logic could sit behind a different front end.

## Run it

Requires Visual Studio with .NET Framework 4.8.

1. Open `GarageManagement.sln`
2. Set `Ex03.ConsoleUI` as the startup project
3. Press F5

## Sample data

`VehiclesDB.txt` holds 10 made-up vehicles. Names and phone numbers are fictional.
