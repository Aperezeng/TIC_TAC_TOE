namespace TIC_TAC_TOE;

public class UI_Methods
{
  public static void DisplayWelcomeMessage()
  {
    Console.WriteLine("Welcome! First player to complete three symbols in a row wins!");
  }

  public static void DisplayPlayer(string playerOne, string playerTwo)
  {
    Console.WriteLine(
      $"Hello there. you will be player {playerOne}. PC will be player {playerTwo}. Let's get started!");
  }

  public static void DisplaySymbolChoices(string crossSymbol, string circleSymbol)
  {
    Console.WriteLine($"Choose between the symbols {crossSymbol} or {circleSymbol}");
  }

  public static string EnterSymbol()
  {
    Console.WriteLine("Please enter your symbol of choice: ");
    string symbol = Console.ReadLine().ToUpper();
    return symbol;
  }

  public static void ValidateSymbol(string crossSymbol, string circleSymbol)
  {
    string symbol = EnterSymbol();
    while (symbol != crossSymbol && symbol != circleSymbol)
    {
      Console.WriteLine($"Invalid symbol. Please choose either {crossSymbol} or {circleSymbol}.");
      symbol = EnterSymbol();
    }

    if (symbol == crossSymbol)
    {
      Console.WriteLine($"You have chosen {crossSymbol}. PC will be {circleSymbol}.");
    }
    else
    {
      Console.WriteLine($"You have chosen {circleSymbol}. PC will be {crossSymbol}.");
    }
  }

  public static void DisplayGameBoard(int rows, int columns)
  {
    bool isPlaying = true;
    if (isPlaying)
    {
      Console.WriteLine("Here is the game board:");
      string horizontalBorder = "----+---+---";
      string verticalBorder = "|   |   |   |";
      for (int i = 0; i < rows; i++)
      {
        Console.WriteLine(horizontalBorder);
        for (int j = 0; j < columns - 1; j++)
        {
          Console.WriteLine(verticalBorder);
        }
      }

      Console.WriteLine(horizontalBorder);
    }
  }

  public static void EnterPlayerMove()
  {
    Console.WriteLine("Enter your move (row and column): ");
    int move = Convert.ToInt32(Console.ReadLine());
  }
}
