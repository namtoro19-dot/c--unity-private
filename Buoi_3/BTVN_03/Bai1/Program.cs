using System;
using System.Collections.Generic;

namespace Bai_1
{
    internal class Program
    {
        public static void Main(string[] args)
        {
            int n = int.Parse(Console.ReadLine());

            List<string> inventory = new List<string>();
            Dictionary<string, int> itemCounts = new Dictionary<string, int>();

            // 1. Nhập n lượt nhặt và cập nhật đồng thời List & Dictionary
            for (int i = 0; i < n; i++)
            {
                string item = Console.ReadLine();
                inventory.Add(item);

                if (itemCounts.ContainsKey(item))
                {
                    itemCounts[item]++;
                }
                else
                {
                    itemCounts[item] = 1;
                }
            }

            // 2. Nhập mã tra cứu và mã cần bỏ
            string searchItem = Console.ReadLine();
            string removeItem = Console.ReadLine();

            // 3. Tra cứu bằng TryGetValue trước khi bỏ
            itemCounts.TryGetValue(searchItem, out int searchCount);

            Console.WriteLine($"Da nhat: {n}");
            Console.WriteLine($"So luong tra cuu: {searchCount}");

            // 4. Xóa lần xuất hiện đầu tiên trong List và cập nhật Dictionary
            bool isRemoved = inventory.Remove(removeItem);
            if (isRemoved)
            {
                itemCounts[removeItem]--;
                if (itemCounts[removeItem] == 0)
                {
                    itemCounts.Remove(removeItem);
                }
            }
            else
            {
                Console.WriteLine("Khong co vat pham");
            }

            // 5. In các vật phẩm còn lại
            if (inventory.Count == 0)
            {
                Console.WriteLine("Con lai: (rong)");
            }
            else
            {
                Console.Write("Con lai: ");
                for (int i = 0; i < inventory.Count; i++)
                {
                    Console.Write(inventory[i]);
                    if (i < inventory.Count - 1)
                    {
                        Console.Write(" ");
                    }
                }
                Console.WriteLine();
            }
        }
    }
}