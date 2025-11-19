using System.Reflection;
using System.Reflection.Metadata.Ecma335;
namespace Products
{
    public interface Idiscountable
    {
       decimal ApplyDiscount(decimal percentage);
    }

    public class Product
    {
        public string Name{ get; set; }
        private decimal _price;
        public decimal Price
        {
            get { return _price; }
            set
            {
                if (value < 0) throw new ArgumentException("Price cannot be negative.");
                _price = value;
            }
        }

        public Product(string name, decimal price)
        {
            Name = name;
            Price = price;
        }
        //virtual method are defined in main and can be overridden in derived/children classes
        public virtual void DisplayInfo()
        {
            Console.WriteLine($"Product Name: {Name}, Price: {Price:C}");
        }
        // doesnt need to be overridden in derived/children classes,price is not the same at the price in this class it takes them as arguments
        public static decimal CalculateDiscount(decimal price, decimal percentage)
        {
            if (percentage < 0 || percentage > 100)
                throw new ArgumentException("Percentage must be between 0 and 100.");
            return price - (price * (percentage / 100));
        }
    }
   
    class Clothing : Product, Idiscountable
    {
        //more efficient to store size as int and convert to string when needed
        public int Size { get; set; }
        public Clothing(string name, decimal price, int size) : base(name, price)
        {
            Size = size;
        }
        public string GetSizeName()
        {
            return Size switch
            {
                1 => "Small",
                2 => "Medium",
                3 => "Large",
                _ => "Unknown Size" //catch all
            };
        }

        public override void DisplayInfo()
        {
            base.DisplayInfo();
            Console.WriteLine($"Size: {GetSizeName()}");
        }
        public decimal ApplyDiscount(decimal percentage)
        {
            return CalculateDiscount(Price, percentage);
            
        }
    }
     class VideoGame : Product, Idiscountable
{
    private string _platform;

    public string Platform
    {
        get { return _platform; }
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("Platform cannot be empty.");
            
            _platform = value;
        }
    }
         public VideoGame(string name, decimal price,string platform): base(name , price)
        {
           Platform = platform;
        }
        public decimal ApplyDiscount(decimal percentage)
        {
            return CalculateDiscount(Price, percentage);
            
        }
          public override void DisplayInfo()
        {
            base.DisplayInfo();
            Console.WriteLine($"Platform: {Platform}");
        }


}
    public class Program
    {
         static void Main(string[] args)
        {
           List<Clothing> catalog = new List<Clothing>
           {
               new Clothing("T-Shirt", 20.00m, 2),
               new Clothing("Jeans", 50.00m, 3),
               new Clothing("Jacket", 100.00m, 3)
           };
           
           List<VideoGame> videogames=new List<VideoGame>();
           Console.WriteLine("give me video games to add and display");
           string? inputText;
           do
            {
                Console.WriteLine("Give game name or Exit");
                inputText=Console.ReadLine().Trim();
                if (string.IsNullOrWhiteSpace(inputText))
                {
                    Console.WriteLine("Name cannot be empty — try again!");
                    continue;   // goes back to the top of the loop
                }
                if (inputText.ToLower() == "exit")
                {
                    break;
                }
                decimal price;
                while (true)
                {
                       Console.WriteLine($"Give me the price ");
                        string priceInput = Console.ReadLine().Trim();
                       if(decimal.TryParse(priceInput,out price))
                    {
                        if (price <= 0)
                        {
                             Console.WriteLine("Price cannot be negative. Try again!");
                            continue;
                        }
                        break;
                    }
                    else
                    {
                         Console.WriteLine("Invalid number. Try again!");
                    }
                }
                string platform;
                while (true)
                {
                    Console.Write($"Platform of {inputText}: ");
                    platform = Console.ReadLine().Trim();
                    if (string.IsNullOrWhiteSpace(platform))
                    {
                        Console.WriteLine("please add the platform of the game");
                        continue;
                    }
                   
                    Console.WriteLine($"{platform} added to {inputText}");
                    break;
                    
                }
                videogames.Add(new VideoGame(inputText,price,platform));
                Console.WriteLine($"game {inputText} added!\n ");
               
                
            }while(true);

           foreach (var item in catalog)
           {
               item.DisplayInfo();
               if(item.Name == "Jeans")
               { Console.WriteLine($"Discounted Price: {item.ApplyDiscount(10)}");}
               Console.WriteLine();
           }
            foreach (var item in videogames)
           {
               item.DisplayInfo();
              
           }
        }
    }
}