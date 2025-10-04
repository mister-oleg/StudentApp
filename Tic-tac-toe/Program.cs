using Tic_tac_toe;

namespace Tic_Tac_Toe
{
    class Program
    {
        public static void Main(string[] args)
        {
            MainGame mainGame = new MainGame();
            Console.WriteLine("Добро пожаловать в крестики нолики");
            while (true)
            {
                mainGame.PrintFields();
                if(mainGame.StatusGame()) break;
                mainGame.SwitchPlayerTurn();
                Console.Write($"Ход игрока {mainGame._turnPlayer}, введите число: ");
                mainGame.SwitchField(Console.ReadLine());
            }
            Console.WriteLine("Игра окончена");
        }
    }
}
