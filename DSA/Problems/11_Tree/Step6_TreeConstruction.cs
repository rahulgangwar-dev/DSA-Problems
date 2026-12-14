using System;
using System.Collections.Generic;
using System.Linq;

namespace DSA.Problems.Tree
{
    public class Step6_TreeConstruction
    {
        public int CountNodes(TreeNode root)
        {
            if (root == null) return 0;

            int lHeight = leftHeight(root);
            int rHeight = rightHeight(root);

            if (lHeight == rHeight) return (1 << lHeight) - 1;
            else
                return CountNodes(root.left) + CountNodes(root.right) + 1;
        }

        public int leftHeight(TreeNode node)
        {
            int i = 0;
            while (node != null)
            {
                i++;
                node = node.left;
            }
            return i;
        }

        public int rightHeight(TreeNode node)
        {
            int i = 0;
            while (node != null)
            {
                i++;
                node = node.right;
            }
            return i;
        }

        public TreeNode BuildTree(int[] inorder, int[] postorder)
        {
            int idx = postorder.Length - 1;
            TreeNode node = Build(inorder, postorder, 0, inorder.Length - 1, ref idx);
            return node;
        }

        public TreeNode Build(int[] inorder, int[] postorder, int start, int last, ref int idx)
        {
            if (start > last) return null;
            int rootVal = postorder[idx];
            int i = start;
            for (; i < last + 1; i++) if (rootVal == inorder[i]) break;
            TreeNode node = new TreeNode(rootVal);
            idx--;
            node.right = Build(inorder, postorder, i + 1, last, ref idx);
            node.left = Build(inorder, postorder, start, i - 1, ref idx);
            return node;
        }

        public string serialize(TreeNode root)
        {
            if (root == null) return "";

            string s = "";
            Queue<TreeNode> temp = new Queue<TreeNode>();
            temp.Enqueue(root);

            while (temp.Count > 0)
            {
                TreeNode pop = temp.Dequeue();
                if (pop == null) s += "#,";
                else
                {
                    s += pop.val + ",";

                    temp.Enqueue(pop.left);
                    temp.Enqueue(pop.right);
                }
            }
            return s;
        }

        public TreeNode deserialize(string data)
        {
            if (string.IsNullOrEmpty(data)) return null;

            string[] arr = data.Split(',');
            Queue<string> nodes = new Queue<string>();

            foreach (string item in arr)
                if (!string.IsNullOrEmpty(item))
                    nodes.Enqueue(item);

            TreeNode root = new TreeNode(int.Parse(nodes.Dequeue()));
            Queue<TreeNode> q = new Queue<TreeNode>();
            q.Enqueue(root);

            while (q.Count > 0)
            {
                TreeNode currNode = q.Dequeue();

                string leftVal = nodes.Dequeue();
                if (leftVal != "#")
                {
                    currNode.left = new TreeNode(int.Parse(leftVal));
                    q.Enqueue(currNode.left);
                }

                string rightVal = nodes.Dequeue();
                if (rightVal != "#")
                {
                    currNode.right = new TreeNode(int.Parse(rightVal));
                    q.Enqueue(currNode.right);
                }
            }
            return root;
        }

        public IList<int> InorderTraversal(TreeNode root)
        {
            List<int> lst = new List<int>();
            TreeNode curr = root;

            while (curr != null)
            {
                if (curr.left == null)
                {
                    lst.Add(curr.val);
                    curr = curr.right;
                }
                else
                {
                    TreeNode prev = curr.left;
                    while (prev.right != null && prev.right != curr)
                        prev = prev.right;

                    if (prev.right == null)
                    {
                        prev.right = curr;
                        curr = curr.left;
                    }

                    else
                    {
                        prev.right = null; // Thread ko todho
                        lst.Add(curr.val); // Node ko print karo
                        curr = curr.right; // Right side jao
                    }
                }
            }
            return lst;
        }

        public class FlattenSolution
        {
            private TreeNode previous = null;

            public void Flatten(TreeNode root)
            {
                if (root == null)
                    return;

                Flatten(root.right);
                Flatten(root.left);

                root.right = previous;
                root.left = null;

                previous = root;
            }
        }
    }
}
