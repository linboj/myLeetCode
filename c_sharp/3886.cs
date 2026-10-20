public class Solution
{
    public int SortableIntegers(int[] nums)
    {
        int n = nums.Length;

        List<int> fac = new();

        for (int i = 1; i * i <= n; i++)
        {
            if (n % i == 0)
            {
                fac.Add(i);
                int k = n / i;
                if (k != i)
                    fac.Add(k);
            }
        }

        int[] target = (int[])nums.Clone();
        Array.Sort(target);

        int ans = 0;
        foreach (var d in fac)
        {
            bool allGood = true;
            for (int l = 0; l < n; l += d)
            {
                int[] sub1 = new int[d];
                int[] sub2 = new int[d];
                Array.Copy(nums, l, sub1, 0, d);
                Array.Copy(target, l, sub2, 0, d);

                if (!Check(sub1, sub2))
                {
                    allGood = false;
                    break;
                }
            }
            if (allGood)
                ans += d;
        }

        return ans;
    }

    private bool Check(int[] nums1, int[] nums2)
    {
        int l = nums1.Length;

        for (int i = 0; i < l - 1; i++)
        {
            if (nums1[i] > nums1[i + 1])
            {
                int[] rotated = new int[l];
                Array.Copy(nums1, i + 1, rotated, 0, l - i - 1);
                Array.Copy(nums1, 0, rotated, l - i - 1, i + 1);
                return rotated.SequenceEqual(nums2);
            }
        }

        return nums1.SequenceEqual(nums2);
    }
}

public class Solution2
{
    public int SortableIntegers(int[] nums)
    {
        int n = nums.Length;

        List<int> fac = new();

        for (int i = 1; i * i <= n; i++)
        {
            if (n % i == 0)
            {
                fac.Add(i);
                int k = n / i;
                if (k != i)
                    fac.Add(k);
            }
        }

        int[] target = (int[])nums.Clone();
        Array.Sort(target);

        int ans = 0;
        foreach (var d in fac)
        {
            bool allGood = true;
            int prevMax = -1;
            for (int l = 0; l < n; l += d)
            {
                int[] arr = CheckCyclic(l, l + d - 1, nums);

                if (arr[2] == 0 || arr[0] < prevMax)
                {
                    allGood = false;
                    break;
                }

                prevMax = arr[1];
            }
            if (allGood) ans += d;
        }

        return ans;
    }

    private int[] CheckCyclic(int start, int end, int[] nums)
    {
        int[] arr = new int[3];
        arr[0] = nums[start];
        arr[1] = nums[start];

        int n = end - start + 1;
        int falseCnt = 0;

        for (int i = start; i <= end; i++)
        {
            if ((i < end && nums[i] > nums[i + 1]) || (i == end && nums[end] > nums[start]))
                falseCnt++;

            arr[0] = Math.Min(arr[0], nums[i]);
            arr[1] = Math.Max(arr[1], nums[i]);
        }

        if (falseCnt < 2)
            arr[2] = 1;

        return arr;
    }

}