namespace Theory
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Ví dụ đầu vào
            List<int> nums1 = new List<int> { 1, 3, 5, 7 };
            List<int> nums2 = new List<int> { 2, 4, 6 };

            int m = nums1.Count;
            int n = nums2.Count;

            // Gộp 2 danh sách
            List<int> gop = HopNhatCacDSDaSapXep(nums1, nums2, m, n);

            // Xuất kết quả
            Console.WriteLine("Danh sách sau khi gop:");
            foreach (int num in gop)
                Console.Write(num + " ");
        }

        static List<int> HopNhatCacDSDaSapXep(List<int> nums1, List<int> nums2, int m, int n)
        {
            List<int> kq = new List<int>();
            int i = 0, j = 0;

            // So sánh từng phần tử
            while (i < m && j < n)
            {
                if (nums1[i] < nums2[j])
                {
                    kq.Add(nums1[i]);
                    i++;
                }
                else
                {
                    kq.Add(nums2[j]);
                    j++;
                }
            }

            // Thêm các phần tử còn lại
            while (i < m)
            {
                kq.Add(nums1[i]);
                i++;
            }

            while (j < n)
            {
                kq.Add(nums2[j]);
                j++;
            }

            return kq;
        }
    }
}
