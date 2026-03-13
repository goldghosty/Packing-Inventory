// See https://aka.ms/new-console-template for more information

using System.ComponentModel;

Pack pack = new Pack(8, 15, 10);

while (true)
{

    Console.WriteLine($"Your pack is currently at {pack.CurrentItemCount} items of {pack.ItemLimit} max, weight {pack.CurrentWeight} of a limit of{pack.MaxWeight}, and a volume of {pack.CurrentVolume} of a limit of {pack.MaxVolume}.");
    Console.WriteLine("Please enter the number of the first item you'd like to add to your pack.");
    Console.WriteLine("1 = Arrow");
    Console.WriteLine("2 - Bow");
    Console.WriteLine("3 - Rope");
    Console.WriteLine("4 - Water");
    Console.WriteLine("5 - Food");
    Console.WriteLine("6 - Sword");

    int input = Convert.ToInt32(Console.ReadLine());
    InventoryItem newItem = input switch
    {
        1 => new Arrow(),
        2 => new Bow(),
        3 => new Rope(),
        4 => new Water(),
        5 => new Food(),
        6 => new Sword()

    };

    if (pack.Add(newItem) == false)
    {
        Console.WriteLine("You can not add that to your pack.");
    }
}


public class Sword : InventoryItem
{
    public Sword(float weight, float volume) : base(weight, volume)
    {

        weight = 5;
        volume = 3;
        Name = "sword";

    }

    public Sword():base (5, 3)
    {
        Name = "sword";

    }
}
public class Food : InventoryItem
{
    public Food(float weight, float volume) : base(weight, volume)
    {

        weight = 1;
        volume = 0.5f;
        Name = "food";

    }

    public Food(): base (1, 0.5f)
    {
        Name = "food";

    }
}

public class Water : InventoryItem
{
    public Water(float weight, float volume) : base(weight, volume)
    {

        weight = 2;
        volume = 3;
        Name = "water";

    }

    public Water(): base (2, 3)
    {
        Name = "water";

    }
}

public class Rope : InventoryItem
{
    public Rope(float weight, float volume) : base(weight, volume)
    {

        weight = 1;
        volume = 1.5f;
        Name = "rope";

    }

    public Rope(): base (1, 1.5f)
    {
        Name = "rope";

    }
}
public class Bow : InventoryItem
{

    public Bow(float weight, float volume) : base(weight, volume)
    {

        weight = 1;
        volume = 4;
        Name = "bow";

    }

    public Bow(): base (1, 4)
    {
        Name = "bow";

    }
}

public class Arrow: InventoryItem
{
    public Arrow(float weight, float volume):base (weight, volume)
    {
        
        weight = 0.1f;
        volume = 0.05f;
        Name = "arrow";
       
    }

    public Arrow(): base (0.1f, 0.05f)
    {
        Name = "arrow";

    }
}

public class Pack
{
    InventoryItem[] items;

    public int ItemLimit { get; }
    public float MaxWeight { get; }
    public float MaxVolume { get;}

    public int CurrentItemCount { get; private set; }
    public float CurrentWeight { get; private set; }
    public float CurrentVolume { get; private set; }



   
    public Pack(int itemLimit, float maxWeight, float maxVolume)
       
    {
        ItemLimit = itemLimit;  
        MaxWeight = maxWeight;  
        MaxVolume = maxVolume;
        items = new InventoryItem[ItemLimit];
    }

    public bool Add(InventoryItem item)
    {
        if (CurrentItemCount >= ItemLimit)
        {
            return false;
        }
        if (CurrentWeight >= MaxWeight)
        {
            return false;
        }
        if (CurrentVolume >= MaxVolume)
        {
            return false;
        }

        items[CurrentItemCount] = item;
        CurrentItemCount++;
        CurrentVolume += item.Volume;
        CurrentWeight += item.Weight;
        return true;
        
    }
}


public class InventoryItem
{
    public string Name { get; set; }
    public float Weight { get; set; }
    public float Volume { get; set; }
   

    public InventoryItem(float weight, float volume)
    {
        Weight = weight;
        Volume = volume;
        Name = "Unknown";
       
    }




}