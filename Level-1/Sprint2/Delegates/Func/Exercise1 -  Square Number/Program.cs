
public class Program
{

    private static int SquareNumber(int number) => number * number;


    private static void Main(string[] args)
    {
        // Func is a genaric delegate or built-in delegate 
        // take the parameter zero to 16 parameters 
        //Syntax -> Func <Type parameter , return type> 

        //  Func<int , int> funcSquareNumber = SquareNumber;
        Func<int, int> funcSquareNumber = (int number) => number * number;


        // System.Console.WriteLine(funcSquareNumber.Invoke(10));  
        System.Console.WriteLine(funcSquareNumber(10));
    }
}