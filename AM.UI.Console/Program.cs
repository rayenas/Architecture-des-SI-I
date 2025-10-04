// See https://aka.ms/new-console-template for more information


using AM.Core.Domain;

Console.WriteLine("Hello, World!");


Plane p = new Plane();
p.PlaneID = 123456;
p.Capacity = 365;
p.ManufactureDate = new DateTime(2025, 12, 24);
p.PlaneType = PlaneType.BOEING;

Plane p2 = new Plane(PlaneType.BOEING, 365 , new DateTime(2025, 12, 24));

Plane p3 = new Plane { Capacity = 333 , PlaneID = 5 };

Console.WriteLine(p);
Console.WriteLine(p2);
Console.WriteLine(p3);





