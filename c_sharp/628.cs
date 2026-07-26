public class Solution
{
    public int MaximumProduct(int[] nums)
    {
        int z = int.MinValue, y = z, x = z;
        int a = int.MaxValue, b = a;

        foreach (var num in nums)
        {
            int pz = z, py = y, pa = a;

            z = Math.Max(pz, num);
            y = Math.Max(py, Math.Min(pz, num));
            x = Math.Max(x, Math.Min(py, num));

            a = Math.Min(pa, num);
            b = Math.Min(b, Math.Max(pa, num));
        }

        return Math.Max(z * y * x, z * a * b);
    }
}