using MmoRpg.Factories;
using MmoRpg.Game;

namespace MmoRpg.Handlers
{
    public abstract class Handler
    {
        private Handler? next;
        protected GameFacade Game { get; }

        protected Handler(GameFacade game)
        {
            Game = game;
        }

        public Handler Then(Handler handler)
        {
            if (handler == null)
                throw new ArgumentNullException(nameof(handler));
            if (next != null)
                throw new InvalidOperationException("Следующий обработчик уже задан.");

            for (Handler? current = handler; current != null; current = current.next)
            {
                if (current == this)
                    throw new InvalidOperationException("Цепочка обработчиков не может содержать цикл.");
            }
            next = handler;
            return handler;
        }

        public string Handle(string? input)
        {
            if (string.IsNullOrWhiteSpace(input))
                return "Введите команду.";

            string[] args = input.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries);
            string name = args[0].ToLowerInvariant();
            for (Handler? current = this; current != null; current = current.next)
            {
                if (!current.Recognizes(name))
                    continue;

                try
                {
                    return current.Execute(name, args);
                }
                catch (FormatException error)
                {
                    return error.Message;
                }
                catch (ArgumentException error)
                {
                    return $"Неверные данные: {error.Message}";
                }
                catch (OverflowException)
                {
                    return "Значение выходит за допустимый диапазон.";
                }
                catch (InvalidOperationException error)
                {
                    return error.Message;
                }
            }
            return $"Неизвестная команда: {args[0]}.";
        }

        protected abstract bool Recognizes(string name);
        protected abstract string Execute(string name, string[] args);

        protected static void Require(string[] args, int count, string usage)
        {
            if (args.Length != count)
                throw new FormatException($"Формат: {usage}");
        }

        protected Guid Id(string text)
        {
            if (!Guid.TryParse(text, out Guid id))
                throw new FormatException($"Неверный ID: {text}.");
            return id;
        }

        protected static int Number(string text)
        {
            if (!int.TryParse(text, out int number))
                throw new FormatException($"Ожидалось целое число: {text}.");
            return number;
        }

        protected static string Result(bool? success)
        {
            if (success == true)
                return "Команда выполнена.";
            return "Операция отклонена.";
        }

        protected static UnitFactory Factory(string type)
        {
            switch (type.ToLowerInvariant())
            {
                case "swordsman": return new InfantryFactory("Swordsman");
                case "spearman": return new InfantryFactory("Spearman");
                case "lightarcher": return new ArcherFactory("LightArcher");
                case "heavyarcher": return new ArcherFactory("HeavyArcher");
                case "cataphract": return new CavalryFactory("Cataphract");
                case "horsearcher": return new CavalryFactory("HorseArcher");
                default: throw new FormatException($"Неизвестный тип юнита: {type}.");
            }
        }
    }
}
