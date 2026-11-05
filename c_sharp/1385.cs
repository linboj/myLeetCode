public class Solution
{
    public int FindTheDistanceValue(int[] arr1, int[] arr2, int d)
    {
        int n = arr2.Length;
        int ans = 0;
        Array.Sort(arr2);

        foreach (var num in arr1)
        {
            int idx = ClosestBinarySearch(arr2, num);
            if (Math.Abs(num - arr2[idx]) > d) ans++;
        }

        return ans;
    }

    private int ClosestBinarySearch(int[] arr, int num)
    {
        int l = 0, r = arr.Length - 1;

        while (l <= r)
        {
            int mid = (l + r) / 2;
            if (arr[mid] > num)
                r = mid - 1;
            else if (arr[mid] < num)
                l = mid + 1;
            else
                return mid;
        }

        if (r < 0) return l;
        if (l >= arr.Length) return r;

        return Math.Abs(num - arr[l]) > Math.Abs(num - arr[r]) ? r : l;
    }
}