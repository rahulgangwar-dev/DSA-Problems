//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;
//using System.Data;

//namespace DSA.Array
//{
//    internal class Testing
//    {

        //// Testing the methods

        ////var priorityQueue = new PriorityQueue<string, int>();

        ////// Add tasks to the queue with different priorities
        ////priorityQueue.Enqueue("Task 1", 3); // Priority 3
        ////priorityQueue.Enqueue("Task 2", 1); // Priority 1 (highest priority)
        ////priorityQueue.Enqueue("Task 3", 2); // Priority 2

        ////// Process tasks in order of their priority
        ////while (priorityQueue.Count > 0)
        ////{
        ////    // Dequeue the task with the highest priority (lowest priority number)
        ////    var task = priorityQueue.Dequeue();
        ////    Console.WriteLine($"Processing {task} with priority {task}");
        ////}


        ////// Example for reverseWords
        ////string sentence = "this.is.a.test";
        ////Console.WriteLine(reverseWords(sentence));

        ////// Example for minMaxCandy
        ////int[] candyArr = { 3, 4, 1, 9, 56, 7, 9, 12 };
        ////int k = 2;
        ////var candyResults = minMaxCandy(candyArr, k);
        ////Console.WriteLine("Min-Max Candy Distribution: " + string.Join(", ", candyResults));

        ////// Example for ReverseString
        ////ReverseString("This.is.a.test");

        ////// Example for meetings
        ////int[] startTimes = { 1, 3, 0, 5, 8, 5 };
        ////int[] endTimes = { 2, 4, 6, 7, 9, 9 };
        ////int n = 6;
        ////int meetingCount = meeting(startTimes, endTimes, n);
        ////Console.WriteLine("Max number of meetings: " + meetingCount);

        ////Console.WriteLine("Hello, World!");

        ////// Example for minDiff
        ////int[] arr = { 3, 4, 1, 9, 56, 7, 9, 12 };
        ////int m = 5;
        ////int minDiff = findMinDiff(arr, m);
        ////Console.WriteLine("Minimum difference is: " + minDiff);

        ////int[] arr1 = { 7, 3, 2, 4, 9, 12, 56 };
        ////int m1 = 3;
        ////int minDiff1 = findMinDiff(arr1, m1);
        ////Console.WriteLine("Minimum difference is: " + minDiff1);

        ////int[] arr = { 4, 3, 2, 6 };
        ////int cost = minCost(arr);
        ////Console.WriteLine("Minimum cost of merging ropes: " + cost);

        ////int[] arr1 = { 4, 2, 7, 6, 9 };
        ////int cost1 = minCost(arr1);
        ////Console.WriteLine("Minimum cost of merging ropes: " + cost1);

//    public static int minCost(int[] arr)
//    {

//        if (arr.Length < 2) return 0;


//        PriorityQueue<int, int> minHeap = new PriorityQueue<int, int>();
//        foreach (var num in arr)
//        {
//            minHeap.Enqueue(num, num);
//        }
//        int cost = 0;

//        while (minHeap.Count > 1)
//        {
//            int first = minHeap.Dequeue();
//            int second = minHeap.Dequeue();
//            int newSum = first + second;
//            cost += newSum;
//            minHeap.Enqueue(newSum, newSum);
//        }

//        return cost;

//    }

//    public static int findMinDiff(int[] arr, int m)
//    {
//        if (arr.Length < m || m <= 0) return -1; // If there are fewer than m elements, return -1
//            Array.Sort(arr); // Sort the array
//            int ans = arr[m - 1] - arr[0];
//        for (int i = 0; i <= arr.Length - m; i++)
//        {
//            int newval = arr[i + m - 1] - arr[i];
//            ans  = Math.Min(ans, newval);
//        }

//        return ans;
//    }

//    //public static int findMinDiff(int[] arr, int m)
//    //{
//    //    Array.Sort(arr); // Sort the array
//    //    int n = arr.Length;

//    //    if (n < m) return -1; // If there are fewer than m elements, return -1

//    //    int minDiff = int.MaxValue;

//    //    for (int i = 0; i + m - 1 < n; i++)
//    //    {
//    //        int diff = arr[i + m - 1] - arr[i];
//    //        minDiff = Math.Min(minDiff, diff);
//    //    }

//    //    return minDiff;
//    //}

//    // Method 2: Reverse Words in a String (Split by '.')
//    public static string reverseWords(string s)
//    {
//        string[] words = s.Split(new char[] { '.' }, StringSplitOptions.RemoveEmptyEntries);
//        Array.Reverse(words);
//        return string.Join(".", words);
//    }

//    // Method 3: Min/Max Candy Distribution
//    public static List<int> minMaxCandy(int[] arr, int k)
//    {
//        Array.Sort(arr);

//        int length = arr.Length;
//        int minAmt = 0, maxAmt = 0;

//        // Calculate the minimum amount
//        int i = 0;
//        int end = length - 1;
//        while (i <= end)
//        {
//            minAmt += arr[i++];
//            end -= k;
//        }

//        // Calculate the maximum amount
//        int j = length - 1;
//        int start = 0;
//        while (start <= j)
//        {
//            maxAmt += arr[j--];
//            start += k;
//        }

//        return new List<int> { minAmt, maxAmt };
//    }

//    // Method 4: Reverse String Without Dots
//    public static void ReverseString(string s)
//    {
//        string[] str = s.Split('.');
//        StringBuilder sb = new StringBuilder();
//        for (int i = str.Length - 1; i >= 0; i--)
//        {
//            if (!string.IsNullOrEmpty(str[i]))
//                sb.Append(str[i]);
//        }
//        Console.WriteLine(sb.ToString());
//    }

//    // Method 5: Max Number of Meetings in One Room
//    public static int meeting(int[] start, int[] end, int n)
//    {
//        List<(int start, int end)> meetings = new List<(int start, int end)>();

//        for (int i = 0; i < n; i++)
//        {
//            meetings.Add((start[i], end[i]));
//        }

//        // Sort meetings based on end time
//        meetings.Sort((a, b) => a.end.CompareTo(b.end));

//        int prevEnd = meetings[0].end;
//        int count = 1;

//        foreach (var meeting in meetings)
//        {
//            if (meeting.start > prevEnd)
//            {
//                count++;
//                prevEnd = meeting.end;
//            }
//        }

//        return count;
//    }
//    }
//}
