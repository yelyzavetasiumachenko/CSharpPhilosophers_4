using System;
using System.Threading;

namespace Task2
{
    public class Table
    {
        private readonly SemaphoreSlim[] forks = new SemaphoreSlim[5];
        private readonly SemaphoreSlim waiter;

        // Конструктор приймає кількість дозволів для офіціанта
        public Table(int concurrentEatersAllowed)
        {
            for (int i = 0; i < forks.Length; i++)
            {
                forks[i] = new SemaphoreSlim(1, 1);
            }
            // Ініціалізуємо офіціанта із заданою кількістю дозволів
            waiter = new SemaphoreSlim(concurrentEatersAllowed, concurrentEatersAllowed);
        }

        public void AskWaiter()
        {
            waiter.Wait();
        }

        public void LeaveWaiter()
        {
            waiter.Release();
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
        private readonly int leftFork, rightFork;
        private readonly int id;

        public Philosopher(int id, Table table, CountdownEvent countdown)
        {
            this.id = id;
            this.table = table;
            this.countdown = countdown;

            this.rightFork = id;
            this.leftFork = (id + 1) % 5;

            // Запускаємо потік
            new Thread(Run).Start();
        }

        private void Run()
        {
            try
            {
                for (int i = 0; i < 10; i++)
                {
                    Console.WriteLine($"Philosopher {id} is thinking {i + 1} times");

                    // Просимо дозвіл у офіціанта
                    table.AskWaiter();

                    // Отримавши дозвіл, безпечно беремо виделки
                    table.GetFork(rightFork);
                    table.GetFork(leftFork);

                    Console.WriteLine($"Philosopher {id} is eating {i + 1} times");

                    // Кладемо виделки назад
                    table.PutFork(leftFork);
                    table.PutFork(rightFork);

                    // Обов'язково повертаємо дозвіл офіціанту
                    table.LeaveWaiter();
                }
            }
            finally
            {
                countdown.Signal(); // Зменшуємо лічильник після завершення
            }
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            // ВАРІАНТ 1: Одночасно можуть пообідати лише двоє
            Table table = new Table(2);

            // ВАРІАНТ 2: Заборона 5-му брати виделки, коли 4 вже їх тримають
            // Table table = new Table(4);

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
