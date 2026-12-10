using System;
using TIC_TAC_TOE;

internal class Program
{
    public static void Main(string[] args)
    {
        UI_Methods.DisplayWelcomeMessage();
        UI_Methods.DisplayPlayer("One", "Two");
        UI_Methods.DisplaySymbolChoices("X", "O");
        UI_Methods.EnterSymbol();
        UI_Methods.ValidateSymbol("X", "O");
        UI_Methods.DisplayGameBoard(3, 3);
        UI_Methods.EnterPlayerMove(); 
    }
}