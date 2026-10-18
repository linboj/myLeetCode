public class Solution
{
    public int MinSwaps(int[] nums)
    {
        int n = nums.Length;

        int[][] info = new int[n][];

        for (int i = 0; i < n; i++)
        {
            int cur = nums[i];
            int sum = 0;
            while (cur > 0)
            {
                sum += cur % 10;
                cur /= 10;
            }

            info[i] = new int[3];
            info[i][0] = i;
            info[i][1] = nums[i];
            info[i][2] = sum;
        }

        Array.Sort(info, (a, b) => a[2] == b[2] ? a[1].CompareTo(b[1]) : a[2].CompareTo(b[2]));
        bool[] visited = new bool[n];
        int cycles = 0;
        for (int i = 0; i < n; i++)
        {
            if (!visited[i])
            {
                cycles++;
                int j = i;
                while (!visited[j])
                {
                    visited[j] = true;
                    j = info[j][0];
                }
            }
        }

        return n - cycles;
    }
}