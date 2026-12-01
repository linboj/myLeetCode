public class Cashier
{
    private int cur = 0;
    private double discount;
    private int n;
    private Dictionary<int, int> id2Price = new();

    public Cashier(int n, int discount, int[] products, int[] prices)
    {
        this.n = n;
        this.discount = (double)(100 - discount) / 100;
        int m = products.Length;
        for (int i = 0; i < m; i++)
        {
            id2Price.Add(products[i], prices[i]);
        }
    }

    public double GetBill(int[] product, int[] amount)
    {
        cur++;
        double sum = 0d;
        int m = product.Length;
        for (int i = 0; i < m; i++)
        {
            int p = id2Price[product[i]];
            sum += (double)p * amount[i];
        }

        if (cur % n == 0)
            sum *= discount;

        return sum;
    }
}

/**
 * Your Cashier object will be instantiated and called as such:
 * Cashier obj = new Cashier(n, discount, products, prices);
 * double param_1 = obj.GetBill(product,amount);
 */