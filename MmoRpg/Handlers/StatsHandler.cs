using System.Text;
using MmoRpg.Bases;
using MmoRpg.Buildings;
using MmoRpg.Commands;
using MmoRpg.Field;
using MmoRpg.Game;
using MmoRpg.Observers;
using MmoRpg.Units;

namespace MmoRpg.Handlers
{
    internal class StatsHandler : Handler
    {
        private static readonly string[] sections = { "", "map", "units", "buildings", "resources", "research", "events" };

        public StatsHandler(GameFacade game) : base(game)
        {
        }

        protected override bool Recognizes(string name)
        {
            return name == "stats";
        }

        protected override string Execute(string name, string[] args)
        {
            const string usage = "stats [map|units|buildings|resources|research|events]";
            if (args.Length > 2)
                throw new FormatException($"Формат: {usage}");

            string section = args.Length == 1 ? "" : args[1].ToLowerInvariant();
            if (Array.IndexOf(sections, section) < 0)
                throw new FormatException($"Формат: {usage}");

            StatsCommand command = new StatsCommand(Game);
            command.Execute();
            GameField field = command.Result ?? throw new InvalidOperationException("Снимок поля недоступен.");
            Game.StatsSnapshot = field;
            return Format(field, section);
        }

        internal static string Format(GameField field, string section)
        {
            StringBuilder output = new StringBuilder();

            if (section == "" || section == "map")
                output.AppendLine($"Поле {field.Width} x {field.Height}. Юнитов: {field.Size}/{field.UnitLimit}.");
            if (section == "" || section == "units")
            {
                foreach (Unit unit in field)
                {
                    string location = TerrainName(field.GetTerrain(unit.X, unit.Y).Kind);
                    string owner = unit.OwnerBase == null ? "нет" : unit.OwnerBase.Id.ToString();
                    string attack = unit.AttackType == Attributes.DamageType.Physical ? "физическая" : "магическая";
                    output.AppendLine($"{UnitName(unit.GetUnitType())} {unit.Id} ({unit.X}, {unit.Y}), база: {owner}, здоровье: {unit.CurrentHealth}/{unit.MaxHealth}, броня: {unit.ArmorValue}/{unit.EffectiveArmor}, атака: {unit.AttackValue} ({attack}), сопротивление: {unit.MagicResistanceValue}%, местность: {location}, скорость: {unit.SpeedMultiplier}.");
                }
            }
            if (section == "" || section == "buildings" || section == "resources")
            {
                foreach (Building building in field.GetBuildings())
                    output.AppendLine($"{BuildingName(building.GetBuildingType())} {building.Id} ({building.X}, {building.Y}), база: {building.OwnerBase.Id}, ресурсы: {building.Resources}.");
            }
            if (section == "" || section == "resources" || section == "research" || section == "events")
                WriteBases(field, section, output);

            if (output.Length == 0)
                return "Нет данных.";
            return output.ToString().TrimEnd();
        }

        private static void WriteBases(GameField field, string section, StringBuilder output)
        {
            for (int x = 0; x < field.Width; x++)
            {
                for (int y = 0; y < field.Height; y++)
                {
                    Base? owner = field.GetBase(x, y);
                    if (owner == null)
                        continue;

                    if (section == "" || section == "resources")
                        output.AppendLine($"База {owner.Id} ({x}, {y}), здоровье: {owner.CurrentHealth}/{owner.MaxHealth}, броня: {owner.ArmorValue}, ресурсы: {owner.Resources}, юниты: {owner.UnitCount}/{owner.UnitLimit}.");
                    else if (section == "research")
                        WriteResearch(owner, output);
                    else
                    {
                        foreach (UnitEvent unitEvent in owner.EventLog)
                            output.AppendLine($"База {owner.Id} | {unitEvent.Timestamp:u} | {EventName(unitEvent.Type)} | Юнит {unitEvent.UnitId} | Урон: {unitEvent.Damage}.");
                    }
                }
            }
        }

        private static void WriteResearch(Base owner, StringBuilder output)
        {
            string attack = owner.HasResearch(ResearchType.AttackUpgrade) ? "да" : "нет";
            string armor = owner.HasResearch(ResearchType.ArmorUpgrade) ? "да" : "нет";
            output.AppendLine($"База {owner.Id}: атака — {attack}, броня — {armor}.");
        }


        private static string UnitName(string type)
        {
            switch (type)
            {
                case nameof(Swordsman): return "Мечник";
                case nameof(Spearman): return "Копейщик";
                case nameof(LightArcher): return "Лёгкий лучник";
                case nameof(HeavyArcher): return "Тяжёлый лучник";
                case nameof(Cataphract): return "Катафрактарий";
                case nameof(HorseArcher): return "Конный лучник";
                default: return "Юнит";
            }
        }

        private static string BuildingName(string type)
        {
            switch (type)
            {
                case nameof(Barracks): return "Казарма";
                case nameof(Laboratory): return "Лаборатория";
                case nameof(Hospital): return "Госпиталь";
                default: return "Здание";
            }
        }

        private static string TerrainName(string type)
        {
            switch (type)
            {
                case "Plain": return "равнина";
                case "Forest": return "лес";
                case "Swamp": return "болото";
                default: return "неизвестно";
            }
        }

        private static string EventName(UnitEventType type)
        {
            switch (type)
            {
                case UnitEventType.Created: return "Создан";
                case UnitEventType.Damaged: return "Получил урон";
                case UnitEventType.Destroyed: return "Погиб";
                default: return "Событие";
            }
        }
    }
}
