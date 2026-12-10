using System;
using System.Collections.Generic;
using System.Linq;

namespace DSA.Problems.Tree
{
    // STEP 3: Trickier traversals (zig-zag, boundary, vertical)
    public class Step3_TreeSpecialTraversals
    {
        public void Test(TreeNode root, TreeNode boundaryRoot)
        {
            Console.WriteLine("\n--- Zig-Zag Traversal ---");
            Console.Write("Zig-Zag Traversal: ");
            var zigzag = ZigzagLevelOrder(root);
            foreach (var level in zigzag)
            {
                Console.Write("[ " + string.Join(", ", level) + " ] ");
            }
            Console.WriteLine();

            Console.WriteLine("\n--- Boundary Traversal ---");
            Console.Write("Boundary: ");
            BoundaryTraversal(boundaryRoot);
            Console.WriteLine();

            //Console.WriteLine("\n--- Vertical Traversal ---");
            //foreach (var col in VerticalTraversal(root))
            //    Console.Write("[ " + string.Join(", ", col) + " ] ");
            //Console.WriteLine();
        }

        // ═══════════════════════════════════════════════════════════
        // 8. ZIG-ZAG TRAVERSAL
        // ═══════════════════════════════════════════════════════════
        public IList<IList<int>> ZigzagLevelOrder(TreeNode? root)
        {
            var result = new List<IList<int>>();
            if (root == null) return result;

            Queue<TreeNode> q = new Queue<TreeNode>();
            q.Enqueue(root);
            bool leftToRight = true;

            while (q.Count > 0)
            {
                int levelSize = q.Count;
                var currentLevel = new List<int>();

                for (int i = 0; i < levelSize; i++)
                {
                    TreeNode node = q.Dequeue();
                    currentLevel.Add(node.val);
                    if (node.left != null) q.Enqueue(node.left);
                    if (node.right != null) q.Enqueue(node.right);
                }

                if (!leftToRight) currentLevel.Reverse();
                result.Add(currentLevel);
                leftToRight = !leftToRight;
            }
            return result;
        }

        // ═══════════════════════════════════════════════════════════
        // 9. BOUNDARY TRAVERSAL
        // ═══════════════════════════════════════════════════════════
        public void BoundaryTraversal(TreeNode root)
        {
            List<int> tree = new List<int>();
            Stack<int> stk = new Stack<int>();
            if (root == null) return;
            TreeNode node = root;
            tree.Add(node.val);

            PrintLeftBoundary(node.left, tree);
            PrintLeafNode(root, tree);
            PrintRightBoundary(node.right, stk);

            while (stk.Count > 0)
            {
                tree.Add(stk.Pop());
            }
            foreach (var t in tree)
            {
                Console.Write(" " + t);
            }
        }

        public void PrintLeftBoundary(TreeNode node, List<int> tree)
        {
            if (node == null) return;
            if (node.left == null && node.right == null) return;
            tree.Add(node.val);
            if (node.left != null)
                PrintLeftBoundary(node.left, tree);
            if (node.right != null && node.left == null)
                PrintLeftBoundary(node.right, tree);
        }

        public void PrintLeafNode(TreeNode node, List<int> tree)
        {
            if (node == null) return;
            if (node.left == null && node.right == null)
            {
                tree.Add(node.val);
                return;
            }
            PrintLeafNode(node.left, tree);
            PrintLeafNode(node.right, tree);
        }

        public void PrintRightBoundary(TreeNode node, Stack<int> stk)
        {
            if (node == null) return;
            if (node.left == null && node.right == null) return;
            stk.Push(node.val);
            if (node.right != null)
                PrintRightBoundary(node.right, stk);
            else
                PrintRightBoundary(node.left, stk);
        }

        // ═══════════════════════════════════════════════════════════
        // 10. VERTICAL TRAVERSAL
        // ═══════════════════════════════════════════════════════════
        public IList<IList<int>> VerticalTraversal(TreeNode root)
        {
            Dictionary<(int row, int col), List<int>> dic = new Dictionary<(int row, int col), List<int>>();
            TreeNode node = root;
            GetVerticalData(node, dic);

            List<IList<int>> lst = new List<IList<int>>();
            var columns = dic.GroupBy(x => x.Key.col).OrderBy(g => g.Key);
            foreach (var column in columns)
            {
                List<int> values = new List<int>();
                foreach (var item in column.OrderBy(x => x.Key.row))
                {
                    values.AddRange(item.Value);
                }
                lst.Add(values);
            }
            return lst;
        }

        public void GetVerticalData(TreeNode? node, Dictionary<(int row, int col), List<int>> dic, int row = 0, int col = 0)
        {
            if (node == null) return;

            if (!dic.ContainsKey((row, col)))
                dic[(row, col)] = new List<int>();
            dic[(row, col)].Add(node.val);

            GetVerticalData(node.left, dic, row + 1, col - 1);
            GetVerticalData(node.right, dic, row + 1, col + 1);
        }

        public IList<IList<int>> VerticalTraversalusingQueue(TreeNode root)
        {
            Dictionary<(int row, int col), PriorityQueue<int, int>> dic =
                new Dictionary<(int row, int col), PriorityQueue<int,int>>();

            Queue<(TreeNode node, int row, int col)> q = new Queue<(TreeNode node, int row, int col)>();

            if (root != null) q.Enqueue((root, 0, 0));


            while (q.Count > 0)
            {
                var pop = q.Dequeue();
                int row = pop.row;
                int col = pop.col;
                TreeNode current = pop.node;

                if (!dic.ContainsKey((row, col)))
                    dic[(row, col)] = new PriorityQueue<int, int>();

                dic[(row, col)].Enqueue(current.val, current.val);
                if (current.left != null) q.Enqueue((current.left,row+1,col-1));
                if (current.right != null) q.Enqueue((current.right,row+1,col+1));
            }

            List<IList<int>> lst = new List<IList<int>>();
            int? prevCol = null;

            foreach (var key in dic.Keys.OrderBy(k => k.col).ThenBy(k => k.row))
            {
                if (prevCol != key.col)
                {
                    lst.Add(new List<int>());
                    prevCol = key.col;
                }

                var pq = dic[key];
                var currentColumnValues = lst[lst.Count - 1];

                while (pq.Count > 0)
                {
                    currentColumnValues.Add(pq.Dequeue());
                }
            }
            return lst;
        }


    }
}
