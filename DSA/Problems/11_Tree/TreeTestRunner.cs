using System;
using System.Collections.Generic;

namespace DSA.Problems.Tree
{
    public class TreeTestRunner
    {
        public void Test()
        {
            TestStep7CountNodes();

            //TestVerticalTraversal();
        }

        public void TestStep7CountNodes()
        {
            Console.WriteLine("\n--- Step 5: Nodes at Distance K ---");

            var step5 = new Step5_TreeAllNodeTravel();

            //              3
            //           /     \
            //          9       20
            //                  / \
            //                15   7

            TreeNode root = new TreeNode(3);

            root.left = new TreeNode(9);
            root.right = new TreeNode(20);

            root.right.left = new TreeNode(15);
            root.right.right = new TreeNode(7);

            int[] inorder = [9, 3, 15, 20, 7];
            int[] postorder = [9, 15, 7, 20, 3];

            TreeNode node = new Step6_TreeConstruction().BuildTree(inorder, postorder);
            int i = 0;

        }

        public void TestStep6CountNodes()
        {
            Console.WriteLine("\n--- Step 5: Nodes at Distance K ---");

            var step5 = new Step5_TreeAllNodeTravel();

            //              1
            //           /     \
            //          2       3
            //        /  \     / \
            //       4    5   6   7
            //      / \  / \
            //     8  9 10  11

            TreeNode root = new TreeNode(1);
            root.left = new TreeNode(2);
            root.right = new TreeNode(3);

            root.left.left = new TreeNode(4);
            root.left.right = new TreeNode(5);

            root.right.left = new TreeNode(6);
            root.right.right = new TreeNode(7);

            root.left.left.left = new TreeNode(8);
            root.left.left.right = new TreeNode(9);

            root.left.right.left = new TreeNode(10);
            root.left.right.right = new TreeNode(11);

            TreeNode target = root.left; // node 2

            Console.WriteLine("target=2, k=2 : [ " + new Step6_TreeConstruction().CountNodes(root));

        }

        public void TestStep5DistanceK()
        {
            Console.WriteLine("\n--- Step 5: Nodes at Distance K ---");
            var step5 = new Step5_TreeAllNodeTravel();

            //          3
            //        /   \
            //       5     1
            //      / \   / \
            //     6   2 0   8
            //        / \
            //       7   4
            TreeNode root = new TreeNode(3);
            root.left = new TreeNode(5);
            root.right = new TreeNode(1);
            root.left.left = new TreeNode(6);
            root.left.right = new TreeNode(2);
            root.left.right.left = new TreeNode(7);
            root.left.right.right = new TreeNode(4);
            root.right.left = new TreeNode(0);
            root.right.right = new TreeNode(8);

            TreeNode target = root.left;   // node 5

            Console.WriteLine("target=5, k=2 : [ " + string.Join(", ", step5.DistanceK(root, target, 2)) + " ]  (Expected: [7, 4, 1])");
            Console.WriteLine("target=5, k=0 : [ " + string.Join(", ", step5.DistanceK(root, target, 0)) + " ]  (Expected: [5])");
            Console.WriteLine("target=5, k=3 : [ " + string.Join(", ", step5.DistanceK(root, target, 3)) + " ]  (Expected: [0, 8])");

            int burnTime = step5.TimeToBurnTree(root, target);
            Console.WriteLine("Time to Burn Tree (target=5) : " + burnTime + " (Expected: 3)");

        }

        public void TestVerticalTraversal()
        {
            Console.WriteLine("\n--- Vertical Traversal Tests ---");
            var step3 = new Step3_TreeSpecialTraversals();
            var step4 = new Step4_TreeViews();

            //      3
            //    /   \
            //   /     \
            //  1       4
            // / \     / \
            //0   2   5   6

            // ==========================================
            // 🔥 Case 3 (HARD): LeetCode 987 Wala Tough Case
            // ==========================================
            TreeNode root = new TreeNode(3);
            root.left = new TreeNode(1);
            root.right = new TreeNode(4);
            root.left.left = new TreeNode(0);
            root.left.right = new TreeNode(2);
            root.right.left = new TreeNode(5);
            root.right.right = new TreeNode(6);

            Console.Write("Case 3 (Hard Queue): ");
            var res3 = step3.VerticalTraversalusingQueue(root);
            foreach (var col in res3) Console.Write("[ " + string.Join(", ", col) + " ] ");
            Console.WriteLine(" (Expected: [[0],[1],[3,2,5],[4],[6]])");

            // ==========================================
            // TOP VIEW
            // ==========================================
            Console.Write("Top View: ");
            var res4 = step4.TopView(root);
            Console.WriteLine("[ " + string.Join(", ", res4) + " ]");
            Console.WriteLine("Expected: [0, 1, 3, 4, 6]");

            // ==========================================
            // BOTTOM VIEW
            // ==========================================
            Console.Write("Bottom View: ");
            var res5 = step4.BottomView(root);
            Console.WriteLine("[ " + string.Join(", ", res5) + " ]");
            Console.WriteLine("Expected: [0, 1, 5, 4, 6]");

            // ==========================================
            // RIGHT VIEW
            // ==========================================
            Console.Write("Right View: ");
            var res6 = step4.RightSideView(root);
            Console.WriteLine("[ " + string.Join(", ", res6) + " ]");
            Console.WriteLine("Expected: [3, 4, 6]");

            // ==========================================
            // LEFT VIEW
            // ==========================================
            Console.Write("Left View: ");
            var res7 = step4.LeftSideView(root);
            Console.WriteLine("[ " + string.Join(", ", res7) + " ]");
            Console.WriteLine("Expected: [3, 1, 0]");

            Console.Write("Path to Node 5: ");
            var resPath = step4.RootToNodePath(root, 5);
            Console.WriteLine("[ " + string.Join(", ", resPath) + " ]");
            Console.WriteLine("Expected: [3, 4, 5]");


            // CASE: Medium Size Tree (7 Nodes)
            //     20
            //   /    \
            //  8      12
            // / \    /  \
            //3   5  6    6

            TreeNode root5 = new TreeNode(20);

            root5.left = new TreeNode(8);
            root5.right = new TreeNode(12);

            root5.left.left = new TreeNode(3);
            root5.left.right = new TreeNode(5);

            root5.right.left = new TreeNode(6);
            root5.right.right = new TreeNode(6);

            Console.WriteLine("Children Sum Property: " + step4.isSumProperty(root5));

            // Expected: True

            // ==========================================
            // 🔥 CASE: Property Fail Wala Tree (Image Example)
            // ==========================================
            // Original Tree:
            //       50
            //      /  \
            //     7    2
            //    / \  / \
            //   3   5 1  30
            //
            // Yahan root 50 hai, par bachcho ka sum 7+2 = 9 hai. (Property fail).

            TreeNode root7 = new TreeNode(50);
            root7.left = new TreeNode(7);
            root7.right = new TreeNode(2);

            root7.left.left = new TreeNode(3);
            root7.left.right = new TreeNode(5);

            root7.right.left = new TreeNode(1);
            root7.right.right = new TreeNode(30);

            Console.WriteLine("\n--- Property Fail Wala Tree ---");
            Console.WriteLine("Before: Is Sum Property? " + step4.isSumProperty(root7)); // Expected: False

            step4.ConvertToChildrenSumProperty(root7);
            Console.WriteLine("After Convert: Is Sum Property? " + step4.isSumProperty(root7)); // Expected: True

            var step1 = new Step1_TreeTraversals();
            Console.Write("Modified Tree: ");
            step1.LevelOrder(root7);

        }
    }
}