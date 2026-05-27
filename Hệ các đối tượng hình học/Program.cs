using HeCacDoiTuongHinhHoc;

Shape shape = new Shape("red", true);
Console.WriteLine(shape);

Circle circle = new Circle(5.0, "blue", false);
Console.WriteLine(circle);
Console.WriteLine("Circle area: " + circle.GetArea());
Console.WriteLine("Circle perimeter: " + circle.GetPerimeter());

Rectangle rectangle = new Rectangle(2.0, 4.0, "yellow", true);
Console.WriteLine(rectangle);
Console.WriteLine("Rectangle area: " + rectangle.GetArea());
Console.WriteLine("Rectangle perimeter: " + rectangle.GetPerimeter());

Square square = new Square(3.0, "black", true);
Console.WriteLine(square);
Console.WriteLine("Square area: " + square.GetArea());
Console.WriteLine("Square perimeter: " + square.GetPerimeter());

square.SetSide(6.0);
Console.WriteLine("After changing side:");
Console.WriteLine(square);

