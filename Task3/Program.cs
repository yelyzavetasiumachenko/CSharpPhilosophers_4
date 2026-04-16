using System;
using System.Threading;

namespace Task3
{
    public class Table
    {
        // В C# для простого блокування використовують звичайні об'єкти
        private readonly object[] forks = new object[5];

        public Table()
        {
            for (int i = 0; i < forks.Length; i++)
            {
                forks[i] = new object();
            }
        }

        // Метод намагається взяти обидві виделки
        public bool TryGetForks(int leftFork, int rightFork)
        {
            bool leftAcquired = false;
            bool rightAcquired = false;

            // Намагаємося взяти першу виделку (аналог tryLock)
            Monitor.TryEnter(forks[leftFork], ref leftAcquired);

            if (leftAcquired)
            {
                // Намагаємося взяти другу виделку
                Monitor.TryEnter(forks[rightFork], ref rightAcquired);

                // Якщо праву виделку взяти не вдалося, ОБОВ'ЯЗКОВО кладемо ліву назад
                if (!rightAcquired)
                {
                    Monitor.Exit(forks[leftFork]);
                }
            }

            return leftAcquired && rightAcquired;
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
                Random rand = new Random(); // Генератор випадкових чисел для затримки

                for (int i = 0; i < 10; i++)
                {
                    Console.WriteLine($"Philosopher {id} is thinking {i + 1} times");

                    bool eating = false;

                    while (!eating)
                    {
                        if (table.TryGetForks(leftFork, rightFork))
                        {
                            Console.WriteLine($"Philosopher {id} is eating {i + 1} times");
                            table.PutForks(leftFork, rightFork);
                            eating = true;
                        }
                        else
                        {
                            // Чекаємо випадковий час до 10 мс (щоб уникнути livelock)
                            Thread.Sleep(rand.Next(1, 11));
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