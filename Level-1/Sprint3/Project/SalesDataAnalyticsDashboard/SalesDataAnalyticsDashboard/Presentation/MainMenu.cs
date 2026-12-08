namespace SalesDataAnalyticsDashboard.Presentation;

public class MainMenu
{

    SalesMenu SM = null!;
    CustomerMenu CM = null!;
    
    

    public MainMenu()
    {
        this.SM = new();
        this.CM = new();
        
    }

    private void _ShowSaleMenu()
    {
        Console.WriteLine("==================================================");
        Console.WriteLine("          SALES DATA ANALYTICS DASHBOARD");
        Console.WriteLine("==================================================");
        Console.WriteLine();
        Console.WriteLine("  1. Sales Reports");
        Console.WriteLine("  2. Customer Analytics");
        Console.WriteLine("  3. Product Analytics");
        Console.WriteLine("  4. Category Analytics");
        Console.WriteLine("  0. Exit");
        Console.WriteLine("==================================================");
        Console.WriteLine();
        
    }

    public void Startup()
    {
        while (true)
        {
            Console.Clear();
            _ShowSaleMenu();

            byte choice = 0; 
            Console.Write("  Enter your choice: ");
            while (!byte.TryParse(Console.ReadLine() , out choice) || choice > 4)
                Console.WriteLine("Invalid choice : ");

            switch (choice)
            {
                case 1 :
                    {
                        SM.SalesReportMenu();
                        break;
                    }
                case 2 :
                    {
                        CM.CustomerAnalyticsMenu();
                        break;
                    }
                    
      
                default : break; 
                
            }
            
            
        }
    }
}
