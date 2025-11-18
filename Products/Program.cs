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

        public virtual void DisplayInfo()
        {
            Console.WriteLine($"Product Name: {Name}, Price: {Price:C}");
        }
    }
    public class Program
    {
        public static void Main(string[] args)
        {
           
        }
    }
}