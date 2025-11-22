// See https://aka.ms/new-console-template for more information
using System;

interface IVehicle
{
    void Start();
    void Stop();
    void Drive();
}

class Car : IVehicle
{
    public string Model { get; set; }
    public int Year { get; set; }

    public Car(string model, int year)
    {
        Model = model;
        Year = year;
    }

    public void Start() { Console.WriteLine($"{Model} запущено."); }
    public void Stop() { Console.WriteLine($"{Model} зупинено."); }
    public void Drive() { Console.WriteLine($"{Model} їде по дорозі."); }
}

class Motorcycle : IVehicle
{
    public string Brand { get; set; }

    public Motorcycle(string brand)
    {
        Brand = brand;
    }

    public void Start() { Console.WriteLine($"{Brand} мотоцикл заведено."); }
    public void Stop() { Console.WriteLine($"{Brand} мотоцикл зупинено."); }
    public void Drive() { Console.WriteLine($"{Brand} мотоцикл рухається."); }
}

class Truck : IVehicle
{
    public int LoadCapacity { get; set; }

    public Truck(int capacity)
    {
        LoadCapacity = capacity;
    }

    public void Start() { Console.WriteLine($"Вантажівка на {LoadCapacity} кг заведена."); }
    public void Stop() { Console.WriteLine("Вантажівку зупинено."); }
    public void Drive() { Console.WriteLine("Вантажівка рухається."); }
}

interface IPrintable
{
    void Print();
}

interface IBorrowable
{
    void BorrowItem();
    void ReturnItem();
    bool IsAvailable();
}

class Book : IPrintable, IBorrowable
{
    public string Title { get; set; }
    public string Author { get; set; }
    public int Year { get; set; }

    private bool available = true;

    public Book(string title, string author, int year)
    {
        Title = title;
        Author = author;
        Year = year;
    }

    public void Print() { Console.WriteLine($"{Title} — {Author}, {Year}. Доступна: {available}"); }

    public void BorrowItem()
    {
        if (available)
        {
            available = false;
            Console.WriteLine($"Книгу \"{Title}\" взято.");
        }
        else
        {
            Console.WriteLine($"Книга \"{Title}\" недоступна.");
        }
    }

    public void ReturnItem()
    {
        available = true;
        Console.WriteLine($"Книгу \"{Title}\" повернено.");
    }

    public bool IsAvailable() { return available; }
}

interface IProduct
{
    void DisplayInfo();
}

interface IShoppable
{
    void AddToCart();
}

class ElectronicDevice : IProduct
{
    public string Name { get; set; }
    public string Manufacturer { get; set; }
    public double Price { get; set; }

    public ElectronicDevice(string name, string manufacturer, double price)
    {
        Name = name;
        Manufacturer = manufacturer;
        Price = price;
    }

    public virtual void DisplayInfo()
    {
        Console.WriteLine($"{Name} ({Manufacturer}), ціна: {Price} грн");
    }
}

class Smartphone : ElectronicDevice, IShoppable
{
    public int CameraMP { get; set; }

    public Smartphone(string name, string manufacturer, double price, int cameraMP)
        : base(name, manufacturer, price)
    {
        CameraMP = cameraMP;
    }

    public override void DisplayInfo()
    {
        base.DisplayInfo();
        Console.WriteLine($"Камера: {CameraMP} МП");
    }

    public void AddToCart()
    {
        Console.WriteLine($"{Name} додано до кошика.");
    }
}

class Laptop : ElectronicDevice, IShoppable
{
    public int RAM { get; set; }

    public Laptop(string name, string manufacturer, double price, int ram)
        : base(name, manufacturer, price)
    {
        RAM = ram;
    }

    public override void DisplayInfo()
    {
        base.DisplayInfo();
        Console.WriteLine($"ОЗП: {RAM} ГБ");
    }

    public void AddToCart()
    {
        Console.WriteLine($"{Name} додано до кошика.");
    }
}

class Program
{
    static void Main()
    {
        TestAutopark();
        TestLibrary();
        TestShop();
    }

    static void TestAutopark()
    {
        IVehicle car = new Car("Toyota", 2020);
        IVehicle moto = new Motorcycle("Yamaha");
        IVehicle truck = new Truck(5000);

        car.Start();
        car.Drive();

        moto.Start();
        moto.Drive();

        truck.Start();
        truck.Drive();
    }

    static void TestLibrary()
    {
        Book b1 = new Book("Місто", "Валер'ян Підмогильний", 1928);

        b1.Print();
        b1.BorrowItem();
        b1.Print();
        b1.ReturnItem();
        b1.Print();
    }

    static void TestShop()
    {
        Smartphone phone = new Smartphone("Galaxy S24", "Samsung", 35000, 200);
        Laptop laptop = new Laptop("MacBook Air", "Apple", 48000, 16);

        phone.DisplayInfo();
        phone.AddToCart();

        laptop.DisplayInfo();
        laptop.AddToCart();
    }
}

