using System;
using System.Collections.Generic;

namespace Bai_2
{
    internal class Program
    {
        public static void Main(string[] args)
        {
            int n = int.Parse(Console.ReadLine());

            Queue<string> waitingQueue = new Queue<string>();
            Stack<string> historyStack = new Stack<string>();

            // 1. Đưa n người vào hàng chờ
            for (int i = 0; i < n; i++)
            {
                string name = Console.ReadLine();
                waitingQueue.Enqueue(name);
            }

            // 2. Phục vụ lần lượt cho đến khi hết hàng chờ
            while (waitingQueue.Count > 0)
            {
                string currentPerson = waitingQueue.Dequeue();
                Console.WriteLine($"Phuc vu: {currentPerson}");
                historyStack.Push(currentPerson);
            }

            // 3. Kiểm tra người phục vụ gần nhất trong Stack
            if (historyStack.Count > 0)
            {
                Console.WriteLine($"Gan nhat: {historyStack.Peek()}");
            }
            else
            {
                Console.WriteLine("Chua phuc vu ai");
            }
        }
    }
}