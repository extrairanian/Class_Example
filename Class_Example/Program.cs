
Car.Start();
Car car1 = new Car()
{
    name = "BMW",
    model = "2026",
    speed = 220,
    price = 15000,
};
Console.WriteLine($"name : {car1.name} | model : {car1.model} | speed : {car1.speed} | price : {car1.price}");
Car car2 = new Car();
car2.name = "BENZ";
car2.model = "2025";
car2.speed = 225.5;
car2.price = 15000.250;
Console.WriteLine($"name : {car2.name} | model : {car2.model} | speed : {car2.speed} | price : {car2.price} ");
class Car
{
    public string name;
    public string model;
    public double speed;
    public double price;
    static public void Start()
    {
        Console.WriteLine("Car Started...");
    }
    public void Park()
    {
        Console.WriteLine("Car Parked...");
    }
}