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
   public bool IsSubtree(TreeNode root, TreeNode subRoot)
 {
     bool isSubTree = false;

     CheckTree(root, subRoot, ref isSubTree);

     return isSubTree;
 }

 private void CheckTree(TreeNode? node, TreeNode? subRoot, ref bool isSubTree)
 {
     if (node == null || subRoot == null) return;

     if (node.val == subRoot.val)
     {
         bool sub = IsSameTree(node, subRoot);

         isSubTree = isSubTree || sub;
     }

     CheckTree(node?.left, subRoot, ref isSubTree);
     CheckTree(node?.right, subRoot, ref isSubTree);
 }

 public bool IsSameTree(TreeNode p, TreeNode q)
 {
     if (q == null && p == null) return true;
     if (p == null || q == null) return false;

     if (p?.val != q?.val) return false;

     return IsSameTree(p.left, q.left)
     && IsSameTree(p.right, q.right);
 }
}
