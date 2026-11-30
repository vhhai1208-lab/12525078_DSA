# Buổi 05: Sắp xếp – LeetCode 912 (Sort an Array)

- **Sinh viên thực hiện:** Nguyễn Trường Hải
- **MSV:** 10125116
- **Lớp:** 10125N.1
- **Đề bài:** [912. Sort an Array](https://leetcode.com/problems/sort-an-array/description/)

---

## 1. Xác định Input / Output và Ràng buộc

- **Input:** Một mảng số nguyên `nums` gồm $n$ phần tử ($1 \le n \le 50.000$, giá trị mỗi phần tử nằm trong khoảng $[-50.000, 50.000]$).
- **Output:** Mảng `nums` đã được sắp xếp theo thứ tự tăng dần.
- **Yêu cầu kỹ thuật:**
  - Không được sử dụng các hàm sắp xếp có sẵn của ngôn ngữ (như `Array.Sort()` trong C#).
  - Độ phức tạp thời gian phải đạt $O(n \log n)$.
  - Sử dụng ít bộ nhớ phụ nhất có thể.

---

## 2. Xác định giải thuật

Để đáp ứng đồng thời hai điều kiện là chạy nhanh trong $O(n \log n)$ và tiết kiệm bộ nhớ nhất có thể, giải thuật phù hợp nhất là **Heap Sort (Sắp xếp vun đống)**.

**Lý do lựa chọn:**
- **Về thời gian:** Heap Sort luôn giữ độ phức tạp là $O(n \log n)$ ở cả trường hợp tốt nhất, trung bình và xấu nhất. Nếu dùng Quick Sort thông thường, khi gặp mảng đã sắp xếp hoặc chứa nhiều phần tử trùng nhau, thuật toán có thể rơi vào trường hợp xấu nhất $O(n^2)$ và bị quá thời gian chạy (TLE).
- **Về bộ nhớ:** Heap Sort sắp xếp trực tiếp ngay trên mảng đầu vào (in-place) nên độ phức tạp không gian chỉ tốn $O(1)$, tối ưu hơn Merge Sort (tốn thêm $O(n)$ bộ nhớ cho mảng tạm).

**Ý tưởng chính của thuật toán (diễn giải tự nhiên):**
Ta coi mảng `nums` như một cây nhị phân hoàn chỉnh, trong đó nút tại vị trí `i` có con trái ở vị trí `2*i + 1` và con phải ở vị trí `2*i + 2`. Quá trình sắp xếp gồm 2 giai đoạn:
1. **Xây dựng đống cực đại (Max-Heap):** Hiệu chỉnh các nút từ dưới lên trên sao cho giá trị của mọi nút cha luôn lớn hơn hoặc bằng các nút con của nó. Sau bước này, phần tử lớn nhất mảng sẽ nằm ở vị trí đầu tiên (`nums[0]`).
2. **Đưa từng phần tử lớn nhất về cuối mảng:** Hoán đổi phần tử đầu mảng (`nums[0]`) với phần tử cuối cùng của vùng chưa sắp xếp, thu hẹp kích thước vùng xét đi 1 đơn vị, rồi gọi lại thao tác vun đống (`Heapify`) tại gốc để tìm phần tử lớn nhất tiếp theo. Lặp lại cho đến khi mảng được sắp xếp hoàn chỉnh.

---

## 3. Mã giả (Pseudocode)

```text
HÀM Heapify(nums, n, i):
    largest ← i
    left ← 2 * i + 1
    right ← 2 * i + 2

    NẾU left < n VÀ nums[left] > nums[largest] THÌ
        largest ← left
    HẾT NẾU

    NẾU right < n VÀ nums[right] > nums[largest] THÌ
        largest ← right
    HẾT NẾU

    NẾU largest ≠ i THÌ
        Hoán đổi(nums[i], nums[largest])
        Heapify(nums, n, largest)
    HẾT NẾU
HẾT HÀM

HÀM SortArray(nums):
    n ← độ dài của nums

    // Giai đoạn 1: Xây dựng Max-Heap
    LẶP i TỪ (n / 2 - 1) GIẢM VỀ 0:
        Heapify(nums, n, i)
    HẾT LẶP

    // Giai đoạn 2: Trích xuất từng phần tử lớn nhất về cuối
    LẶP i TỪ (n - 1) GIẢM VỀ 1:
        Hoán đổi(nums[0], nums[i])
        Heapify(nums, i, 0)
    HẾT LẶP

    TRẢ VỀ nums
HẾT HÀM
```

---

## 4. Demo chạy từng bước với mảng 5 phần tử

Xét mảng đầu vào gồm 5 phần tử: **`nums = [4, 10, 3, 5, 1]`** ($n = 5$, chỉ số từ `0` đến `4`).

### Giai đoạn 1: Xây dựng Max-Heap
Vị trí nút không phải lá cuối cùng là `n / 2 - 1 = 5 / 2 - 1 = 1`. Ta duyệt `i` từ `1` về `0`:

- **Tại `i = 1` (`nums[1] = 10`):**
  - Con trái là `nums[3] = 5`, con phải là `nums[4] = 1`.
  - Vì `10` đã lớn hơn cả `5` và `1` nên không cần đổi chỗ.
  - Mảng giữ nguyên: `[4, 10, 3, 5, 1]`.

- **Tại `i = 0` (`nums[0] = 4`):**
  - Con trái là `nums[1] = 10`, con phải là `nums[2] = 3`.
  - Giá trị lớn nhất là `10` (ở vị trí `1`) $\rightarrow$ Hoán đổi `nums[0]` và `nums[1]`: `[10, 4, 3, 5, 1]`.
  - Tiếp tục kiểm tra nhánh vừa bị thay đổi tại vị trí `1` (giá trị `4`): con trái là `nums[3] = 5`, con phải là `nums[4] = 1`. Vì `5 > 4` nên hoán đổi `nums[1]` và `nums[3]`: `[10, 5, 3, 4, 1]`.

$\Rightarrow$ **Kết thúc Giai đoạn 1, ta thu được Max-Heap:** `[10, 5, 3, 4, 1]`.

### Giai đoạn 2: Hoán đổi đỉnh Heap về cuối và vun đống lại

- **Bước 1 (`i = 4`):**
  - Hoán đổi `nums[0]` (`10`) với `nums[4]` (`1`) $\rightarrow$ `[1, 5, 3, 4, | 10]` (số `10` đã nằm đúng vị trí cuối).
  - Vun đống lại 4 phần tử đầu `[1, 5, 3, 4]`:
    - `1` nhỏ hơn con trái `5` $\rightarrow$ đổi chỗ `1` và `5` $\rightarrow$ `[5, 1, 3, 4, | 10]`.
    - `1` tiếp tục nhỏ hơn con trái `4` $\rightarrow$ đổi chỗ `1` và `4` $\rightarrow$ `[5, 4, 3, 1, | 10]`.

- **Bước 2 (`i = 3`):**
  - Hoán đổi `nums[0]` (`5`) với `nums[3]` (`1`) $\rightarrow$ `[1, 4, 3, | 5, 10]`.
  - Vun đống lại 3 phần tử đầu `[1, 4, 3]`:
    - `1` nhỏ hơn con trái `4` $\rightarrow$ đổi chỗ `1` và `4` $\rightarrow$ `[4, 1, 3, | 5, 10]`.

- **Bước 3 (`i = 2`):**
  - Hoán đổi `nums[0]` (`4`) với `nums[2]` (`3`) $\rightarrow$ `[3, 1, | 4, 5, 10]`.
  - Vun đống lại 2 phần tử đầu `[3, 1]`: vì `3 > 1` nên giữ nguyên $\rightarrow$ `[3, 1, | 4, 5, 10]`.

- **Bước 4 (`i = 1`):**
  - Hoán đổi `nums[0]` (`3`) với `nums[1]` (`1`) $\rightarrow$ `[1, | 3, 4, 5, 10]`.
  - Chỉ còn 1 phần tử ở đầu nên kết thúc.

$\Rightarrow$ **Kết quả mảng sau khi sắp xếp:** **`[1, 3, 4, 5, 10]`**.

---

## 5. Mã nguồn chạy chương trình (C#)

```csharp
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
                // Hoán đổi phần tử đầu mảng với phần tử cuối vùng chưa sắp xếp
                int temp = nums[0];
                nums[0] = nums[i];
                nums[i] = temp;

                // Hiệu chỉnh lại đống cho phần mảng còn lại có kích thước i
                Heapify(nums, i, 0);
            }

            return nums;
        }

        // Hàm hiệu chỉnh đống tại nút gốc i với kích thước vùng xét là n
        private void Heapify(int[] nums, int n, int i)
        {
            int largest = i;       // Giả sử nút gốc i là lớn nhất
            int left = 2 * i + 1;  // Chỉ số con trái
            int right = 2 * i + 2; // Chỉ số con phải

            // So sánh với con trái
            if (left < n && nums[left] > nums[largest])
            {
                largest = left;
            }

            // So sánh với con phải
            if (right < n && nums[right] > nums[largest])
            {
                largest = right;
            }

            // Nếu nút lớn nhất không phải nút gốc i thì hoán đổi và vun đống tiếp xuống dưới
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
```