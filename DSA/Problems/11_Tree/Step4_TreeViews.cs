using System;
using System.Collections.Generic;
using System.Linq;

namespace DSA.Problems.Tree
{
    // STEP 4: Tree views (top, bottom, left, right), symmetric, path, width, sum property
    public class Step4_TreeViews
    {
        public IList<int> TopView(TreeNode root)
        {
            List<int> ints = new List<int>();
            Dictionary<int, int> dic = new Dictionary<int, int>();
            Queue<(int col, TreeNode node)> q = new Queue<(int col, TreeNode node)>();

            if (root != null) q.Enqueue((0, root));
            while (q.Count > 0)
            {
                var pop = q.Dequeue();
                int col = pop.col;
                TreeNode currNode = pop.node;

                if (!dic.ContainsKey(col)) dic[col] = currNode.val;

                if (currNode.left != null) q.Enqueue((col - 1, currNode.left));
                if (currNode.right != null) q.Enqueue((col + 1, currNode.right));
            }

            foreach (var key in dic.Keys.OrderBy(r => r))
            {
                ints.Add(dic[key]);
            }

            return ints;
        }
        public IList<int> BottomView(TreeNode root)
        {
            List<int> ints = new List<int>();
            Dictionary<int, int> dic = new Dictionary<int, int>();
            Queue<(int col, TreeNode node)> q = new Queue<(int col, TreeNode node)>();

            if (root != null) q.Enqueue((0, root));
            while (q.Count > 0)
            {
                var pop = q.Dequeue();
                int col = pop.col;
                TreeNode currNode = pop.node;

                dic[col] = currNode.val;

                if (currNode.left != null) q.Enqueue((col - 1, currNode.left));
                if (currNode.right != null) q.Enqueue((col + 1, currNode.right));
            }

            foreach (var key in dic.Keys.OrderBy(r => r))
            {
                ints.Add(dic[key]);
            }

            return ints;
        }

        public IList<int> RightSideView(TreeNode root)
        {

            Dictionary<int, int> dic = new Dictionary<int, int>();
            Queue<(int row, TreeNode node)> q = new Queue<(int row, TreeNode node)>();

            if (root != null) q.Enqueue((0, root));

            while (q.Count > 0)
            {
                var pop = q.Dequeue();
                int row = pop.row;
                TreeNode currNode = pop.node;

                dic[row] = currNode.val;
                if (currNode.left != null) q.Enqueue((row + 1, currNode.left));
                if (currNode.right != null) q.Enqueue((row + 1, currNode.right));

            }

            List<int> lst = new List<int>();
            foreach (var d in dic.OrderBy(r => r.Key))
            {
                lst.Add(d.Value);
            }
            return lst;
        }

        public IList<int> RightSideViewOpt(TreeNode root)
        {
            List<int> lst = new List<int>();
            Queue<TreeNode> q = new Queue<TreeNode>();

            if (root != null) q.Enqueue(root);

            while (q.Count > 0)
            {
                int currLevel = q.Count;
                for (int i = 0; i < currLevel; i++)
                {
                    var currNode = q.Dequeue();
                    if (i == currLevel - 1) lst.Add(currNode.val);

                    if (currNode.left != null) q.Enqueue(currNode.left);
                    if (currNode.right != null) q.Enqueue(currNode.right);
                }

            }
            return lst;
        }

        public IList<int> LeftSideView(TreeNode root)
        {

            Dictionary<int, int> dic = new Dictionary<int, int>();
            Queue<(int row, TreeNode node)> q = new Queue<(int row, TreeNode node)>();

            if (root != null) q.Enqueue((0, root));

            while (q.Count > 0)
            {
                var pop = q.Dequeue();
                int row = pop.row;
                TreeNode currNode = pop.node;

                if (!dic.ContainsKey(row))
                {
                    dic[row] = currNode.val;
                }
                if (currNode.left != null) q.Enqueue((row + 1, currNode.left));
                if (currNode.right != null) q.Enqueue((row + 1, currNode.right));

            }

            List<int> lst = new List<int>();
            foreach (var d in dic.OrderBy(r => r.Key))
            {
                lst.Add(d.Value);
            }
            return lst;
        }

        public IList<int> LeftSideViewOpt(TreeNode root)
        {
            List<int> lst = new List<int>();
            Queue<TreeNode> q = new Queue<TreeNode>();

            if (root != null) q.Enqueue(root);

            while (q.Count > 0)
            {
                int currLevel = q.Count;
                for (int i = 0; i < currLevel; i++)
                {
                    var currNode = q.Dequeue();

                    if (i == 0)
                        lst.Add(currNode.val);

                    if (currNode.left != null) q.Enqueue(currNode.left);
                    if (currNode.right != null) q.Enqueue(currNode.right);
                }
            }
            return lst;
        }

        public bool IsSymmetric(TreeNode root)
        {
            if (root == null) return false;

            Queue<TreeNode> q1 = new Queue<TreeNode>();
            Queue<TreeNode> q2 = new Queue<TreeNode>();

            q1.Enqueue(root);
            q2.Enqueue(root);
            while (q1.Count > 0 && q2.Count > 0)
            {
                TreeNode currQ1 = q1.Dequeue();
                TreeNode currQ2 = q2.Dequeue();
                if (currQ1.val != currQ2.val) return false;
                if ((currQ1.left == null && currQ2.right != null) ||
                (currQ1.left != null && currQ2.right == null) ||
                (currQ1.right == null && currQ2.left != null) ||
                (currQ1.right != null && currQ2.left == null)) return false;

                if (currQ1.left != null) q1.Enqueue(currQ1.left);
                if (currQ1.right != null) q1.Enqueue(currQ1.right);
                if (currQ2.right != null) q2.Enqueue(currQ2.right);
                if (currQ2.left != null) q2.Enqueue(currQ2.left);
            }

            if (q1.Count > 0 || q2.Count > 0) return false;
            return true;
        }

        public bool IsSymmetricOpt(TreeNode root)
        {
            if (root == null) return false;

            return IsMirror(root.left, root.right);
        }

        private bool IsMirror(TreeNode leftNode, TreeNode rightNode)
        {
            if (leftNode == null && rightNode == null) return true;
            if (leftNode == null || rightNode == null) return false;
            if (leftNode.val != rightNode.val) return false;

            return IsMirror(leftNode.left, rightNode.right) && IsMirror(leftNode.right, rightNode.left);
        }

        public IList<int> RootToNodePath(TreeNode root, int target)
        {
            List<int> path = new List<int>();
            FindPath(root, target, path);
            return path;
        }

        private bool FindPath(TreeNode? node, int target, List<int> path)
        {
            if (node == null) return false;

            path.Add(node.val);

            if (node.val == target) return true;

            if (FindPath(node.left, target, path) || FindPath(node.right, target, path))
            {
                return true;
            }

            path.RemoveAt(path.Count - 1);
            return false;
        }

        public int WidthOfBinaryTree(TreeNode root)
        {

            if (root == null) return 0;
            int maxWidth = 0;

            Queue<(TreeNode node, long index)> q = new Queue<(TreeNode node, long index)>();
            q.Enqueue((root, 0));

            while (q.Count > 0)
            {
                int levelSize = q.Count;
                long firstIndex = q.Peek().index;
                long lastIndex = firstIndex;

                for (int i = 0; i < levelSize; i++)
                {
                    var curr = q.Dequeue();
                    TreeNode node = curr.node;
                    long index = curr.index;
                    lastIndex = index;

                    if (node.left != null) q.Enqueue((node.left, 2 * index + 1));
                    if (node.right != null) q.Enqueue((node.right, 2 * index + 2));
                }

                int currWidth = (int)(lastIndex - firstIndex + 1);
                maxWidth = Math.Max(maxWidth, currWidth);
            }
            return maxWidth;
        }

        public bool isSumProperty(TreeNode root)
        {

            if (root == null) return true;

            if (root.left == null && root.right == null) return true;
            if (root.left == null || root.right == null) return false;
            if (root.val != root.left.val + root.right.val) return false;

            return isSumProperty(root.left) && isSumProperty(root.right);
        }

        public void ConvertToChildrenSumProperty(TreeNode node)
        {
            if (node == null) return;
            if (node.left == null && node.right == null) return;

            int leftVal = node.left != null ? node.left.val : 0;
            int rightVal = node.right != null ? node.right.val : 0;
            int childSum = leftVal + rightVal;

            if (childSum >= node.val) node.val = childSum;
            else
            {
                if (node.left != null) node.left.val = node.val;
                if (node.right != null) node.right.val = node.val;
            }

            ConvertToChildrenSumProperty(node.left);
            ConvertToChildrenSumProperty(node.right);

            int finalLeftVal = node.left != null ? node.left.val : 0;
            int finalRightVal = node.right != null ? node.right.val : 0;
            if (node.left != null || node.right != null)
            {
                node.val = finalLeftVal + finalRightVal;
            }
        }

    }
}
