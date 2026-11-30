using System;

namespace Buoi05_SapXep
{
    public class Solution
    {
        public int[] SortArray(int[] nums)
        {
            int n = nums.Length;

            // Giai đoạn 1: Xây dựng Max-Heap từ các nút không phải lá lên tới gốc
            for (int i = n / 2 - 1; i >= 0; i--)
            {
                Heapify(nums, n, i);
            }

            // Giai đoạn 2: Lần lượt đưa phần tử lớn nhất ở đỉnh về cuối mảng
            for (int i = n - 1; i > 0; i--)
            {
                int temp = nums[0];
                nums[0] = nums[i];
                nums[i] = temp;

                Heapify(nums, i, 0);
            }

            return nums;
        }

        private void Heapify(int[] nums, int n, int i)
        {
            int largest = i;
            int left = 2 * i + 1;
            int right = 2 * i + 2;

            if (left < n && nums[left] > nums[largest])
            {
                largest = left;
            }

            if (right < n && nums[right] > nums[largest])
            {
                largest = right;
            }

            if (largest != i)
            {
                int swap = nums[i];
                nums[i] = nums[largest];
                nums[largest] = swap;

                Heapify(nums, n, largest);
            }
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Solution solver = new Solution();

            int[] demoArray = { 4, 10, 3, 5, 1 };
            Console.WriteLine("Mảng ban đầu: " + string.Join(", ", demoArray));

            int[] sortedArray = solver.SortArray(demoArray);
            Console.WriteLine("Mảng sau khi sắp xếp: " + string.Join(", ", sortedArray));
        }
    }
}