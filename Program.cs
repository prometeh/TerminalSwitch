namespace TerminalSwitch;

internal class Program
{
    private static void Main(string[] args)
    {
        var app = new Run();
        while (app.State != MenuState.Quit)
        {
            app.run();
        }
    }
}

internal class Run
{
    private const string welcomeMsg =
        "Welcome to the Second Assingment.\nSelect the number to choose funtionality:\n";
    private MenuState state = MenuState.ShowMain;

    public MenuState State
    {
        get => state;
        set => state = value;
    }

    public void run()
    {
        Console.Clear();
        Console.WriteLine(welcomeMsg);
        if (this.State == MenuState.ShowMain)
        {
            ShowMainMenu();
        }
        else if (this.State == MenuState.ShowTicketMaster)
        {
            ShowTicketMenu();
        }
    }

    private void ShowMainMenu()
    {
        Console.WriteLine("Main menu:");
        Console.WriteLine("1. Purchase Movie Ticket!");
        Console.WriteLine("0. Quit.");
        HandleInput(Console.ReadLine());
    }

    private void ShowTicketMenu()
    {
        Console.WriteLine("1. Single ticket:");
        Console.WriteLine("2. Group ticket:");
        Console.WriteLine("0. Main menu:");
        HandleInput(Console.ReadLine());
    }

    private void HandleInput(string? input)
    {
        //  TODO: move the ifs to a separate function
        switch (input?.Trim())
        {
            case "0":
                if (this.State == MenuState.ShowMain)
                {
                    this.State = MenuState.Quit;
                }
                else
                {
                    this.State = MenuState.ShowMain;
                }

                break;
            case "1":
                if (this.State == MenuState.ShowMain)
                {
                    this.State = MenuState.ShowTicketMaster;
                }

                break;

            case null:
                Console.WriteLine("Invalid input!\nPress return to try again:");
                Console.ReadLine();
                this.State = MenuState.Quit;

                break;
            default:
                Console.WriteLine("Invalid input!\nPress return to try again:");
                Console.ReadLine();
                this.State = MenuState.ShowMain;

                break;
        }
    }
}

public enum MenuState
{
    ShowMain,
    ShowTicketMaster,
    Quit,
}
