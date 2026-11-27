using System;

interface IMovable
{
    void MoveHorizontal(int dx);
    void MoveVertical(int dy);
}

abstract class Figure : IMovable
{
    protected string color;
    protected bool visible;

    public Figure(string color)
    {
        this.color = color;
        visible = true;
    }

    public void ChangeColor(string newColor)
    {
        color = newColor;
    }

    public void SetVisible(bool value)
    {
        visible = value;
    }

    public abstract void MoveHorizontal(int dx);

    public abstract void MoveVertical(int dy);

    public virtual void Print()
    {
        string state = visible ? "видимая" : "невидимая";
        Console.WriteLine("Цвет: " + color + ", состояние: " + state);
    }
}

class Point : Figure
{
    protected int x;
    protected int y;

    public Point(int x, int y, string color) : base(color)
    {
        this.x = x;
        this.y = y;
    }

    public override void MoveHorizontal(int dx)
    {
        x += dx;
    }

    public override void MoveVertical(int dy)
    {
        y += dy;
    }

    public override void Print()
    {
        Console.Write("Точка (" + x + "; " + y + "). ");
        base.Print();
    }
}

class Circle : Point
{
    private double radius;

    public Circle(int x, int y, double radius, string color) : base(x, y, color)
    {
        this.radius = radius;
    }

    public double Area()
    {
        return Math.PI * radius * radius;
    }

    public override void Print()
    {
        Console.Write("Окружность, центр (" + x + "; " + y + "), радиус " + radius + ". ");
        Console.WriteLine("Цвет: " + color + ", состояние: " + (visible ? "видимая" : "невидимая"));
    }
}

class Rectangle : Point // прямоугольник
{
    private double width;
    private double height;

    public Rectangle(int x, int y, double width, double height, string color) : base(x, y, color)
    {
        this.width = width;
        this.height = height;
    }

    public double Area()
    {
        return width * height;
    }

    public override void Print()
    {
        Console.Write("Прямоугольник, левый верхний угол (" + x + "; " + y + "), ширина " + width + ", высота " + height + ". ");
        Console.WriteLine("Цвет: " + color + ", состояние: " + (visible ? "видимая" : "невидимая"));
    }
}

class Program
{
    static void Main()
    {

        Console.Write("Введите новый цвет: ");
        string newColor = Console.ReadLine();
        Console.Write("Введите сдвиг по горизонтали: ");
        int dx = int.Parse(Console.ReadLine());
        Console.Write("Введите сдвиг по вертикали: ");
        int dy = int.Parse(Console.ReadLine());

        Point point = new Point(1, 2, "красный");
        Circle circle = new Circle(3, 4, 5, "синий");
        Rectangle rectangle = new Rectangle(0, 0, 4, 6, "зелёный");

        Figure[] figures = { point, circle, rectangle };

        Console.WriteLine();
        Console.WriteLine("Исходное состояние:");
        for (int i = 0; i < figures.Length; i++)
        {
            figures[i].Print();
        }

        for (int i = 0; i < figures.Length; i++)
        {
            figures[i].MoveHorizontal(dx);
            figures[i].MoveVertical(dy);
            figures[i].ChangeColor(newColor);
        }

        Console.WriteLine();
        Console.WriteLine("После перемещения и смены цвета:");
        for (int i = 0; i < figures.Length; i++)
        {
            figures[i].Print();
        }

        for (int i = 0; i < figures.Length; i++)
        {
            figures[i].SetVisible(false);
        }

        Console.WriteLine();
        Console.WriteLine("После скрытия фигур:");
        for (int i = 0; i < figures.Length; i++)
        {
            figures[i].Print();
        }

        Console.WriteLine();
        Console.WriteLine("Площадь окружности: " + circle.Area());
        Console.WriteLine("Площадь прямоугольника: " + rectangle.Area());

    }
}
