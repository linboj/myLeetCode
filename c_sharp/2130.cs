/**
 * Definition for singly-linked list.
 * public class ListNode {
 *     public int val;
 *     public ListNode next;
 *     public ListNode(int val=0, ListNode next=null) {
 *         this.val = val;
 *         this.next = next;
 *     }
 * }
 */
public class Solution
{
    public int PairSum(ListNode head)
    {
        List<int> list = new();

        var node = head;
        while (node != null)
        {
            list.Add(node.val);
            node = node.next;
        }

        int n = list.Count;
        int ans = 0;

        for (int i = 0; i <= n / 2 - 1; i++)
        {
            ans = Math.Max(ans, list[i] + list[n - 1 - i]);
        }

        return ans;
    }
}

public class Solution2
{
    public int PairSum(ListNode head)
    {
        ListNode firstPartReverse = null;
        ListNode cur = head;
        ListNode fast = head;

        while (fast != null && fast.next != null)
        {
            fast = fast.next.next;
            var temp = cur.next;
            cur.next = firstPartReverse;
            firstPartReverse = cur;
            cur = temp;
        }

        int ans = 0;
        while (cur != null)
        {
            ans = Math.Max(ans, firstPartReverse.val + cur.val);
            firstPartReverse = firstPartReverse.next;
            cur = cur.next;
        }

        return ans;
    }
}