class Program
{
    public delegate int Calculate(int a, int b);

    public static int Add(int a, int b) => a + b;
    public static int Subtract(int a, int b) => a - b;

    public delegate double DiscountStrategy(double price);

    static void Main()
    {
        Calculate calc;

        calc = Add;
        Console.WriteLine("Add: " + calc(10, 5));

        calc = Subtract;
        Console.WriteLine("Subtract: " + calc(10, 5));

        double price = 1000;
        DiscountStrategy discount;

        discount = DiscountCalculator.FestivalDiscount;
        Console.WriteLine("Festival Discount: " + discount(price));

        discount = DiscountCalculator.SeasonalDiscount;
        Console.WriteLine("Seasonal Discount: " + discount(price));

        discount = DiscountCalculator.NoDiscount;
        Console.WriteLine("No Discount: " + discount(price));

        Console.WriteLine("--- Calculate Final Price (Strategy Methods) ---");


        Console.WriteLine("Festival Final Price: " +
            DiscountCalculator.CalculateFinalPrice(price, DiscountCalculator.FestivalDiscount));

        Console.WriteLine("Seasonal Final Price: " +
            DiscountCalculator.CalculateFinalPrice(price, DiscountCalculator.SeasonalDiscount));


        Console.WriteLine("No Discount Final Price: " +
            DiscountCalculator.CalculateFinalPrice(price, DiscountCalculator.NoDiscount));
    }
}