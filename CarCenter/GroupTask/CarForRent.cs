
namespace GroupTask;

public class CarForRent
{
    public bool IsFree { get; set; } = true;
    public int Id { get; set; }
    public string Brand { get; set; }
    public string Model { get; set; }
    public int Year { get; set; }
    public double Price { get; set; }

    private static int defaultId = 1;
    public CarForRent(string brand, string model, int year, double price)
    {

        this.Id = defaultId;
        this.Brand = brand;
        this.Model = model;
        this.Year = year;
        this.Price = price;
        defaultId++;
    }
    public static CarForRent MakeCarObjectForRent()
    {
        Console.WriteLine("Yeni masinin ID,Brand,Model,Il,Price-larini daxil edin:");
        Console.Write("Brandi daxil ele:");
        string brand = Console.ReadLine();
        Console.Write("Modeli daxil ele:");
        string model = Console.ReadLine();
        Console.Write("Qiymeti daxil ele:");
        double price = Convert.ToDouble(Console.ReadLine());
        Console.Write("Ili daxil ele:");
        int year = Convert.ToInt32(Console.ReadLine());
        CarForRent newCar = new CarForRent(brand, model, year, price);
        Console.WriteLine($" Brand:{brand}, Model:{model}, Year:{year},Price:${price} ");
        return newCar;
    }
    public bool RentCar()
    {
        if (IsFree)
        {
            Console.WriteLine($"Masinin Modeli: {Brand} {Model} | Masinin gunluk qiymeti:{Price}");
            Console.WriteLine($"{Brand} {Model} icareye verildi.");
            return true;
        }
        else
        {
            Console.WriteLine($"{Brand} {Model} goture bilmezsen masin doludur!.");
            return false;
        }
    }
    public override string ToString()
    {
        string status = IsFree ? "Bos" : "Icarededir";
        return
            $"--------------------------\n" +
            $"ID: {Id}\n" +
            $"Brand: {Brand}\n" +
            $"Model: {Model}\n" +
            $"Il: {Year}\n" +
            $"Qiymet: {Price}$\n" +
            $"Status: {status}\n" +
            $"--------------------------";
    }
}
