using CarRentalSystem1;
// =========================
// PROGRAM / TEST
// =========================

public class Program
{
    public static void Main()
    {
        IPaymentProcessor paymentProcessor =
            new MockPaymentProcessor();

        CarRentalSystem rentalSystem =
            new CarRentalSystem(paymentProcessor);

        // -------------------------
        // ADD CARS
        // -------------------------

        Car car1 = new Car(
            "C1",
            "Toyota",
            "Camry",
            2024,
            "AP01AB1234",
            CarType.Sedan,
            50);

        Car car2 = new Car(
            "C2",
            "BMW",
            "X5",
            2025,
            "AP01CD5678",
            CarType.SUV,
            120);

        Car car3 = new Car(
            "C3",
            "Honda",
            "City",
            2023,
            "AP01EF9999",
            CarType.Economy,
            40);

        rentalSystem.AddCar(car1);
        rentalSystem.AddCar(car2);
        rentalSystem.AddCar(car3);

        // -------------------------
        // CUSTOMER
        // -------------------------

        Customer customer =
            new Customer(
                "U1",
                "Suraj",
                "suraj@example.com",
                "9999999999",
                "DL123456");

        // -------------------------
        // SEARCH
        // -------------------------

        var searchCriteria =
            new CarSearchCriteria
            {
                Type = CarType.Sedan,
                MinPrice = 40,
                MaxPrice = 100,
                StartDate = new DateTime(2026, 8, 25),
                EndDate = new DateTime(2026, 8, 28)
            };

        List<Car> availableCars =
            rentalSystem.SearchCars(searchCriteria);

        Console.WriteLine("Available Cars:");

        foreach (Car car in availableCars)
        {
            Console.WriteLine(car);
        }

        // -------------------------
        // RESERVE
        // -------------------------

        Reservation reservation =
            rentalSystem.ReserveCar(
                "C1",
                customer,
                new DateTime(2026, 8, 25),
                new DateTime(2026, 8, 28));

        Console.WriteLine();
        Console.WriteLine("Created:");
        Console.WriteLine(reservation);

        // -------------------------
        // TRY TO DOUBLE BOOK
        // -------------------------

        try
        {
            rentalSystem.ReserveCar(
                "C1",
                customer,
                new DateTime(2026, 8, 26),
                new DateTime(2026, 8, 29));
        }
        catch (Exception ex)
        {
            Console.WriteLine();
            Console.WriteLine(
                $"Expected failure: {ex.Message}");
        }

        // -------------------------
        // MODIFY
        // -------------------------

        rentalSystem.ModifyReservation(
            reservation.Id,
            new DateTime(2026, 8, 25),
            new DateTime(2026, 8, 30));

        Console.WriteLine();
        Console.WriteLine("After modification:");
        Console.WriteLine(reservation);

        // -------------------------
        // CANCEL
        // -------------------------

        rentalSystem.CancelReservation(
            reservation.Id);

        Console.WriteLine();
        Console.WriteLine("After cancellation:");
        Console.WriteLine(reservation);

        // -------------------------
        // CAR IS AVAILABLE AGAIN
        // -------------------------

        Reservation newReservation =
            rentalSystem.ReserveCar(
                "C1",
                customer,
                new DateTime(2026, 8, 26),
                new DateTime(2026, 8, 29));

        Console.WriteLine();
        Console.WriteLine("New reservation:");
        Console.WriteLine(newReservation);
    }
}