namespace Theory
{
    internal class Program
    {
        static void Gop(int[] nums1, int m, int[] nums2, int n)
        {
            int i = m - 1, j = n - 1, k = m + n - 1;

            while (i >= 0 && j >= 0)
            {
                if (nums1[i] > nums2[j])
                    nums1[k--] = nums1[i--];
                else
                    nums1[k--] = nums2[j--];
            }

            while (j >= 0)
                nums1[k--] = nums2[j--];
        }

        static void Main(string[] args)
        {
            int[] nums1 = { 1, 3, 5, 0, 0, 0 };
            int[] nums2 = { 2, 4, 6 };
            int m = 3, n = 3;

            Gop(nums1, m, nums2, n);

            Console.Write("Ket qua: ");
            for (int i = 0; i < m + n; i++)
            {
                Console.Write(nums1[i]);
                if (i < m + n - 1)
                    Console.Write(" "); 
            }
            Console.WriteLine();
        }
    }
}
