public class Solution
{
    public int[] ResultArray(int[] nums)
    {
        List<int> arr1 = new([nums[0]]);
        List<int> arr2 = new([nums[1]]);

        for (int i = 2; i < nums.Length; i++)
        {
            if (arr1[^1] > arr2[^1])
                arr1.Add(nums[i]);
            else
                arr2.Add(nums[i]);
        }

        arr1.AddRange(arr2);

        return arr1.ToArray();
    }
}

public class Solution2
{
    public int[] ResultArray(int[] nums)
    {
        int n = nums.Length;
        int[] ans = new int[n];
        int l = 0, r = n - 1;
        ans[l] = nums[0];
        ans[r] = nums[1];

        for (int i = 2; i < n; i++)
        {
            if (ans[l] > ans[r])
                ans[++l] = nums[i];
            else
                ans[--r] = nums[i];
        }

        Array.Reverse(ans, r, n - r);
        return ans;
    }
}