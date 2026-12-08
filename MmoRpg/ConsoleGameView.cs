using MmoRpg.Bases;
using MmoRpg.Buildings;
using MmoRpg.Field;
using MmoRpg.Game;
using MmoRpg.NeutralObjects;
using MmoRpg.Terrains;
using MmoRpg.Units;

namespace MmoRpg
{
    internal class ConsoleGameView
    {
        private readonly Dictionary<Guid, int> numbers = new Dictionary<Guid, int>();
        private bool hasField;
        private int section;

        public bool Step(GameFacade game)
        {
            if (!Console.IsOutputRedirected) Console.Clear();
            if (!hasField)
            {
                int choice = Menu("", "Выход", "Создать поле");
                if (choice == 0) return false;
                Run(game, NewField());
                return true;
            }

            game.ProcessInput("stats map");
            GameField field = game.StatsSnapshot ?? throw new InvalidOperationException("Снимок недоступен.");
            WriteMap(field);
            if (section == 0)
            {
                section = Menu("Главное меню", "Выход", "Управление полем", "Управление юнитами", "Управление базами", "Управление зданиями", "Ресурсы и исследования", "Местность", "Нейтральные объекты", "Статистика");
                return section != 0;
            }

            string command;
            try
            {
                switch (section)
                {
                    case 1: command = FieldMenu(field); break;
                    case 2: command = UnitMenu(field); break;
                    case 3: command = BaseMenu(field); break;
                    case 4: command = BuildingMenu(field); break;
                    case 5: command = EconomyMenu(field); break;
                    case 6: command = TerrainMenu(field); break;
                    case 7: command = NeutralMenu(field); break;
                    case 8: command = StatsMenu(field); break;
                    default: throw new InvalidOperationException();
                }
            }
            catch (OperationCanceledException)
            {
                Pause();
                return true;
            }
            if (command.Length > 0) Run(game, command);
            else if (section != 0) Pause();
            return true;
        }

        private void Run(GameFacade game, string command)
        {
            string result = game.ProcessInput(command);
            if (result == "Поле создано.")
            {
                hasField = true;
                numbers.Clear();
                section = 0;
            }
            Console.WriteLine();
            Console.WriteLine(result);
            Pause();
        }

        private static void Pause()
        {
            Console.WriteLine("Нажмите Enter, чтобы продолжить.");
            if (Console.ReadLine() == null) throw new EndOfStreamException();
        }

        private static int ReadInt(string prompt)
        {
            while (true)
            {
                Console.Write(prompt + ": ");
                string? input = Console.ReadLine();
                if (input == null) throw new EndOfStreamException();
                if (int.TryParse(input, out int value)) return value;
                Console.WriteLine("Введите целое число.");
            }
        }

        private static int Menu(string title, string back, params string[] labels)
        {
            if (title.Length > 0) Console.WriteLine("\n" + title);
            for (int i = 0; i < labels.Length; i++)
                Console.WriteLine($"{i + 1}. {labels[i]}");
            Console.WriteLine($"\n0. {back}\n");
            while (true)
            {
                int choice = ReadInt("Выберите действие");
                if (choice >= 0 && choice <= labels.Length) return choice;
                Console.WriteLine("Нет такого пункта.");
            }
        }

        private static string NewField()
        {
            return $"field {ReadInt("Ширина")} {ReadInt("Высота")} {ReadInt("Максимальное количество юнитов")}";
        }

        private static string Cell()
        {
            return $"{ReadInt("Координата X")} {ReadInt("Координата Y")}";
        }

        private static string Pick(string title, string labels, string values)
        {
            int choice = Menu(title, "Назад", labels.Split('|'));
            if (choice == 0) throw new OperationCanceledException();
            return values.Split(' ')[choice - 1];
        }

        private static string UnitType()
        {
            return Pick("Тип юнита", "Мечник|Копейщик|Лёгкий лучник|Тяжёлый лучник|Катафрактарий|Конный лучник", "swordsman spearman lightarcher heavyarcher cataphract horsearcher");
        }

        private string FieldMenu(GameField field)
        {
            int choice = Menu("Управление полем", "Назад", "Создать поле", "Создать копию", "Переключить поле", "Очистить поле", "Легенда");
            switch (choice)
            {
                case 1:
                    return NewField();
                case 2:
                    return "copy";
                case 3:
                    return "use";
                case 4:
                    return "clear";
                case 5:
                    Legend(); return "";
                default:
                    section = 0;
                    return "";
            }
        }

        private string UnitMenu(GameField field)
        {
            int choice = Menu("Управление юнитами", "Назад", "Создать юнита", "Переместить юнита", "Атаковать", "Использовать способность", "Изменить характеристику", "Удалить юнита");
            switch (choice)
            {
                case 1:
                    return $"create {UnitType()} {Cell()}";
                case 2:
                    return $"move {Select(field, "живой юнит")} {Cell()}";
                case 3:
                    Guid attacker = Select(field, "живой юнит");
                    return $"attack {attacker} {Select(field, "живой юнит", attacker)}";
                case 4:
                    Guid id = Select(field, "способность");
                    Unit? unit = field.GetUnit(id);
                    string ability;
                    if (unit is IShieldBearer)
                        ability = Pick("Действие", "Поднять щит|Опустить щит", "raise lower");
                    else if (unit is ISelfHealable)
                        ability = Pick("Действие", "Сменить тип урона|Вылечиться", "switch selfheal");
                    else
                        ability = "switch";
                    return $"ability {id} {ability}";
                case 5:
                    return $"change {Select(field, "юнит")} {Pick("Характеристика", "Здоровье|Броня|Атака|Магическое сопротивление", "health armor attack resistance")} {ReadInt("Изменение")}";
                case 6:
                    return $"remove {Select(field, "юнит")}";
                default:
                    section = 0;
                    return "";
            }
        }

        private string BaseMenu(GameField field)
        {
            int choice = Menu("Управление базами", "Назад", "Разместить базу", "Нанять юнита");
            switch (choice)
            {
                case 1:
                    return $"base {Cell()} {ReadInt("Здоровье")} {ReadInt("Броня")} {ReadInt("Ресурсы")} {ReadInt("Лимит юнитов базы")}";
                case 2:
                    return $"recruit {Select(field, "база")} {UnitType()} {Cell()}";
                default:
                    section = 0;
                    return "";
            }
        }

        private string BuildingMenu(GameField field)
        {
            int choice = Menu("Управление зданиями", "Назад", "Построить здание", "Произвести юнита", "Лечить юнита");
            switch (choice)
            {
                case 1:
                    return $"build {Select(field, "база")} {Pick("Здание", "Казарма (100)|Лаборатория (150)|Госпиталь (100)", "barracks laboratory hospital")} {Cell()}";
                case 2:
                    return $"produce {Select(field, "казарма")} {UnitType()} {Cell()}";
                case 3:
                    Guid hospital = Select(field, "госпиталь");
                    return $"heal {hospital} {Select(field, "пациент", hospital)}";
                default:
                    section = 0;
                    return "";
            }
        }

        private string EconomyMenu(GameField field)
        {
            int choice = Menu("Ресурсы и исследования", "Назад", "Пополнить базу", "Передать ресурсы зданию", "Провести исследование");
            switch (choice)
            {
                case 1:
                    return $"addresources {Select(field, "база")} {ReadInt("Количество ресурсов")}";
                case 2:
                    Guid owner = Select(field, "база со зданиями");
                    return $"distribute {owner} {Select(field, "здание", owner)} {ReadInt("Количество ресурсов")}";
                case 3:
                    return $"research {Select(field, "лаборатория")} {Pick("Исследование", "Атака|Броня", "attack armor")}";
                default:
                    section = 0;
                    return "";
            }
        }

        private string TerrainMenu(GameField field)
        {
            int choice = Menu("Местность", "Назад", "Изменить местность");
            switch (choice)
            {
                case 1:
                    return $"terrain {Pick("Местность", "Равнина|Лес|Болото", "plain forest swamp")} {Cell()}";
                default:
                    section = 0;
                    return "";
            }
        }

        private string NeutralMenu(GameField field)
        {
            int choice = Menu("Нейтральные объекты", "Назад", "Разместить объект", "Удалить объект", "Использовать объект", "Открыть сундук");
            switch (choice)
            {
                case 1:
                    return $"placeobject {Pick("Объект", "Сундук|Ловушка|Алтарь|Источник здоровья", "chest trap altar energy")} {Cell()}";
                case 2:
                    return $"removeobject {SelectNeutral(field)}";
                case 3:
                    return $"interact {Select(field, "юнит на объекте")}";
                case 4:
                    return $"collect {Select(field, "юнит на сундуке")}";
                default:
                    section = 0;
                    return "";
            }
        }

        private string StatsMenu(GameField field)
        {
            int choice = Menu("Статистика", "Назад", "Юниты", "Базы", "Здания", "Ресурсы", "Исследования", "Журнал событий");
            switch (choice)
            {
                case 1:
                    ShowStats(field, 1); return "";
                case 2:
                    ShowStats(field, 2); return "";
                case 3:
                    ShowStats(field, 3); return "";
                case 4:
                    ShowStats(field, 4); return "";
                case 5:
                    ShowStats(field, 5); return "";
                case 6:
                    ShowStats(field, 6); return "";
                default:
                    section = 0;
                    return "";
            }
        }

        private int Number(Guid id)
        {
            if (!numbers.TryGetValue(id, out int number))
            {
                number = numbers.Count + 1;
                numbers.Add(id, number);
            }
            return number;
        }

        private Guid Select(GameField field, string kind, Guid related = default)
        {
            Dictionary<int, Guid> choices = new Dictionary<int, Guid>();
            Console.WriteLine($"\nВыбор: {kind}");
            foreach (Unit unit in field)
            {
                bool allowed = false;
                switch (kind)
                {
                    case "юнит": allowed = true; break;
                    case "живой юнит": allowed = unit.IsAlive && unit.Id != related; break;
                    case "способность": allowed = unit.IsAlive && (unit is IShieldBearer || unit is IDamageTypeSwitcher); break;
                    case "юнит на объекте": allowed = unit.IsAlive && field.GetNeutralObjectAt(unit.X, unit.Y) != null; break;
                    case "юнит на сундуке": allowed = unit.IsAlive && unit.OwnerBase != null && field.GetNeutralObjectAt(unit.X, unit.Y) is TreasureChest; break;
                    case "пациент":
                        Building? hospital = field.GetBuilding(related);
                        allowed = hospital != null && unit.OwnerBase == hospital.OwnerBase && unit.IsAlive && unit.CurrentHealth < unit.MaxHealth &&
                            Math.Abs(unit.X - hospital.X) + Math.Abs(unit.Y - hospital.Y) == 1;
                        break;
                }
                if (allowed) AddChoice(choices, unit.Id, UnitName(unit), unit.X, unit.Y);
            }
            foreach (Building building in field.GetBuildings())
            {
                if ((kind == "казарма" && building is Barracks) || (kind == "лаборатория" && building is Laboratory) ||
                    (kind == "госпиталь" && building is Hospital) || (kind == "здание" && building.OwnerBase.Id == related))
                    AddChoice(choices, building.Id, BuildingName(building), building.X, building.Y);
            }
            if (kind == "база" || kind == "база со зданиями")
            {
                for (int y = 0; y < field.Height; y++)
                    for (int x = 0; x < field.Width; x++)
                    {
                        Base? owner = field.GetBase(x, y);
                        if (owner == null || !owner.IsAlive) continue;
                        if (kind == "база со зданиями")
                        {
                            bool found = false;
                            foreach (Building building in field.GetBuildings())
                                if (building.OwnerBase == owner) found = true;
                            if (!found) continue;
                        }
                        AddChoice(choices, owner.Id, "База", x, y);
                    }
            }
            int selected = SelectNumber(choices.Keys);
            return choices[selected];
        }

        private void AddChoice(Dictionary<int, Guid> choices, Guid id, string name, int x, int y)
        {
            int number = Number(id);
            choices.Add(number, id);
            Console.WriteLine($"{number}. {name} ({x}, {y})");
        }

        private static int SelectNumber(ICollection<int> choices)
        {
            if (choices.Count == 0)
            {
                Console.WriteLine("Подходящих объектов нет.");
                throw new OperationCanceledException();
            }
            Console.WriteLine("0. Назад");
            while (true)
            {
                int number = ReadInt("Номер объекта");
                if (number == 0) throw new OperationCanceledException();
                if (choices.Contains(number)) return number;
                Console.WriteLine("Выберите номер из списка.");
            }
        }

        private static string SelectNeutral(GameField field)
        {
            Dictionary<int, string> cells = new Dictionary<int, string>();
            for (int y = 0; y < field.Height; y++)
                for (int x = 0; x < field.Width; x++)
                {
                    NeutralObject? item = field.GetNeutralObjectAt(x, y);
                    if (item == null) continue;
                    int number = cells.Count + 1;
                    cells.Add(number, $"{x} {y}");
                    string name = "Источник здоровья";
                    if (item is TreasureChest) name = "Сундук";
                    if (item is Trap) name = "Ловушка";
                    if (item is Altar) name = "Алтарь";
                    Console.WriteLine($"{number}. {name} ({x}, {y})");
                }
            return cells[SelectNumber(cells.Keys)];
        }

        private static string UnitName(Unit unit)
        {
            if (unit is Swordsman) return "Мечник";
            if (unit is Spearman) return "Копейщик";
            if (unit is LightArcher) return "Лёгкий лучник";
            if (unit is HeavyArcher) return "Тяжёлый лучник";
            if (unit is Cataphract) return "Катафрактарий";
            return "Конный лучник";
        }

        private static string BuildingName(Building building)
        {
            if (building is Barracks) return "Казарма";
            if (building is Laboratory) return "Лаборатория";
            return "Госпиталь";
        }

        private void ShowStats(GameField field, int choice)
        {
            int count = 0;
            if (choice == 1)
                foreach (Unit unit in field)
                {
                    count++;
                    Console.WriteLine($"\n{UnitName(unit)} №{Number(unit.Id)} ({unit.X}, {unit.Y})");
                    string owner = "нет";
                    if (unit.OwnerBase != null) owner = Number(unit.OwnerBase.Id).ToString();
                    Console.WriteLine($"База: {owner}\nЗдоровье: {unit.CurrentHealth}/{unit.MaxHealth}\nБроня: {unit.ArmorValue} (эффективная: {unit.EffectiveArmor})");
                    string damage = unit.AttackType == Attributes.DamageType.Physical ? "физический" : "магический";
                    Console.WriteLine($"Атака: {unit.AttackValue}\nТип урона: {damage}\nСопротивление: {unit.MagicResistanceValue}%");
                    string terrain = field.GetTerrain(unit.X, unit.Y).Kind;
                    if (terrain == "Plain") terrain = "равнина";
                    else if (terrain == "Forest") terrain = "лес";
                    else terrain = "болото";
                    Console.WriteLine($"Местность: {terrain}\nМножитель скорости: {unit.SpeedMultiplier}");
                }
            if (choice == 3 || choice == 4)
                foreach (Building building in field.GetBuildings())
                {
                    count++;
                    Console.WriteLine($"\n{BuildingName(building)} №{Number(building.Id)} ({building.X}, {building.Y})\nБаза: {Number(building.OwnerBase.Id)}\nРесурсы: {building.Resources}");
                }
            if (choice != 1 && choice != 3)
                for (int y = 0; y < field.Height; y++)
                    for (int x = 0; x < field.Width; x++)
                    {
                        Base? owner = field.GetBase(x, y);
                        if (owner == null) continue;
                        count++;
                        Console.WriteLine($"\nБаза №{Number(owner.Id)} ({x}, {y})");
                        if (choice == 5)
                        {
                            Console.WriteLine($"Улучшение атаки: {Yes(owner.HasResearch(ResearchType.AttackUpgrade))}\nУлучшение брони: {Yes(owner.HasResearch(ResearchType.ArmorUpgrade))}");
                        }
                        else if (choice == 6)
                        {
                            if (owner.EventLog.Count == 0) Console.WriteLine("Журнал пуст.");
                            foreach (Observers.UnitEvent entry in owner.EventLog)
                            {
                                string action = "Создан";
                                if (entry.Type == Observers.UnitEventType.Damaged) action = $"Получил урон: {entry.Damage}";
                                if (entry.Type == Observers.UnitEventType.Destroyed) action = "Погиб";
                                Console.WriteLine($"{entry.Timestamp:u} Юнит №{Number(entry.UnitId)} — {action}");
                            }
                        }
                        else
                            Console.WriteLine($"Здоровье: {owner.CurrentHealth}/{owner.MaxHealth}\nБроня: {owner.ArmorValue}\nРесурсы: {owner.Resources}\nЮниты: {owner.UnitCount}/{owner.UnitLimit}");
                    }
            if (count == 0) Console.WriteLine("Нет данных.");
        }

        private static string Yes(bool value)
        {
            if (value) return "да";
            return "нет";
        }

        private static void Legend()
        {
            Console.WriteLine("\nСерый — равнина, зелёный — лес, синий — болото.");
            Console.WriteLine("S — мечник, P — копейщик, L/H — лёгкий/тяжёлый лучник, C/R — катафрактарий/конный лучник.");
            Console.WriteLine("B — база, K — казарма, D — лаборатория, G — госпиталь.");
            Console.WriteLine("C — сундук, T — ловушка, A — алтарь, E — источник.");
        }
        private void WriteMap(GameField field)
        {
            int cellWidth = Math.Max((field.Width - 1).ToString().Length, (numbers.Count + field.Size + 1).ToString().Length + 3);
            int rowWidth = Math.Max(3, (field.Height - 1).ToString().Length + 1);

            Console.WriteLine($"Поле {field.Width} x {field.Height}. Юнитов: {field.Size}/{field.UnitLimit}.");

            Console.Write(@"Y\X".PadLeft(rowWidth));
            for (int x = 0; x < field.Width; x++)
                Console.Write(x.ToString().PadLeft(cellWidth + 1));
            Console.WriteLine();

            for (int y = 0; y < field.Height; y++)
            {
                Console.Write(y.ToString().PadLeft(rowWidth));
                for (int x = 0; x < field.Width; x++)
                {
                    Console.Write(' ');
                    string text = CellText(field, x, y);
                    WriteCell(text.PadLeft(cellWidth), TerrainColor(field.GetTerrain(x, y)));
                }
                Console.WriteLine();
            }
        }

        private string CellText(GameField field, int x, int y)
        {
            if (field.GetBase(x, y) is Base owner)
                return $"B{Number(owner.Id)}";
            if (field.GetBuilding(x, y) is Building building)
                return $"{BuildingSymbol(building)}{Number(building.Id)}";

            char neutral = NeutralSymbol(field.GetNeutralObjectAt(x, y));
            Unit? unit = field.GetUnit(x, y);
            if (unit == null)
                return neutral.ToString();

            string actor = $"{UnitSymbol(unit)}{Number(unit.Id)}";
            if (neutral != '-')
                return $"{actor}/{neutral}";
            return actor;
        }

        private static void WriteCell(string text, ConsoleColor background)
        {
            if (Console.IsOutputRedirected)
            {
                Console.Write(text);
                return;
            }

            Console.BackgroundColor = background;
            Console.ForegroundColor = ConsoleColor.White;
            try
            {
                Console.Write(text);
            }
            finally
            {
                Console.ResetColor();
            }
        }

        private static ConsoleColor TerrainColor(Terrain terrain)
        {
            if (terrain.Kind == nameof(Forest)) return ConsoleColor.DarkGreen;
            if (terrain.Kind == nameof(Swamp)) return ConsoleColor.DarkBlue;
            return ConsoleColor.DarkGray;
        }
        private static char UnitSymbol(Unit unit)
        {
            if (unit is Swordsman) return 'S';
            if (unit is Spearman) return 'P';
            if (unit is LightArcher) return 'L';
            if (unit is HeavyArcher) return 'H';
            if (unit is Cataphract) return 'C';
            if (unit is HorseArcher) return 'R';
            return '?';
        }

        private static char BuildingSymbol(Building building)
        {
            if (building is Barracks) return 'K';
            if (building is Laboratory) return 'D';
            if (building is Hospital) return 'G';
            return '?';
        }

        private static char NeutralSymbol(NeutralObject? neutralObject)
        {
            if (neutralObject is TreasureChest) return 'C';
            if (neutralObject is Trap) return 'T';
            if (neutralObject is Altar) return 'A';
            if (neutralObject is EnergySource) return 'E';
            return '-';
        }
    }
}
