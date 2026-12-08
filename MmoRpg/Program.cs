using System.Text;
using MmoRpg.Game;

namespace MmoRpg
{
    internal static class Program
    {
        private static void Main()
        {
            Console.InputEncoding = Encoding.UTF8;
            Console.OutputEncoding = Encoding.UTF8;
            GameFacade game = new GameFacade(new GameMediator());
            ConsoleGameView view = new ConsoleGameView();
            try
            {
                while (view.Step(game))
                {
                }
            }
            catch (EndOfStreamException)
            {
            }
            Console.WriteLine("Завершение программы.");
        }
    }
}
