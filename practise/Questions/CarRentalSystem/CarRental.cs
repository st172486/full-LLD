using System;
using System.Collections.Generic;
using System.Linq;

namespace CarRentalSystem1;

// =========================
// ENUMS
// =========================

public enum CarType
{
    Economy,
    Sedan,
    SUV,
    Luxury
}

public enum ReservationStatus
{
    Confirmed,
    Cancelled
}

// =========================
// CUSTOMER
// =========================

public class Customer
{
    public string Id { get; }
    public string Name { get; }
    public string Email { get; }
    public string Phone { get; }
    public string DriverLicenseNumber { get; }

    public Customer(
        string id,
        string name,
        string email,
        string phone,
        string driverLicenseNumber)
    {
        Id = id;
        Name = name;
        Email = email;
        Phone = phone;
        DriverLicenseNumber = driverLicenseNumber;
    }
}

// =========================
// CAR
// =========================

public class Car
{
    public string Id { get; }
    public string Make { get; }
    public string Model { get; }
    public int Year { get; }
    public string LicensePlate { get; }
    public CarType Type { get; }
    public decimal PricePerDay { get; }

    // Used only for concurrency control.
    public object LockObject { get; } = new();

    public Car(
        string id,
        string make,
        string model,
        int year,
        string licensePlate,
        CarType type,
        decimal pricePerDay)
    {
        Id = id;
        Make = make;
        Model = model;
        Year = year;
        LicensePlate = licensePlate;
        Type = type;
        PricePerDay = pricePerDay;
    }

    public override string ToString()
    {
        return $"{Make} {Model} ({Year}) - {Type} - ${PricePerDay}/day";
    }
}

// =========================
// RESERVATION
// =========================

public class Reservation
{
    public string Id { get; }
    public Car Car { get; }
    public Customer Customer { get; }

    public DateTime StartDate { get; private set; }
    public DateTime EndDate { get; private set; }

    public decimal TotalAmount { get; private set; }

    public ReservationStatus Status { get; private set; }

    public Reservation(
        string id,
        Car car,
        Customer customer,
        DateTime startDate,
        DateTime endDate,
        decimal totalAmount)
    {
        Id = id;
        Car = car;
        Customer = customer;
        StartDate = startDate;
        EndDate = endDate;
        TotalAmount = totalAmount;
        Status = ReservationStatus.Confirmed;
    }

    public void Modify(
        DateTime startDate,
        DateTime endDate,
        decimal totalAmount)
    {
        StartDate = startDate;
        EndDate = endDate;
        TotalAmount = totalAmount;
    }

    public void Cancel()
    {
        Status = ReservationStatus.Cancelled;
    }

    public override string ToString()
    {
        return
            $"Reservation {Id} | " +
            $"{Car.Make} {Car.Model} | " +
            $"{StartDate:yyyy-MM-dd} -> {EndDate:yyyy-MM-dd} | " +
            $"${TotalAmount} | {Status}";
    }
}

// =========================
// SEARCH CRITERIA
// =========================

public class CarSearchCriteria
{
    public CarType? Type { get; set; }

    public decimal? MinPrice { get; set; }

    public decimal? MaxPrice { get; set; }

    public DateTime StartDate { get; set; }

    public DateTime EndDate { get; set; }
}

// =========================
// PAYMENT
// =========================

public class PaymentResult
{
    public bool Success { get; }
    public string? TransactionId { get; }

    public PaymentResult(
        bool success,
        string? transactionId)
    {
        Success = success;
        TransactionId = transactionId;
    }
}

public interface IPaymentProcessor
{
    PaymentResult Process(decimal amount);
}

// Mock payment implementation.
// Actual Stripe/PayPal/etc. is outside this system.
public class MockPaymentProcessor : IPaymentProcessor
{
    public PaymentResult Process(decimal amount)
    {
        Console.WriteLine($"Processing payment: ${amount}");

        // For testing, we can simply return success.
        return new PaymentResult(
            true,
            Guid.NewGuid().ToString());
    }
}

// =========================
// CAR RENTAL SYSTEM
// =========================

public class CarRentalSystem
{
    private readonly List<Car> _cars = new();
    private readonly List<Reservation> _reservations = new();

    private readonly IPaymentProcessor _paymentProcessor;

    public CarRentalSystem(IPaymentProcessor paymentProcessor)
    {
        _paymentProcessor = paymentProcessor;
    }

    // -------------------------
    // ADD CAR
    // -------------------------

    public void AddCar(Car car)
    {
        _cars.Add(car);
    }

    // -------------------------
    // SEARCH CARS
    // -------------------------

    public List<Car> SearchCars(CarSearchCriteria criteria)
    {
        return _cars
            .Where(car =>
                (!criteria.Type.HasValue ||
                 car.Type == criteria.Type.Value)

                &&

                (!criteria.MinPrice.HasValue ||
                 car.PricePerDay >= criteria.MinPrice.Value)

                &&

                (!criteria.MaxPrice.HasValue ||
                 car.PricePerDay <= criteria.MaxPrice.Value)

                &&

                IsAvailable(
                    car,
                    criteria.StartDate,
                    criteria.EndDate)
            )
            .ToList();
    }

    // -------------------------
    // RESERVE CAR
    // -------------------------

    public Reservation ReserveCar(
        string carId,
        Customer customer,
        DateTime startDate,
        DateTime endDate)
    {
        ValidateDates(startDate, endDate);

        Car car = FindCar(carId);

        /*
         * IMPORTANT:
         *
         * Availability check + reservation creation
         * must happen atomically.
         *
         * Otherwise:
         *
         * Thread 1 -> checks available
         * Thread 2 -> checks available
         * Thread 1 -> creates reservation
         * Thread 2 -> creates reservation
         *
         * Same car gets double-booked.
         */

        lock (car.LockObject)
        {
            if (!IsAvailable(car, startDate, endDate))
            {
                throw new InvalidOperationException(
                    "Car is not available for the selected dates.");
            }

            decimal totalAmount =
                CalculatePrice(
                    car,
                    startDate,
                    endDate);

            // Payment is an external system.
            PaymentResult paymentResult =
                _paymentProcessor.Process(totalAmount);

            if (!paymentResult.Success)
            {
                throw new InvalidOperationException(
                    "Payment failed.");
            }

            Reservation reservation =
                new Reservation(
                    Guid.NewGuid().ToString(),
                    car,
                    customer,
                    startDate,
                    endDate,
                    totalAmount);

            _reservations.Add(reservation);

            return reservation;
        }
    }

    // -------------------------
    // MODIFY RESERVATION
    // -------------------------

    public void ModifyReservation(
        string reservationId,
        DateTime newStartDate,
        DateTime newEndDate)
    {
        ValidateDates(
            newStartDate,
            newEndDate);

        Reservation reservation =
            FindReservation(reservationId);

        if (reservation.Status == ReservationStatus.Cancelled)
        {
            throw new InvalidOperationException(
                "Cannot modify a cancelled reservation.");
        }

        Car car = reservation.Car;

        lock (car.LockObject)
        {
            /*
             * Ignore the current reservation when
             * checking availability.
             */
            if (!IsAvailable(
                    car,
                    newStartDate,
                    newEndDate,
                    reservation.Id))
            {
                throw new InvalidOperationException(
                    "Car is not available for the new dates.");
            }

            decimal newAmount =
                CalculatePrice(
                    car,
                    newStartDate,
                    newEndDate);

            reservation.Modify(
                newStartDate,
                newEndDate,
                newAmount);
        }
    }

    // -------------------------
    // CANCEL RESERVATION
    // -------------------------

    public void CancelReservation(string reservationId)
    {
        Reservation reservation =
            FindReservation(reservationId);

        if (reservation.Status == ReservationStatus.Cancelled)
        {
            throw new InvalidOperationException(
                "Reservation is already cancelled.");
        }

        lock (reservation.Car.LockObject)
        {
            reservation.Cancel();
        }
    }

    // -------------------------
    // AVAILABILITY
    // -------------------------

    private bool IsAvailable(
        Car car,
        DateTime startDate,
        DateTime endDate,
        string? reservationIdToIgnore = null)
    {
        return !_reservations.Any(reservation =>
            reservation.Car.Id == car.Id
            &&
            reservation.Status == ReservationStatus.Confirmed
            &&
            reservation.Id != reservationIdToIgnore
            &&
            DatesOverlap(
                reservation.StartDate,
                reservation.EndDate,
                startDate,
                endDate));
    }

    // -------------------------
    // DATE OVERLAP
    // -------------------------

    private bool DatesOverlap(
        DateTime existingStart,
        DateTime existingEnd,
        DateTime requestedStart,
        DateTime requestedEnd)
    {
        /*
         * We treat dates as:
         *
         * [start, end)
         *
         * Example:
         *
         * Reservation 1:
         * Aug 25 -> Aug 30
         *
         * Reservation 2:
         * Aug 30 -> Sep 05
         *
         * These DO NOT overlap.
         */

        return existingStart < requestedEnd
               &&
               requestedStart < existingEnd;
    }

    // -------------------------
    // PRICE
    // -------------------------

    private decimal CalculatePrice(
        Car car,
        DateTime startDate,
        DateTime endDate)
    {
        int numberOfDays =
            (endDate - startDate).Days;

        return numberOfDays * car.PricePerDay;
    }

    // -------------------------
    // FIND CAR
    // -------------------------

    private Car FindCar(string carId)
    {
        Car? car =
            _cars.FirstOrDefault(c => c.Id == carId);

        if (car == null)
        {
            throw new InvalidOperationException(
                $"Car with ID {carId} not found.");
        }

        return car;
    }

    // -------------------------
    // FIND RESERVATION
    // -------------------------

    private Reservation FindReservation(
        string reservationId)
    {
        Reservation? reservation =
            _reservations.FirstOrDefault(
                r => r.Id == reservationId);

        if (reservation == null)
        {
            throw new InvalidOperationException(
                $"Reservation {reservationId} not found.");
        }

        return reservation;
    }

    // -------------------------
    // VALIDATE DATES
    // -------------------------

    private void ValidateDates(
        DateTime startDate,
        DateTime endDate)
    {
        if (startDate >= endDate)
        {
            throw new ArgumentException(
                "Start date must be before end date.");
        }
    }
}

