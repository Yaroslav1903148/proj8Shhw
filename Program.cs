namespace proj8Shhw
{

    public delegate double MyNewDel(double a, double b);
       

    public class Program
    {
        static void Main(string[] args)
        {
            MyNewDel add = (a,b) => a+b;
            MyNewDel sub = (a,b) => a-b;
            MyNewDel mul = (a,b) => a*b;
            MyNewDel dil = (a,b) => a/b;

            double x = 10;
            double y = 5;

            Console.WriteLine($"Додавання: {Calc(add, x, y)}");
            Console.WriteLine($"Ділення: {Calc(sub, x, y)}");
            Console.WriteLine($"Множення: {Calc(mul, x, y)}");
            Console.WriteLine($"Ділення: {Calc(dil, x, y)}");


        }

        static double Calc(MyNewDel my, double a, double b)
        {
            return my(a,b);
        }
    }
}
