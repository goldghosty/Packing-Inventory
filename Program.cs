// See https://aka.ms/new-console-template for more information

using System.ComponentModel;
using System.Reflection.Metadata.Ecma335;

Pack pack = new Pack(8, 15, 10);

while (true)
{
    Console.WriteLine(pack);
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
 

    public Sword():base (5, 3) { }
    public override string ToString() => "Sword";
}
public class Food : InventoryItem
{
    public Food() : base(1, 0.5f) { }
  
    public override string ToString() => "Food";

}

public class Water : InventoryItem
{
    public Water() : base(2, 3) { }

    public override string ToString() => "Water";
}

public class Rope : InventoryItem
{
  

    public Rope(): base (1, 1.5f) { }
    public override string ToString() => "Rope";
   
}
public class Bow : InventoryItem
{
    public Bow(): base (1, 4) { }
    public override string ToString() => "Bow";
    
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
    public float MaxVolume { get; }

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

    public override string ToString()
    {
        string contents = "Pack contains ";

        if (CurrentItemCount == 0) contents += "nothing";

    
        for (int itemNumber = 0; itemNumber < CurrentItemCount; itemNumber++)
        {
            contents += items[itemNumber].ToString() + ", ";
            
        }
        return contents;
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