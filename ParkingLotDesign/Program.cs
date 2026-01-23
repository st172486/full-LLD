using System;
using System.Threading;
using ParkingLotDesign.enums;
using ParkingLotDesign.factory.PricingStrategyFactory;
using ParkingLotDesign.factory.VehicleFactory;
using ParkingLotDesign.model;
using ParkingLotDesign.service;

namespace ParkingLotDesign
{
    class Program
    {
        static void Main(string[] args)
        {
            // 1. Singleton Access
            var lot = ParkingLot.Instance;
            
            // 2. Gate Initialization
            EntryGate entryGate = new EntryGate("EG1");
            ExitGate exitGate = new ExitGate("XG1");

            // 3. Setting Strategy
            lot.PricingStrategy = PricingStrategyFactory.get(PricingStrategyType.EVENT_BASED);

            // 4. Floor and Spot Setup
            ParkingFloor floor1 = new ParkingFloor("Floor1");
            floor1.AddSpot(new ParkingSpot("F1S1", VehicleType.Bike));
            floor1.AddSpot(new ParkingSpot("F1S2", VehicleType.Car));
            floor1.AddSpot(new ParkingSpot("F1S3", VehicleType.Truck));
            floor1.AddSpot(new ParkingSpot("F1S4", VehicleType.Car));
            lot.AddFloor(floor1);

            Console.WriteLine("--------------------------");

            // 5. Vehicle Creation
            Vehicle bike1 = VehicleFactory.get(VehicleType.Bike, "KA01AB1234");
            Vehicle bike2 = VehicleFactory.get(VehicleType.Bike, "KA01AB5678");

            // 6. DateTime Parsing
            // DateTime entryTime = new DateTime(2025, 5, 21, 7, 30, 0);
            
            // // Truncating to Hours
            // DateTime truncatedTime = new DateTime(entryTime.Year, entryTime.Month, entryTime.Day, entryTime.Hour, 0, 0);
            // Console.WriteLine(truncatedTime);

            // // 7. Threading for Concurrent Parking
            // Thread t1 = new Thread(() => entryGate.ParkVehicle(bike1, entryTime));
            // Thread t2 = new Thread(() => entryGate.ParkVehicle(bike2, entryTime));

            // t1.Start();
            // t2.Start();

            // // Wait for threads to complete
            // t1.Join();
            // t2.Join();

            // ---------------------------------------------------------
            // Translated Commented Code (Uncomment to use)
            // ---------------------------------------------------------

            
            Vehicle car = VehicleFactory.get(VehicleType.Car, "KA01AB1234");

            DateTime carEntryTime = new DateTime(2025, 5, 21, 7, 30, 0);
            Ticket ticket = entryGate.ParkVehicle(car, carEntryTime);

            Console.WriteLine("--------------------------");

            lot.PrintStatus();

            Console.WriteLine("--------------------------");

            DateTime exitTime = new DateTime(2025, 5, 21, 13, 15, 0);
            
            // Assuming ticket is not null
            if(ticket != null) 
            {
                exitGate.UnparkVehicle(ticket.TicketId, exitTime, PaymentMode.UPI);
            }

            Console.WriteLine("--------------------------");

            lot.PrintStatus();
            
            
            // Prevent console from closing immediately
            Console.ReadLine();
        }
    }
}