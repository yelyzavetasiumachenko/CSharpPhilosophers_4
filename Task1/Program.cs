using System;
using System.Threading;

namespace Task1
{
    public class Table
    {
        private readonly SemaphoreSlim[] forks = new SemaphoreSlim[5];

        public Table()
        {
            for (int i = 0; i < forks.Length; i++)
            {
                forks[i] = new SemaphoreSlim(1, 1);
            }
        }

        public void GetFork(int id)
        {
            forks[id].Wait();
        }

        public void PutFork(int id)
        {
            forks[id].Release();
        }
    }

    public class Philosopher
    {
        private readonly Table table;
        private readonly CountdownEvent countdown;
        private readonly int firstFork, secondFork;
        private readonly int id;

        // Передаємо CountdownEvent у конструктор
        public Philosopher(int id, Table table, CountdownEvent countdown)
        {
            this.id = id;
            this.table = table;
            this.countdown = countdown;

            int rightFork = id;
            int leftFork = (id + 1) % 5;

            // Асиметричний філософ: останній бере виделки у зворотному порядку
            if (id == 4)
            {
                this.firstFork = leftFork;
                this.secondFork = rightFork;
            }
            else
            {
                this.firstFork = rightFork;
                this.secondFork = leftFork;
            }

            // Запускаємо потік одразу, без збереження посилання на нього
            new Thread(Run).Start();
        }

        private void Run()
        {
            try
            {
                for (int i = 0; i < 10; i++)
                {
                    Console.WriteLine($"Philosopher {id} is thinking {i + 1} times");

                    table.GetFork(firstFork);
                    table.GetFork(secondFork);

                    Console.WriteLine($"Philosopher {id} is eating {i + 1} times");

                    table.PutFork(secondFork);
                    table.PutFork(firstFork);
                }
            }
            finally
            {
                // Гарантовано зменшуємо лічильник на 1, коли потік завершує роботу
                countdown.Signal();
            }
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Table table = new Table();

            // Створюємо лічильник, який чекатиме на 5 сигналів
            using (CountdownEvent countdown = new CountdownEvent(5))
            {
                for (int i = 0; i < 5; i++)
                {
                    new Philosopher(i, table, countdown);
                }

                // Головний потік зупиняється тут і чекає, поки лічильник не стане 0
                countdown.Wait();
            }
        }
    }
}
