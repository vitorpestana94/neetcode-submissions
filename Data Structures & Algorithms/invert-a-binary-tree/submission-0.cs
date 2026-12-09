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
    public TreeNode InvertTree(TreeNode root)
    {
        InvertNode(root);

        return root;
    }

    private void InvertNode(TreeNode node)
    {
        if (node == null) return;

        (node.right, node.left) = (node.left, node.right);

        InvertNode(node.left);
        InvertNode(node.right);
    }
}
