using System.Reflection;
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
    }
    public class Program
    {
        public static void Main(string[] args)
        {
           
        }
    }
}