using System;

namespace HWork
{
    abstract class CoffeeShop
    {
        protected string title;
        protected uint volume;
        protected double basePrice;
        protected double baseCalories;
        protected int syrupCount;
        protected int extraShots;

        public CoffeeShop(string title, uint volume, double basePrice, double baseCalories)
        {
            this.title = title;
            this.volume = volume;
            this.basePrice = basePrice;
            this.baseCalories = baseCalories;
            syrupCount = 0;
            extraShots = 0;
        }

        public void AddSyrup(int count)
        {
            if (count <= 0)
            {
                Console.WriteLine("Количество должно быть больше нуля.");
                return;
            }
            syrupCount += count;
            Console.WriteLine($"Добавлено порций сиропа: {count}. Всего: {syrupCount}");
        }

        public void AddEspressoShot(int count)
        {
            if (count <= 0)
            {
                Console.WriteLine("Количество должно быть больше нуля.");
                return;
            }
            extraShots += count;
            Console.WriteLine($"Добавлено порций эспрессо: {count}. Всего: {extraShots}");
        }

        public void RemoveSyrup(int count)
        {
            if (count <= 0)
            {
                Console.WriteLine("Количество должно быть больше нуля.");
                return;
            }
            if (syrupCount == 0 || count > syrupCount)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"Невозможно убрать {count} порц. сиропа (доступно: {syrupCount})!");
                Console.ResetColor();
            }
            else
            {
                syrupCount -= count;
                Console.WriteLine($"Убрано порций сиропа: {count}. Всего: {syrupCount}");
            }
        }

        public void RemoveEspressoShot(int count)
        {
            if (count <= 0)
            {
                Console.WriteLine("Количество должно быть больше нуля.");
                return;
            }
            if (extraShots == 0 || count > extraShots)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"Невозможно убрать {count} порц. эспрессо (доступно: {extraShots})!");
                Console.ResetColor();
            }
            else
            {
                extraShots -= count;
                Console.WriteLine($"Убрано порций эспрессо: {count}. Всего: {extraShots}");
            }
        }

        public void PrintInfo()
        {
            Console.WriteLine("\n---Информация о напитке---" +
                $"\nНазвание напитка: {title}" +
                $"\nОбъём: {volume} мл" +
                $"\nДобавки: сироп ({syrupCount} порц.), доп. эспрессо ({extraShots} порц.)" +
                $"\nИтоговая цена: {TotalPrice()} руб." +
                $"\nКалорийность: {TotalCalory()} ккал");
        }

        protected abstract double TotalPrice();
        protected abstract double TotalCalory();
    }

    class Espresso : CoffeeShop
    {
        public Espresso(uint volume) : base("Эспрессо", volume, 120, 5)
        {
        }

        protected override double TotalPrice()
        {
            double volumeMarkup = (volume - 200) * 0.3;
            return basePrice + volumeMarkup + (syrupCount * 30) + (extraShots * 50);
        }

        protected override double TotalCalory()
        {
            double volumeCalories = (volume - 200) * 0.02;
            return baseCalories + volumeCalories + (syrupCount * 90) + (extraShots * 5);
        }
    }

    class Cappuccino : CoffeeShop
    {
        public Cappuccino(uint volume) : base("Капучино", volume, 180, 110)
        {
        }

        protected override double TotalPrice()
        {
            double volumeMarkup = (volume - 300) * 0.4;
            return basePrice + volumeMarkup + (syrupCount * 30) + (extraShots * 50);
        }

        protected override double TotalCalory()
        {
            double volumeCalories = (volume - 300) * 0.45;
            return baseCalories + volumeCalories + (syrupCount * 90) + (extraShots * 5);
        }
    }

    internal class Program
    {
        static void ProcessOrder()
        {
            Console.Write("Меню: 1 - Эспрессо, 2 - Капучино\nВыберите напиток: ");
            string choice = Console.ReadLine();

            CoffeeShop drink = null;

            if (choice == "1")
            {
                Console.Write("Выберите объём (200, 300, 400 мл): ");
                uint vol = uint.Parse(Console.ReadLine());
                drink = new Espresso(vol);
            }
            else if (choice == "2")
            {
                Console.Write("Выберите объём (300, 400, 500 мл): ");
                uint vol = uint.Parse(Console.ReadLine());
                drink = new Cappuccino(vol);
            }
            else
            {
                Console.WriteLine("Неверный выбор.");
                return;
            }

            bool isModifying = true;
            while (isModifying)
            {
                Console.Write("\nИзменить состав заказа?\n1 - Добавить сироп (+30 руб, +90 ккал)\n2 - Добавить порцию эспрессо (+50 руб, +5 ккал)" +
                    "\n3 - Убрать сироп (-30 руб, -90 ккал)\n4 - Убрать порцию эспрессо (-50 руб, -5 ккал)\n0 - Завершить и вывести чек\nВаш выбор: ");
                string action = Console.ReadLine();

                switch (action)
                {
                    case "1":
                        Console.Write("Сколько порций сиропа добавить?: ");
                        int addSyrup = int.Parse(Console.ReadLine());
                        drink.AddSyrup(addSyrup);
                        break;
                    case "2":
                        Console.Write("Сколько порций эспрессо добавить?: ");
                        int addShots = int.Parse(Console.ReadLine());
                        drink.AddEspressoShot(addShots);
                        break;
                    case "3":
                        Console.Write("Сколько порций сиропа убрать?: ");
                        int remSyrup = int.Parse(Console.ReadLine());
                        drink.RemoveSyrup(remSyrup);
                        break;
                    case "4":
                        Console.Write("Сколько порций эспрессо убрать?: ");
                        int remShots = int.Parse(Console.ReadLine());
                        drink.RemoveEspressoShot(remShots);
                        break;
                    case "0":
                        isModifying = false;
                        break;
                    default:
                        Console.WriteLine("Неизвестная команда.");
                        break;
                }
            }

            drink.PrintInfo();
        }

        static void Main(string[] args)
        {
            Console.Clear();
            ProcessOrder();
            Console.ReadKey();
        }
    }
}
