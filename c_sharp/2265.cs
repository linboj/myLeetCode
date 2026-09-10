/**
 * Definition for a binary tree node.
 * public class TreeNode {
 *     public int val;
 *     public TreeNode left;
 *     public TreeNode right;
 *     public TreeNode(int val=0, TreeNode left=null, TreeNode right=null) {
 *         this.val = val;
 *         this.left = left;
 *         this.right = right;
 *     }
 * }
 */
public class Solution
{
    public int AverageOfSubtree(TreeNode root)
    {
        int ans = 0;

        DFS(root, ref ans);

        return ans;
    }

    private (int cnt, int sum) DFS(TreeNode node, ref int ans)
    {
        if (node == null) return (0, 0);

        var leftInfo = DFS(node.left, ref ans);
        var rightInfo = DFS(node.right, ref ans);

        int sum = leftInfo.sum + rightInfo.sum + node.val;
        int cnt = leftInfo.cnt + rightInfo.cnt + 1;

        int average = sum / cnt;

        if (average == node.val) ans++;

        return (cnt, sum);
    }
}