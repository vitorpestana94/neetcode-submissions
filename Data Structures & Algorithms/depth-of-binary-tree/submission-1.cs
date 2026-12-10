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

public class Solution {
    public int MaxDepth(TreeNode root)
    {
        int maxDepth = 0;

        CalculateDepth(root, ref maxDepth, 0);

        return maxDepth;
    }

    private void CalculateDepth(TreeNode node, ref int maxDepth, int currentDepth)
    {
        if(node == null) return;

        currentDepth++;

        if(currentDepth >  maxDepth) 
            maxDepth = currentDepth;

        CalculateDepth(node.left, ref maxDepth, currentDepth);
        CalculateDepth(node.right, ref maxDepth, currentDepth);
    }
}
