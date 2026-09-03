// We could have used decorator design also here

using System;
using System.Collections.Generic;

namespace CoffeeMachine;

public enum CoffeeType {
    Espresso,
    Latte,
    Cappuccino
}

public enum Ingredients {
    CoffeeBeans,
    Milk,
    Water,
    Sugar,
    Chocolate
}

public class Recipe {
    private readonly Dictionary<Ingredients, int> _ingredients;

    public Recipe(Dictionary<Ingredients, int> ingredients) {
        _ingredients = ingredients;
    }

    public Dictionary<Ingredients, int> GetIngredients(){
        return _ingredients;
    }
}

public abstract class Coffee {
    public Guid Id {get;}
    public string Name {get;}
    public decimal Price {get;}
    public Recipe Recipe {get;}

    protected Coffee(Guid id, string name, decimal price, Recipe recipe)
    {
        Id = id;
        Name = name;
        Price = price;
        Recipe = recipe;
    }
} 

public class Espresso : Coffee
{
    public Espresso() : base(
        Guid.NewGuid(),
        "Espresso",
        200,
        new Recipe(
            new Dictionary<Ingredients, int>
            {
                { Ingredients.CoffeeBeans, 18 },
                { Ingredients.Water, 30 }
            }
        ))
    {
    }
}

public class Cappuccino : Coffee
{
   public Cappuccino() : base(
        Guid.NewGuid(),
        "Cappuccino",
        120,
        new Recipe(
            new Dictionary<Ingredients, int>
            {
                { Ingredients.CoffeeBeans, 18 },
                { Ingredients.Water, 30 },
                { Ingredients.Milk, 100 }
            }
        ))
    {
    }
}

public class Latte : Coffee
{
   public Latte() : base(
        Guid.NewGuid(),
        "Latte",
        120,
        new Recipe(
            new Dictionary<Ingredients, int>
            {
                { Ingredients.CoffeeBeans, 18 },
                { Ingredients.Water, 30 },
                { Ingredients.Milk, 100 }
            }
        ))
    {
    }
}

// Factory to create different coffee

public static class CoffeeFactory {
    public static Coffee CreateCoffee(CoffeeType type) {
        return type switch {
            CoffeeType.Espresso => new Espresso(),
            CoffeeType.Cappuccino => new Cappuccino(),
            CoffeeType.Latte => new Latte(),
            _ => throw new ArgumentException("Invalid coffee type")
        };
    }
}


// Inventory

public class Inventory {
    private readonly Dictionary<Ingredients,int> stock;
    private readonly Dictionary<Ingredients,int> lowStockThreshold;
    private readonly object lockObject = new object();

    public Inventory()
    {
        stock = new Dictionary<Ingredients, int>
        {
            { Ingredients.CoffeeBeans, 1000 },
            { Ingredients.Water, 5000 },
            { Ingredients.Milk, 3000 },
            { Ingredients.Sugar, 1000 },
            { Ingredients.Chocolate, 1000 }
        };

        lowStockThreshold = new Dictionary<Ingredients, int>
        {
            { Ingredients.CoffeeBeans, 200 },
            { Ingredients.Water, 500 },
            { Ingredients.Milk, 500 },
            { Ingredients.Sugar, 200 },
            { Ingredients.Chocolate, 200 }
        };
    }

    public bool TryConsume(Recipe recipe) {
         lock(lockObject) {
            
            // check availability
            foreach(var item in recipe.GetIngredients()){
                Ingredients ingredients = item.Key;
                int requiredQuantity = item.Value;

                if(!stock.ContainsKey(ingredients) || requiredQuantity > stock[ingredients]){
                    Console.WriteLine("we are out of stock");
                    return false;
                }
            }

            // deduct from inventory 
           foreach(var item in recipe.GetIngredients()){
               Ingredients ingredients = item.Key;
               int requiredQuantity = item.Value;

               stock[ingredients] -= requiredQuantity;
           }
           return true;
         }
    }

    public void AddIngredients(Ingredients ingredients, int quantity) {
        // Thread A: TryConsume()
        // Thread B: AddIngredient() 
        // AddIngredient() → yes, if it can run concurrently
        // Suppose an admin/refill operation can happen while customers are buying:
        // So AddIngredient() should also use the same lock.
        // Otherwise we could have a race condition.

        lock(lockObject){
            if(!stock.ContainsKey(ingredients)){
                stock[ingredients] = 0;
            }
            stock[ingredients] = quantity;
        }
    }
}

public class CoffeeVendingMachine {
    private readonly Inventory _inventory;

    public CoffeeVendingMachine(Inventory inventory){
        _inventory = inventory;
    }
    
    public bool PurchaseCoffee(CoffeeType coffeeType) {
        Coffee coffee = CoffeeFactory.CreateCoffee(coffeeType);

        bool inventoryCheckAndReserve = _inventory.TryConsume(coffee.Recipe);
        if(!inventoryCheckAndReserve) {
            Console.WriteLine("We are facing some issue");
            return false;
        }
        Console.WriteLine("Do payment");
        // Prepare coffee
        // Dispence coffee
        return true.
    }
}

public class Program
{
    public static void Main()
    {
        Inventory inventory =
            new Inventory();


        CoffeeVendingMachine machine =
            new CoffeeVendingMachine(inventory);


        // ----------------------------------------------------
        // Display menu
        // ----------------------------------------------------

        machine.DisplayMenu();


        // ----------------------------------------------------
        // Espresso with cash
        // ----------------------------------------------------

        Console.WriteLine(
            "---- Customer 1 ----"
        );

        machine.PurchaseCoffee(
            CoffeeType.Espresso,
            new CashPayment(100)
        );


        // ----------------------------------------------------
        // Latte with Card
        // ----------------------------------------------------

        Console.WriteLine(
            "\n---- Customer 2 ----"
        );

        machine.PurchaseCoffee(
            CoffeeType.Latte,
            new CardPayment()
        );


        // ----------------------------------------------------
        // Cappuccino with UPI
        // ----------------------------------------------------

        Console.WriteLine(
            "\n---- Customer 3 ----"
        );

        machine.PurchaseCoffee(
            CoffeeType.Cappuccino,
            new UpiPayment()
        );


        // ----------------------------------------------------
        // Decorator example
        // ----------------------------------------------------

        Console.WriteLine(
            "\n---- Customized Coffee ----"
        );

        ICoffee coffee =
            CoffeeFactory.CreateCoffee(
                CoffeeType.Latte
            );

        coffee =
            new ExtraShotDecorator(coffee);

        coffee =
            new SugarDecorator(coffee);

        Console.WriteLine(
            $"Coffee: {coffee.Name}"
        );

        Console.WriteLine(
            $"Price: ₹{coffee.Price}"
        );


        // ----------------------------------------------------
        // Inventory
        // ----------------------------------------------------

        inventory.DisplayInventory();
    }
}