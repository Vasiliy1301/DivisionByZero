namespace DivisioonByZero;

public class Program
{
    Console.Write("Enter first number: ");
    int firstNumber = Convert.ToInt32(Console.ReadLine());

    Console.Write("Enter second number: ");
    int secondNumber = Convert.ToInt32(Console.ReadLine());

    try
    {
        if(firstNumber == 0 && secondNumber == 0)
            throw new NotFiniteNumberException("Error: both numbers are zero — undefined operation!");
    
        int result = firstNumber / secondNumber;
        Console.WriteLine($"Result: {result}");
    }
    catch (DivideByZeroException exception)
    {
        Console.WriteLine(exception.Message);
    }
    catch (NotFiniteNumberException exception)
    {
        Console.WriteLine(exception.Message);
    }
}