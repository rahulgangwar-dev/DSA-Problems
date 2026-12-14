using System;
using System.Collections.Generic;
using System.Linq;

namespace DSA.Problems.Tree
{
    // STEP 6 (Part B): Binary Search Tree operations
    //   - Search, Ceil, Floor
    //   - Delete node
    //   - Two-sum in BST
    //   - Recover BST
    public class Step6_BST
    {
        public TreeNode SearchBST(TreeNode root, int val)
        {

            while (root != null)
            {
                if (root.val == val) return root;
                else if (val < root.val) root = root.left;
                else root = root.right;

            }
            return null;
        }

        public int CeilinaBinarySearchTree(TreeNode? tree, int key)
        {
            int ceil = -1;

            while (tree != null)
            {
                if (tree.val == key) return tree.val;

                if (tree.val < key) tree = tree.right;
                else
                {
                    ceil = tree.val;
                    tree = tree.left;
                }
            }
            return ceil;
        }

        public int findMaxFork(TreeNode? root, int k)
        {
            // code here
            int ans = -1;
            while (root != null)
            {
                if (root.val == k) return root.val;
                if (root.val > k) root = root.left;
                else
                {
                    ans = root.val;
                    root = root.right;
                }
            }
            return ans;
        }

        public TreeNode? DeleteNode(TreeNode? root, int key)
        {
            if (root == null) return null;

            if (root.val == key)
            {
                return DeleteHelper(root);
            }

            TreeNode? curr = root;
            while (curr != null)
            {
                if (curr.val > key)
                {
                    if (curr.left != null && curr.left.val == key)
                    {
                        curr.left = DeleteHelper(curr.left);
                        break;
                    }
                    else
                        curr = curr.left;
                }
                else
                {
                    if (curr.right != null && curr.right.val == key)
                    {
                        curr.right = DeleteHelper(curr.right);
                        break;
                    }
                    else curr = curr.right;
                }
            }
            return root;
        }

        private TreeNode? DeleteHelper(TreeNode node)
        {
            if (node.left == null)
                return node.right;
            else if (node.right == null)
                return node.left;

            TreeNode lastright = FindLastRight(node.left);
            lastright.right = node.right;
            return node.left;
        }

        private TreeNode FindLastRight(TreeNode node)
        {
            if (node.right == null) return node;
            return FindLastRight(node.right);
        }

        public bool FindTarget(TreeNode? root, int k)
        {
            Dictionary<int, int> dic = new Dictionary<int, int>();
            CollectValues(root, dic);
            foreach (var item in dic)
            {
                int needed = k - item.Key;
                if (dic.ContainsKey(needed) && needed != item.Key)
                {
                    return true;
                }
            }
            return false;
        }

        private void CollectValues(TreeNode? node, Dictionary<int, int> dic)
        {
            if (node == null) return;
            if (!dic.ContainsKey(node.val)) dic[node.val] = node.val;
            CollectValues(node.left, dic);
            CollectValues(node.right, dic);
        }

        // Recover BST (two nodes swapped)
        private TreeNode? prev = null;
        private TreeNode? first = null;
        private TreeNode? middle = null;
        private TreeNode? last = null;

        public void RecoverTree(TreeNode? root)
        {
            prev = null;
            first = null;
            middle = null;
            last = null;

            RecoverInorder(root);

            if (first != null && last != null)
            {
                int temp = first.val;
                first.val = last.val;
                last.val = temp;
            }
            else if (first != null && middle != null)
            {
                int temp = first.val;
                first.val = middle.val;
                middle.val = temp;
            }
        }

        private void RecoverInorder(TreeNode? node)
        {
            if (node == null) return;

            RecoverInorder(node.left);
            if (prev != null && prev.val > node.val)
            {
                if (first == null)
                {
                    first = prev;
                    middle = node;
                }
                else last = node;
            }
            prev = node;

            RecoverInorder(node.right);
        }
    }
}
