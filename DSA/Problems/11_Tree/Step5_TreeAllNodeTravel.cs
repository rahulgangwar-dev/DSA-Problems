using System;
using System.Collections.Generic;
using System.Linq;

namespace DSA.Problems.Tree
{
    // STEP 5: All-node travel using parent map + BFS
    //   - Nodes at distance K
    //   - Time to burn a tree
    public class Step5_TreeAllNodeTravel
    {
        public IList<int> DistanceK(TreeNode root, TreeNode target, int k)
        {
            List<int> result = new List<int>();
            if (root == null || k < 0) return result;

            Dictionary<TreeNode, TreeNode> parentMap = new Dictionary<TreeNode, TreeNode>();
            Queue<TreeNode> q = new Queue<TreeNode>();
            q.Enqueue(root);

            while (q.Count > 0)
            {
                TreeNode node = q.Dequeue();
                if (node.left != null)
                {
                    parentMap[node.left] = node;
                    q.Enqueue(node.left);
                }
                if (node.right != null)
                {
                    parentMap[node.right] = node;
                    q.Enqueue(node.right);
                }
            }

            Queue<(TreeNode node, int dist)> bfsQ = new Queue<(TreeNode node, int dist)>();
            bfsQ.Enqueue((target, 0));

            HashSet<TreeNode> visited = new HashSet<TreeNode>();
            visited.Add(target);

            while (bfsQ.Count > 0)
            {
                var (curr, dist) = bfsQ.Dequeue();
                if (dist == k)
                {
                    result.Add(curr.val);
                    continue;
                }

                if (curr.left != null && !visited.Contains(curr.left))
                {
                    visited.Add(curr.left);
                    bfsQ.Enqueue((curr.left, dist + 1));
                }
                if (curr.right != null && !visited.Contains(curr.right))
                {
                    visited.Add(curr.right);
                    bfsQ.Enqueue((curr.right, dist + 1));
                }
                if (parentMap.ContainsKey(curr) && !visited.Contains(parentMap[curr]))
                {
                    visited.Add(parentMap[curr]);
                    bfsQ.Enqueue((parentMap[curr], dist + 1));
                }

            }
            return result;
        }

        public int TimeToBurnTree(TreeNode root, TreeNode start)
        {
            Dictionary<TreeNode, TreeNode> parentMap = new Dictionary<TreeNode, TreeNode>();
            Inorder(root, parentMap);

            Queue<TreeNode> que = new Queue<TreeNode>();
            que.Enqueue(start);
            HashSet<TreeNode> visited = new HashSet<TreeNode>();
            visited.Add(start);
            int count = 0;

            while (que.Count > 0)
            {
                count++;
                int levelSize = que.Count;
                for (int i = 0; i < levelSize; i++)
                {

                    TreeNode curr = que.Dequeue();

                    if (curr.left != null && !visited.Contains(curr.left))
                    {
                        visited.Add(curr.left);
                        que.Enqueue(curr.left);
                    }
                    if (curr.right != null && !visited.Contains(curr.right))
                    {
                        visited.Add(curr.right);
                        que.Enqueue(curr.right);
                    }
                    if (parentMap.ContainsKey(curr) && !visited.Contains(parentMap[curr]))
                    {
                        visited.Add(parentMap[curr]);
                        que.Enqueue(parentMap[curr]);
                    }
                }
            }

            return count - 1;

        }

        public void Inorder(TreeNode root, Dictionary<TreeNode, TreeNode> parentMap)
        {
            if (root == null) return;
            if (root.left != null) parentMap[root.left] = root;
            Inorder(root.left, parentMap);
            if (root.right != null) parentMap[root.right] = root;
            Inorder(root.right, parentMap);
        }

        public int TimeToBurnTree(TreeNode root, int start)
        {
            if (root == null) return 0;

            Dictionary<TreeNode, TreeNode> parentMap =
                new Dictionary<TreeNode, TreeNode>();

            TreeNode startNode = FindParentsAndTarget(root, start, parentMap);

            if (startNode == null) return 0;

            Queue<TreeNode> q = new Queue<TreeNode>();
            HashSet<TreeNode> visited = new HashSet<TreeNode>();

            q.Enqueue(startNode);
            visited.Add(startNode);

            int time = 0;

            while (q.Count > 0)
            {
                int levelSize = q.Count;
                bool burnedAnyNode = false;

                for (int i = 0; i < levelSize; i++)
                {
                    TreeNode curr = q.Dequeue();

                    if (curr.left != null && !visited.Contains(curr.left))
                    {
                        visited.Add(curr.left);
                        q.Enqueue(curr.left);
                        burnedAnyNode = true;
                    }

                    if (curr.right != null && !visited.Contains(curr.right))
                    {
                        visited.Add(curr.right);
                        q.Enqueue(curr.right);
                        burnedAnyNode = true;
                    }

                    if (parentMap.ContainsKey(curr) &&
                        !visited.Contains(parentMap[curr]))
                    {
                        visited.Add(parentMap[curr]);
                        q.Enqueue(parentMap[curr]);
                        burnedAnyNode = true;
                    }
                }

                if (burnedAnyNode)
                    time++;
            }

            return time;
        }

        private TreeNode FindParentsAndTarget(TreeNode node, int start, Dictionary<TreeNode, TreeNode> parentMap)
        {
            Queue<TreeNode> q = new Queue<TreeNode>();

            q.Enqueue(node);
            TreeNode targetNode = null;

            while (q.Count > 0)
            {
                TreeNode curr = q.Dequeue();

                if (curr.val == start)
                    targetNode = curr;

                if (curr.left != null)
                {
                    parentMap[curr.left] = curr;
                    q.Enqueue(curr.left);
                }

                if (curr.right != null)
                {
                    parentMap[curr.right] = curr;
                    q.Enqueue(curr.right);
                }
            }

            return targetNode;
        }
    }
}
