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
        "Welcome to the Second Assingment.\nSelect the number to choose funtionality or follow instructions:\n";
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
        switch (this.State)
        {
            case MenuState.ShowMain:
            {
                ShowMainMenu();
                break;
            }
            case MenuState.ShowTicketMaster:
            {
                ShowTicketMenu();
                break;
            }
            case MenuState.CalculateSingleTicket:
            {
                CalculateTickets(1);
                break;
            }
            case MenuState.CalculateMultipleTickets:
            {
                Console.WriteLine("How many are attending?");
                int numOfAtendees = int.TryParse(Console.ReadLine(), out int result) ? result : 0;
                CalculateTickets(numOfAtendees);
                break;
            }
            case MenuState.Show10Times:
            {
                Show10Times();
                break;
            }

            default:
            {
                Console.WriteLine("Unexpected behavior occured! Please contact support!");
                this.State = MenuState.Quit;
                break;
            }
        }
    }

    private void ShowMainMenu()
    {
        Console.WriteLine("Main menu:");
        Console.WriteLine("1. Purchase Movie Ticket!");
        Console.WriteLine("2. Ten Parrots");
        Console.WriteLine("0. Quit.");
        HandleInput(Console.ReadLine());
    }

    private void ShowTicketMenu()
    {
        Console.WriteLine("Ticket menu:\nSelect the right option to buy a cinema ticket:");
        Console.WriteLine("1. Single ticket");
        Console.WriteLine("2. Group ticket");
        Console.WriteLine("0. Main menu");
        HandleInput(Console.ReadLine());
    }

    private void Show10Times()
    {
        Console.WriteLine("There are 10 parrots sitting on a branch!");
        Console.WriteLine("Say something and hear it 10 times!");
        var input = Console.ReadLine();
        if (input is null || input.Trim() == string.Empty)
        {
            Console.WriteLine("You need to say something or nothing will happen!");
            pressEnter();
        }
        else
        {
            foreach (int num in Enumerable.Range(1, 10))
            {
                if (num != 10)
                {
                    Console.Write($"{input}, ");
                }
                else
                {
                    Console.Write($"{input}!");
                }
            }
            Console.WriteLine("\n");
            Console.WriteLine("Parrots have spoken!");
            pressEnter();
            this.State = MenuState.ShowMain;
        }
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
                else if (this.State == MenuState.ShowTicketMaster)
                {
                    this.State = MenuState.CalculateSingleTicket;
                }

                break;
            case "2":
                if (this.State == MenuState.ShowTicketMaster)
                {
                    this.State = MenuState.CalculateMultipleTickets;
                }
                else if (this.State == MenuState.ShowMain)
                {
                    this.State = MenuState.Show10Times;
                }
                break;
            case null:
                Console.Clear();
                Console.WriteLine("Need input!\nExiting...");
                Console.ReadLine();
                this.State = MenuState.Quit;
                break;
            default:
                Console.Clear();
                Console.WriteLine("Invalid input!\nPress return to try again:");
                Console.ReadLine();
                this.State = MenuState.ShowMain;
                break;
        }
    }

    private void CalculateTickets(int numOfTickets)
    {
        int ticketPrice;
        int totalCost = 0;
        int attendees = 0;
        if (numOfTickets <= 0)
        {
            Console.WriteLine(
                "Invalid numer!\nPlease enter a digit number representing number of people, like 2"
            );
            pressEnter();
            this.State = MenuState.CalculateMultipleTickets;
            return;
        }
        do
        {
            TOP:
            Console.WriteLine("How old are you?");
            Console.Write("Your age: ");
            var input = Console.ReadLine();
            int age = int.TryParse(input, out int result) ? result : 0;
            if (age <= 0)
            {
                Console.WriteLine(
                    "Invalid age!\nPlease enter a digit number representing age, like 25"
                );
                ticketPrice = 0;
                goto TOP;
            }
            else if (age > 100 || age < 5)
            {
                ticketPrice = 0;
            }
            else if (age < 20)
            {
                ticketPrice = 60;
            }
            else if (age > 64)
            {
                ticketPrice = 90;
            }
            else
                ticketPrice = 120;

            attendees++;
            totalCost += ticketPrice;
        } while (numOfTickets > attendees);

        Console.WriteLine(
            "Price for under 5 and over 100 is free.\nNormal price is 120 SEK, junior 60 SEK and Senior 90 SEK."
        );
        Console.WriteLine($"Total cost for {numOfTickets} the attendee(s): {totalCost} SEK.");
        pressEnter();
        this.state = MenuState.ShowTicketMaster;
    }

    private void pressEnter()
    {
        Console.WriteLine("Press Enter to continue");
        Console.ReadLine();
    }
}

public enum MenuState
{
    ShowMain,
    ShowTicketMaster,
    CalculateSingleTicket,
    CalculateMultipleTickets,
    Show10Times,
    Quit,
}
