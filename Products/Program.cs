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
        private decimal price;
        public decimal Price
        {
            get { return price; }
            set
            {
                if (value < 0) throw new ArgumentException("Price cannot be negative.");
                price = value;
            }
        }
    }
    public class Program
    {
        public static void Main(string[] args)
        {
           
        }
    }
}