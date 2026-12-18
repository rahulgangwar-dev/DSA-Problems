#!/bin/bash
# Run from the ROOT of your DSA-Problems repo (Git Bash). Every commit adds only its own file(s).
# Tip: run `git pull` first so your local repo has your latest GitHub commits.
set -e
P="DSA/Problems"

# ---- Array ----
git add "$P/Array1/CheckifArrayIsSortedandRotated.cs" && git commit -m "array: Check if Array is Sorted and Rotated"
git add "$P/Array1/MajorityElement.cs" && git commit -m "array: Majority Element"
git add "$P/Array2/LongestSubstringWithoutRepeatingCharacters.cs" && git commit -m "array: Longest Substring Without Repeating Characters"
git add "$P/Array3/SingleElementinaSortedArray.cs" && git commit -m "array: Single Element in a Sorted Array"
git add "$P/Array3/EarliestFinishTimeforLandandWaterRides.cs" && git commit -m "array: Earliest Finish Time for Land and Water Rides"

# ---- Stack ----
git add "$P/Stack4/ValidParentheses.cs" && git commit -m "stack: Valid Parentheses"
git add "$P/Stack4/MinStack.cs" && git commit -m "stack: Min Stack"
git add "$P/Stack4/Next Greater Element.cs" && git commit -m "stack: Next Greater Element I"
git add "$P/Stack4/EvaluateReversePolishNotation.cs" && git commit -m "stack: Evaluate Reverse Polish Notation"
git add "$P/Stack4/DailyTemperature.cs" && git commit -m "stack: Daily Temperatures"
git add "$P/Stack4/LargestRectangleinHistogram.cs" && git commit -m "stack: Largest Rectangle in Histogram"
git add "$P/Stack4/StockSpanner.cs" && git commit -m "stack: Stock Spanner"
git add "$P/Stack4/AsteroidCollisions.cs" && git commit -m "stack: Asteroid Collision"

# ---- Queue ----
git add "$P/Queue5/MyQueue.cs" && git commit -m "queue: Implement Queue using Stacks"
git add "$P/Queue5/MyStack.cs" && git commit -m "queue: Implement Stack using Queues"
git add "$P/Queue5/MyCircularQueue.cs" && git commit -m "queue: Design Circular Queue"
git add "$P/Queue5/MyCircularDeque.cs" && git commit -m "queue: Design Circular Deque"
git add "$P/Queue5/RecentCounter.cs" && git commit -m "queue: Number of Recent Calls"

# ---- Contest ----
git add "$P/Contest/WeightedWordMapping.cs" && git commit -m "contest: Weighted Word Mapping"
git add "$P/Contest/ConcatenateNonZeroDigitsandMultiplybySumI.cs" && git commit -m "contest: Concatenate Non-Zero Digits and Multiply by Sum"

# ---- Linked List ----
git add "$P/10_LinkedList/DoublyLinkedList.cs" && git commit -m "linkedlist: Doubly Linked List"
git add "$P/10_LinkedList/ReverseNodesInKGroup.cs" && git commit -m "linkedlist: Reverse Nodes in K Group"
git add "$P/10_LinkedList/AddTwoNumbers.cs" && git commit -m "linkedlist: Add Two Numbers"

# ---- Tree ----
git add "$P/11_Tree/TreeNode.cs" "$P/11_Tree/Step1_TreeTraversals.cs" && git commit -m "tree: Tree Traversals (Level, Pre, In, Post Order)"
git add "$P/11_Tree/Step2_TreeProperties.cs" && git commit -m "tree: Height, Balanced, Diameter, Validate BST, LCA, Max Path Sum, Same Tree"
git add "$P/11_Tree/Step3_TreeSpecialTraversals.cs" && git commit -m "tree: Zigzag, Boundary and Vertical Order Traversal"
git add "$P/11_Tree/Step4_TreeViews.cs" && git commit -m "tree: Top, Bottom, Left, Right View, Symmetric Tree, Root to Node Path, Width, Children Sum"
git add "$P/11_Tree/Step5_TreeAllNodeTravel.cs" && git commit -m "tree: Nodes at Distance K and Time to Burn Tree"
git add "$P/11_Tree/Step6_TreeConstruction.cs" && git commit -m "tree: Count Nodes, Build Tree from Inorder and Postorder, Serialize Deserialize, Morris Traversal, Flatten"
git add "$P/11_Tree/Step6_BST.cs" && git commit -m "tree: BST Search, Ceil, Floor, Delete Node, Two Sum, Recover BST"
git add "$P/11_Tree/TreeTestRunner.cs" && git commit -m "tree: Tree Test Runner"

git log --oneline -31
