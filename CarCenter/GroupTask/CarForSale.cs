
namespace GroupTask;

public class CarForSale
{
    public int Id { get; set; }
    public string Brand { get; set; }
    public string Model { get; set; }
    public int Year { get; set; }
    public double Price { get; set; }

    public static int defaultId = 0;

    public CarForSale(string brand, string model, double price, int year)
    {
        defaultId++;
        this.Id = defaultId;
        Brand = brand;
        Model = model;
        Price = price;
        Year = year;
    }
    public override string ToString()
    {
        return $"ID:{Id}\nBrand:{Brand}\nModel:{Model}\nYear:{Year}\nPrice:{Price:C}\n";  
    }
    public static CarForSale AddCarToList()
    {
        Console.Write("Avtomobilin markasini daxil edin:");
        string brand = Console.ReadLine();
        Console.Write("Avtomobilin modelini daxil edin:");
        string model = Console.ReadLine();
        Console.WriteLine("Avtomobilin ilini daxil edin:");
        int year = Convert.ToInt32(Console.ReadLine());
        Console.WriteLine("Avtomobilin qiymetini daxil edin:");
        double price = Convert.ToDouble(Console.ReadLine());
        CarForSale car = new CarForSale(brand, model, price, year);
        return car;
    }
}
