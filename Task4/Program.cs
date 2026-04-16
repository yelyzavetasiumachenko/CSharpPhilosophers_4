using System;
using System.Threading;

namespace Task4
{
    public class Table
    {
        private enum State { Thinking, Hungry, Eating }
        private readonly State[] states = new State[5];

        // Спеціальний об'єкт-замок для синхронізації монітора
        private readonly object _lock = new object();

        public Table()
        {
            for (int i = 0; i < states.Length; i++)
            {
                states[i] = State.Thinking;
            }
        }

        public void TakeForks(int id)
        {
            // Блокуємо доступ до монітора для інших потоків
            lock (_lock)
            {
                states[id] = State.Hungry; // Філософ зголоднів

                int leftNeighbor = (id + 4) % 5;
                int rightNeighbor = (id + 1) % 5;

                // Поки хоча б один сусід їсть, філософ чекає
                while (states[leftNeighbor] == State.Eating || states[rightNeighbor] == State.Eating)
                {
                    // Monitor.Wait звільняє _lock і присипляє потік, 
                    // поки інший потік не викличе Monitor.PulseAll()
                    Monitor.Wait(_lock);
                }

                // Якщо сусіди не їдять, змінюємо свій стан
                states[id] = State.Eating;
            }
        }

        public void PutForks(int id)
        {
            lock (_lock)
            {
                states[id] = State.Thinking; // Філософ поїв і знову думає

                // Будимо всіх філософів, які зараз в стані Monitor.Wait(),
                // щоб вони знову перевірили у циклі while, чи звільнилися сусіди
                Monitor.PulseAll(_lock);
            }
        }
    }

    public class Philosopher
    {
        private readonly Table table;
        private readonly CountdownEvent countdown;
        private readonly int id;

        public Philosopher(int id, Table table, CountdownEvent countdown)
        {
            this.id = id;
            this.table = table;
            this.countdown = countdown;

            new Thread(Run).Start();
        }

        private void Run()
        {
            try
            {
                for (int i = 0; i < 10; i++)
                {
                    Console.WriteLine($"Philosopher {id} is thinking {i + 1} times");

                    // Вся складна логіка прихована всередині столу
                    table.TakeForks(id);

                    Console.WriteLine($"Philosopher {id} is eating {i + 1} times");

                    table.PutForks(id);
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
