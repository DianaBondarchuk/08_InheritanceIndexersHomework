namespace _08_InheritanceIndexersHomework
{
    //    Завдання 1:
    //Розробити абстрактний клас «Геометрична Фігура» з методами:
    //•	GetArea – обчислення площі
    //•	GetPerimeter – обчислення периметра
    //Описати похідні класи:
    //	Трикутник
    //	Квадрат
    //	Ромб
    //	Прямокутник
    //	Паралелограм
    //	Трапеція
    //	Коло
    //	Еліпс.
    //Класи повинні містити характеристики певної фігури та конструктори, які їх встановлять.
    //Також реалізувати клас «Складена Фігура», який буде складатися з будь-якої кількості «Геометричних фігур»
    //(міститиме масив фігур). Класі повинен містити конструктор, який використовуючи params прийматиме перелік фігур
    //з який він буде складатися.

    abstract class GeometricFigure
    {
        public abstract double GetArea();
        public abstract double GetPerimeter();

        public virtual void Print()
        {
            Console.WriteLine($"Area : {GetArea():F2}, Perimeter : {GetPerimeter():F2}");
        }
    }

    class Triangle : GeometricFigure
    {
        public double A { get; set; }
        public double B { get; set; }
        public double C { get; set; }

        public Triangle(double a, double b, double c)
        {
            A = a; B = b; C = c;
        }

        public override double GetArea()
        {
            double s = (A + B + C) / 2;
            return Math.Sqrt(s * (s - A) * (s - B) * (s - C));
        }

        public override double GetPerimeter() => A + B + C;

        public override void Print()
        {
            Console.WriteLine($"Triangle : A = {A}, B = {B}, C = {C}");
            base.Print();
        }
    }

    class Square : GeometricFigure
    {
        public double Side { get; set; }
        public Square(double side) => Side = side;
        public override double GetArea() => Side * Side;
        public override double GetPerimeter() => 4 * Side;
        public override void Print()
        {
            Console.WriteLine($"Square : Side = {Side}");
            base.Print();
        }
    }

    class Rhombus : GeometricFigure
    {
        public double Diagonal1 { get; set; }
        public double Diagonal2 { get; set; }
        public double Side { get; set; }

        public Rhombus(double d1, double d2, double side)
        {
            Diagonal1 = d1; Diagonal2 = d2; Side = side;
        }

        public override double GetArea() => (Diagonal1 * Diagonal2) / 2;
        public override double GetPerimeter() => 4 * Side;

        public override void Print()
        {
            Console.WriteLine($"Rhombus : D1 = {Diagonal1}, D2 = {Diagonal2}, Side = {Side}");
            base.Print();
        }
    }

    class Rectangle : GeometricFigure
    {
        public double Width { get; set; }
        public double Height { get; set; }

        public Rectangle(double width, double height) { Width = width; Height = height; }
        public override double GetArea() => Width * Height;
        public override double GetPerimeter() => 2 * (Width + Height);

        public override void Print()
        {
            Console.WriteLine($"Rectangle : Width = {Width}, Height = {Height}");
            base.Print();
        }
    }

    class Parallelogram : GeometricFigure
    {
        public double Base { get; set; }
        public double Side { get; set; }
        public double Height { get; set; }

        public Parallelogram(double b, double s, double h) { Base = b; Side = s; Height = h; }
        public override double GetArea() => Base * Height;
        public override double GetPerimeter() => 2 * (Base + Side);

        public override void Print()
        {
            Console.WriteLine($"Parallelogram : Base = {Base}, Side = {Side}, Height = {Height}");
            base.Print();
        }
    }

    class Trapezoid : GeometricFigure
    {
        public double A { get; set; }
        public double B { get; set; }
        public double C { get; set; }
        public double D { get; set; }
        public double Height { get; set; }

        public Trapezoid(double a, double b, double c, double d, double h)
        { A = a; B = b; C = c; D = d; Height = h; }

        public override double GetArea() => (A + B) / 2 * Height;
        public override double GetPerimeter() => A + B + C + D;

        public override void Print()
        {
            Console.WriteLine($"Trapezoid : A = {A}, B = {B}, C = {C}, D = {D}, Height = {Height}");
            base.Print();
        }
    }

    class Circle : GeometricFigure
    {
        public double Radius { get; set; }
        public Circle(double radius) => Radius = radius;
        public override double GetArea() => Math.PI * Radius * Radius;
        public override double GetPerimeter() => 2 * Math.PI * Radius;

        public override void Print()
        {
            Console.WriteLine($"Circle : Radius = {Radius}");
            base.Print();
        }
    }

    class Ellipse : GeometricFigure
    {
        public double A { get; set; }
        public double B { get; set; }
        public Ellipse(double a, double b) { A = a; B = b; }

        public override double GetArea() => Math.PI * A * B;
        public override double GetPerimeter() =>
            Math.PI * (3 * (A + B) - Math.Sqrt((3 * A + B) * (A + 3 * B)));

        public override void Print()
        {
            Console.WriteLine($"Ellipse : A = {A}, B = {B}");
            base.Print();
        }
    }

    class CompositeFigure : GeometricFigure
    {
        GeometricFigure[] figures;
        public CompositeFigure(params GeometricFigure[] figs) => figures = figs;

        public override double GetArea()
        {
            double sum = 0;
            foreach (var f in figures) sum += f.GetArea();
            return sum;
        }

        public override double GetPerimeter()
        {
            double sum = 0;
            foreach (var f in figures) sum += f.GetPerimeter();
            return sum;
        }

        public override void Print()
        {
            foreach (var f in figures) f.Print();
            Console.WriteLine($"Total Area : {GetArea():F2}, Total Perimeter : {GetPerimeter():F2}");
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            Triangle t = new Triangle(3, 4, 5);
            Square s = new Square(5);
            Rhombus r = new Rhombus(6, 8, 5);
            Rectangle rec = new Rectangle(4, 6);
            Parallelogram p = new Parallelogram(5, 7, 4);
            Trapezoid tr = new Trapezoid(4, 6, 5, 5, 3);
            Circle c = new Circle(3);
            Ellipse e = new Ellipse(4, 2);

            GeometricFigure[] figures = { t, s, r, rec, p, tr, c, e };

            Console.WriteLine("------------ Individual Figures ------------\n");
            foreach (var f in figures)
            {
                f.Print();
                Console.WriteLine(new string('-', 50));
            }

            Console.WriteLine("\n------------ Composite Figure ------------\n");
            CompositeFigure composite = new CompositeFigure(t, s, r, rec, p, tr, c, e);
            composite.Print();
        }
    }
}