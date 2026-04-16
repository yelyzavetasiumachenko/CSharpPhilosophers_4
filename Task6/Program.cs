using System;
using System.Threading;

namespace Task6
{
    public class Table
    {
        // Масив об'єктів для синхронізації (замків)
        private readonly object[] forks = new object[5];

        public Table()
        {
            for (int i = 0; i < forks.Length; i++)
            {
                forks[i] = new object();
            }
        }

        // Метод намагається взяти обидві виделки з таймаутом
        public bool TryGetForks(int leftFork, int rightFork)
        {
            // Намагаємося взяти першу виделку. Чекаємо максимум 50 мілісекунд.
            if (Monitor.TryEnter(forks[leftFork], 50))
            {
                // Якщо першу взяти вдалося, намагаємося взяти другу (теж чекаємо до 50 мс)
                if (Monitor.TryEnter(forks[rightFork], 50))
                {
                    return true; // Успіх! Отримали обидві виделки
                }
                else
                {
                    // Якщо час вийшов і другу взяти НЕ вдалося - ОБОВ'ЯЗКОВО відпускаємо першу
                    Monitor.Exit(forks[leftFork]);
                }
            }

            // Повертаємо false, якщо не вдалося взяти обидві виделки за відведений час
            return false;
        }

        public void PutForks(int leftFork, int rightFork)
        {
            Monitor.Exit(forks[rightFork]);
            Monitor.Exit(forks[leftFork]);
        }
    }

    public class Philosopher
    {
        private readonly Table table;
        private readonly CountdownEvent countdown;
        private readonly int leftFork, rightFork;
        private readonly int id;

        public Philosopher(int id, Table table, CountdownEvent countdown)
        {
            this.id = id;
            this.table = table;
            this.countdown = countdown;

            this.rightFork = id;
            this.leftFork = (id + 1) % 5;

            new Thread(Run).Start();
        }

        private void Run()
        {
            try
            {
                Random rand = new Random();

                for (int i = 0; i < 10; i++)
                {
                    Console.WriteLine($"Philosopher {id} is thinking {i + 1} times");

                    bool eating = false;

                    while (!eating)
                    {
                        // Викликаємо метод столу, який чекатиме на виделки
                        if (table.TryGetForks(leftFork, rightFork))
                        {
                            Console.WriteLine($"Philosopher {id} is eating {i + 1} times");

                            // Імітуємо час, потрібний на саму їжу
                            Thread.Sleep(10);

                            // Повертаємо виделки на стіл
                            table.PutForks(leftFork, rightFork);
                            eating = true;
                        }
                        else
                        {
                            // Відступ: якщо за 50 мс взяти виделки не вийшло, 
                            // відпочиваємо випадковий час до 20 мс і пробуємо знову.
                            Thread.Sleep(rand.Next(1, 21));
                        }
                    }
                }
            }
            finally
            {
                countdown.Signal();
            }
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Table table = new Table();

            using (CountdownEvent countdown = new CountdownEvent(5))
            {
                for (int i = 0; i < 5; i++)
                {
                    new Philosopher(i, table, countdown);
                }

                countdown.Wait();
            }
        }
    }
}