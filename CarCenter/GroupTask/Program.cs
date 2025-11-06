using GroupTask;
using System.Diagnostics;
using System.Reflection;

Bank bank = new Bank();
List<CarForSale> carList = new List<CarForSale>();
CarForSale car = new CarForSale("BMW", "M5", 1241.0, 2006);
CarForSale car1 = new CarForSale("Merc", "cls", 17321, 2010);
CarForSale car2 = new CarForSale("Hyundai", "Elantra", 23423, 2011);
CarForSale car3 = new CarForSale("BMW", "I4", 19800, 2019);
carList.Add(car);
carList.Add(car1);
carList.Add(car2);
carList.Add(car3);


BURAGEL:
Console.WriteLine("\n\n----------RENT AND SELLING----------");
Console.WriteLine("1.Car Sale");
Console.WriteLine("2.Rent a Car");
Console.WriteLine("3.Bank");
Console.WriteLine("-------------------------------");
Console.Write("Seciminizi edin:");
int choice = Convert.ToInt32(Console.ReadLine());

List<CarForRent> carListForRent = new List<CarForRent>();
CarForRent carForRent = new CarForRent("Hyundai", "Accent", 2007, 150);
CarForRent carForRent1 = new CarForRent("Hyundai", "Elantra", 2015, 180);
CarForRent carForRent2 = new CarForRent("Mercedes", "E-Class", 2022, 220);
CarForRent carForRent3 = new CarForRent("BMW", "I4", 2019, 250);
CarForRent carForRent4 = new CarForRent("KIA", "Ceed", 2012, 90);

carListForRent.Add(carForRent);
carListForRent.Add(carForRent1);
carListForRent.Add(carForRent2);
carListForRent.Add(carForRent3);
carListForRent.Add(carForRent4);

void ShowInfoForRent()
{
    foreach (var car in carList)
    {
        Console.WriteLine(car);
    }
}
switch (choice)
{
    case 1:
        Console.WriteLine("-------------------------------");
        Console.WriteLine("\n\n----------CAR SELLING----------");
        Console.WriteLine("1.Masin elave et");
        Console.WriteLine("2.Masinlara bax");
        Console.WriteLine("3.Masin sil");
        Console.WriteLine("4.Masinlari filtrle");
        Console.WriteLine("5.Masini qiymete gore cesidle.");
        Console.WriteLine("6.Masin al");
        Console.WriteLine("-------------------------------");
        Console.Write("Istediyiniz secimi daxil edin:");
        int choice1 = Convert.ToInt32(Console.ReadLine());
        switch (choice1)
        {
            case 1:
                carList.Add(CarForSale.AddCarToList());
                goto BURAGEL;

            case 2:
                foreach (var item in carList)
                {
                    Console.WriteLine(item);
                }
                goto BURAGEL;
            case 3:
                Console.WriteLine("Silmek istediyiniz id-ni daxil edin.");
                int some = Convert.ToInt32(Console.ReadLine());
                carList.Remove(carList.Find(x => x.Id == some));
                goto BURAGEL;
            case 4:
                Console.WriteLine("Baslangic ili daxil edin.");
                int user_year = Convert.ToInt32(Console.ReadLine());
                var filteredCars = carList.Where(c => c.Year > user_year).ToList();
                foreach (var item in filteredCars)
                {
                    Console.WriteLine(item);
                }
                goto BURAGEL;
            case 5:
                var carList2 = carList.OrderBy(c => c.Year).ToList();
                foreach (var item in carList2)
                {
                    Console.WriteLine(item);
                }
                goto BURAGEL;
            case 6:
                Console.WriteLine("Elimizde olan avtomobiller\n");
                foreach (var item in carList)
                {
                    Console.WriteLine(item);
                }
                Console.Write("almaq istediyiniz masinin id-ni daxil edin:");
                int car_id = Convert.ToInt32(Console.ReadLine());
                CarForSale user_car = carList.Find(c => c.Id == car_id);
                if (user_car.Price <= bank.Balance)
                {
                    bank.Balance -= user_car.Price;
                    carList.RemoveAt(car_id);
                    Console.WriteLine("Masininiz xeyirli olsun");
                }
                else
                {
                    Console.WriteLine("Budcenize uygun deyil");
                }
                goto BURAGEL;
        }
        break;
    case 2:
        Console.WriteLine("\n=== Masin icare menyusu ===");
        Console.WriteLine("2.1 Masin elave et");
        Console.WriteLine("2.2 Masinlara bax");
        Console.WriteLine("2.3 Masini sil (ID ile)");
        Console.WriteLine("2.4 Masinlari filtr et (bu ilden asagilari gostermesin)");
        Console.WriteLine("2.5 Masinlari cesidle (qiymete gore)");
        Console.WriteLine("2.6 Masini icareye gotur");
        Console.Write("Alt-seciminiz: ");
        int choiceForRent = Convert.ToInt32(Console.ReadLine());
        switch (choiceForRent)
        {
            case 1:
                Console.WriteLine("Yeni masinin elave olunmasi:");
                carListForRent.Add(CarForRent.MakeCarObjectForRent());
                goto BURAGEL;
            case 2:
                Console.WriteLine("Masin siyahisi:");
                ShowInfoForRent();
                goto BURAGEL;
            case 3:
                Console.Write("Silmek istediyiniz masinin ID-sini daxil edin:");
                int id = Convert.ToInt32(Console.ReadLine());
                CarForRent carToRemove = carListForRent.Find(c => c.Id == id);
                if (carToRemove != null)
                {
                    carListForRent.Remove(carToRemove);
                    Console.WriteLine("Masin silindi.");
                }
                else
                {
                    Console.WriteLine("Bu ID-de masin tapilmadi.");
                }
                goto BURAGEL;
            case 4:
                Console.Write("Ili daxil et (bu ilden boyuk olan masinlar gosterilecek): ");
                int userYear = Convert.ToInt32(Console.ReadLine());
                var filteredCars = carList.Where(c => c.Year > userYear);
                if (!filteredCars.Any())
                {
                    Console.WriteLine("Bu ilden boyuk masin tapilmadi.");
                }
                else
                {
                    Console.WriteLine("\n--- Filtrlenmis masinlar ---");
                    foreach (var some in filteredCars)
                    {
                        Console.WriteLine(some);
                    }
                }
                goto BURAGEL;
            case 5:
                Console.WriteLine("\n--- Cesidlenmis masinlar ---");
                var car_List = carList.OrderBy(c => c.Price).ToList();
                foreach (var some in car_List)
                {
                    Console.WriteLine(some);
                }
                goto BURAGEL;
            case 6:
                Console.Write("Icareye verilecek masinin ID-sini daxil et: ");
                int rentId = Convert.ToInt32(Console.ReadLine());
                Console.Write("Masini nece gunluk isteyirsiniz? :");
                int days = Convert.ToInt32(Console.ReadLine());
                double totalPrice = carListForRent[rentId].Price * days;
                Console.WriteLine($"Umumi qiymet:{totalPrice}");
                CarForRent rentCar = carListForRent.Find(c => c.Id == rentId);
                if (rentCar != null)
                {
                    if (rentCar.RentCar())
                    {
                        if (totalPrice >= bank.Balance)
                        {
                            bank.Balance -= totalPrice;
                            Console.WriteLine("Xeyirli olsun.");
                        }
                        else
                        {
                            Console.WriteLine("Pulunquz catmadi");
                        }
                    }
                }
                else
                {
                    Console.WriteLine("Bu ID-de masin tapilmadi.");
                }
                goto BURAGEL;
        }
        break;
    case 3:
        Console.WriteLine("Xos gelmisiz;");
        Console.WriteLine("1.Hesab yarat.");
        Console.WriteLine("2.Butun hesablari goster.");
        Console.WriteLine("3.Hesabi artir.");
        Console.WriteLine("4.Pul cixarisi et.");
        Console.WriteLine("Zehmet olmasa secim edin");
        int choiceForBank = Convert.ToInt32(Console.ReadLine());
        switch (choiceForBank)
        {
            case 1:
                bank.CreateAccount();
                goto BURAGEL;
            case 2:
                bank.DisplayAllAccounts();
                goto BURAGEL;
            case 3:
                bank.DepositMoney();
                goto BURAGEL;
            case 4:
                bank.WithdrawMoney();
                goto BURAGEL;
            default:
                Console.WriteLine("This is not correct choice.");
                goto BURAGEL;
        }
    default:
        Console.WriteLine("Yanlis secim.");
        Console.ReadLine();
        goto BURAGEL;
}