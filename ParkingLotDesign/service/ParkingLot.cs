using System;
using System.Runtime.CompilerServices;
using ParkingLotDesign.enums;
using ParkingLotDesign.factory.PricingStrategyFactory;
using ParkingLotDesign.factory.PaymentStrategyFactory;
using ParkingLotDesign.model;
using ParkingLotDesign.strategy.pricing;
using ParkingLotDesign.strategy.payment;

namespace ParkingLotDesign.service;

public class ParkingLot
{
    // Singleton Pattern: Eager initialization
        private static readonly ParkingLot _instance = new ParkingLot();

        // C# Property: Singleton Accessor
        public static ParkingLot Instance => _instance;

        public Dictionary<string,ParkingFloor> Floors { get; } = new Dictionary<string, ParkingFloor>();
        public Dictionary<string,Ticket> ActiveTickets { get; } = new Dictionary<string, Ticket>();
        private IPricingStrategy _pricingStrategy;
        
        public IPricingStrategy PricingStrategy
        {
            get => _pricingStrategy;
            set => _pricingStrategy = value;
        }
        
        // Private constructor to prevent instantiation from outside
        private ParkingLot()
       {
        _pricingStrategy = PricingStrategyFactory.get(PricingStrategyType.TIME_BASED);
       }

       public void AddFloor(ParkingFloor floor)
      {
        if (!Floors.ContainsKey(floor.Id))
            {
                Floors.Add(floor.Id, floor);
            }
      }

      public Ticket? ParkVehicle(Vehicle vehicle,DateTime entryTime)
    {
        foreach(var floor in Floors.Values)
        {
            var spot = floor.FindAvailableSpot(vehicle.Type);
            if(spot != null) {
                string ticketId = Guid.NewGuid().ToString();

                    // C# Object Initializer (idiomatic replacement for Builder pattern in DTOs)
                    Ticket ticket = new Ticket
                    {
                        TicketId = ticketId,
                        EntryTime = entryTime,
                        Vehicle = vehicle,
                        FloorId = floor.Id,
                        SpotId = spot.Id
                    };
                    
                    ActiveTickets.Add(ticketId, ticket);
                    return ticket;
            }
        }
        return null; // No available spot found
    }

  public void UnparkVehicle(string ticketId, DateTime exitTime, PaymentMode paymentMode)
        {
            // Dictionary safety check
            if (!ActiveTickets.ContainsKey(ticketId))
            {
                Console.WriteLine("Invalid ticket ID.");
                return;
            }

            Ticket ticket = ActiveTickets[ticketId];

            double fee = _pricingStrategy.calculateFee(
                ticket.Vehicle.Type,
                ticket.EntryTime,
                exitTime
            );

            IPaymentStrategy strategy = PaymentStrategyFactory.get(paymentMode);
            PaymentProcessor processor = new PaymentProcessor(strategy);
            bool paid = processor.Pay(ticket, fee);

            if (!paid)
            {
                Console.WriteLine("Vehicle cannot exit. Payment unsuccessful.");
                return;
            }

            // Accessing nested Dictionary structures
            ParkingFloor floor = Floors[ticket.FloorId];
            ParkingSpot spot = floor.Spots[ticket.SpotId];
            
            spot.Vacate();
            ActiveTickets.Remove(ticketId);

            Console.WriteLine($"Vehicle exited. Fee charged: {fee:C}"); // :C formats as Currency
        }

        public void PrintStatus()
        {
            Console.WriteLine("=== Parking Lot Status ===");
            Console.WriteLine($"Active Tickets: {ActiveTickets.Count}");
            
            foreach (var floor in Floors.Values)
            {
                Console.WriteLine($"\nFloor: {floor.Id}");
                int occupied = 0;
                int available = 0;
                
                foreach (var spot in floor.Spots.Values)
                {
                    if (spot.IsOccupied())
                        occupied++;
                    else
                        available++;
                }
                
                Console.WriteLine($"  Occupied Spots: {occupied}");
                Console.WriteLine($"  Available Spots: {available}");
            }
            Console.WriteLine("==========================");
        }

}

