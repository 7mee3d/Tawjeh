
public class Program
{


    private static int? CountCharacters (string text)
    {
        int ? count = 0 ; 
        if(string.IsNullOrWhiteSpace(text))
        return null ; 

        foreach(char character in text)
        {
            ++count;
        }

        return count;
    }

    private static void Main(string[] args)
    {

            Func<string , int? > funcCountCharacters =  CountCharacters ;
            var result = funcCountCharacters("Ahmed Jehad");

            System.Console.WriteLine(result);
            
    }
}