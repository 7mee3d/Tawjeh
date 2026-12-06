
using SupportTickets.Models;

public class Program
{

    private static void Main(string[] args)
    {
        var tickets = new List<SupportTicket>
{
    new(1, "Ahmed", "High", "Open", 5),
    new(2, "Mona", "Low", "Closed", 2),
    new(3, "Omar", "Critical", "Open", 8),
    new(4, "Sara", "Medium", "InProgress", 4),
    new(5, "Youssef", "High", "Closed", 6),
    new(6, "Nada", "Critical", "Open", 10),
    new(7, "Khaled", "Low", "InProgress", 3),
    new(8, "Salma", "Medium", "Open", 7),
    new(9, "Hassan", "High", "InProgress", 5),
    new(10, "Farah", "Low", "Closed", 1)
};



        #region EX 1 — Deferred Execution 

        //Deferred exec 
        var result = tickets.Where(t => t.Priority == "High");

        // Execute the query 
        foreach (var item in result) Console.WriteLine(item);

        #endregion

        #region EX 2 — Modify Underlying Collection 

        Console.WriteLine("\n\n\nEX 2 — Modify Underlying Collection ");
        var resultMUC = tickets.Where(t => t.EstimatedHours > 4);

        //Add new ticket Support
        tickets.Add(new SupportTicket(11, "Ramy", "High", "Open", 5));

        foreach (var item in tickets)
            Console.WriteLine(item);

        //explination how the new ticket printed : because we used the where -> the where opertation is deferred exec 


        #endregion

        #region EX 3 — Deferred vs Immediate Execution
        Console.WriteLine("\n\n\nEX 3 — Deferred vs Immediate Execution");

        var resultDIE1 = tickets.Where(t => t.Status == "Open");

        var resultDIE2 = tickets.Where(t => t.Status == "Open").ToList();

        tickets.Add(new SupportTicket(12, "Tariq", "High", "Open", 5));

        Console.WriteLine("\n\nPrint Deferred");
        foreach (var item in resultDIE1)
            Console.WriteLine(item);
        Console.WriteLine("\n\nPrint Immediate");
        foreach (var item in resultDIE2)
            Console.WriteLine(item);

        #endregion

        #region EX 4 — Multiple Enumeration

        Console.WriteLine("\n\n\nEX 4 — Multiple Enumeration");

        var resultME = tickets.Where(t => t.Status == "Open").ToList();
        //Muliple enumration 
        //var countTickets = resultME.Count();

        // solve this 
        // must use the result ME is the Immediate Execution not use (Display compile time error)
        var countTickets = resultME.Count;



        #endregion

        #region EX 5 — Captured Variables

        Console.WriteLine("\n\n\nEX 5 — Captured Variables");

        int minimumHours = 4;

        var resultCV = tickets.Where(t => t.EstimatedHours > minimumHours);

        minimumHours = 5;

        foreach (var item in resultCV)
            Console.WriteLine(item);



        #endregion

        #region EX 6 — Method vs Query Syntax
        Console.WriteLine("\n\n\nEX 6 — Method vs Query Syntax");

        //Get all tickets prioity = Critical and order by estimated Hours desc 

        //Method Syntax 

        var resultMethodSyntax =

                                    tickets.Where(t => t.Priority == "Critical")
                                    .OrderByDescending(t => t.EstimatedHours);


        var resultQuerySyntax =
                from tic in tickets
                where tic.Priority == "Critical"
                orderby tic.EstimatedHours descending
                select tic;



        Console.WriteLine("\n\nResult by method syntax : ");
        foreach (var item in resultMethodSyntax)
            Console.WriteLine(item);


        Console.WriteLine("\n\nResult by query syntax : ");
        foreach (var item in resultQuerySyntax)
            Console.WriteLine(item);


        #endregion
    }
}