using System.Text;

namespace CommonInterviewTechniques
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //int[] arr = { 2, 1, 5, 1, 3, 2 };
            //int k = 3;
            //var sum = SlideWindow.MaxSumArray(arr, k);

            //string input = "abcdabcbb";
            //int length = SlideWindow.LengthOfLongestSubstring(input);
            //Console.WriteLine($"Length of the longest substring without repeating characters: {length}");

            //string s = "cbaebabacdzzzbca";
            //string p = "abc";
            //IList<int> indices = SlideWindow.FindAnagrams(s, p);
            //Console.WriteLine("Start indices of anagrams in s:");
            //foreach (int index in indices)
            //{
            //    Console.WriteLine(index);
            //}

            // var result = TwoPointers.TwoSum(new int[] { 2, 7, 11, 15 }, 9);
            // var array = new int[] { 0, 1, 0, 3, 12 };
            // TwoPointers.MoveZeroes(array);
            // var result = TwoPointers.SquareSortedArray(new int[] { -4, -2, -1, 0, 3, 5 });
            var result = TwoPointers.ThreeSum(new int[] { -1, 0, 1, 2, -1, -4 });

            Console.ReadKey();
        }
    }

    internal static class SlideWindow
    {
        // Finding the maximum sum of a subarray of a given size within an array.
        public static int MaxSumArray(int[] nums, int size)
        {
            if (nums == null || !nums.Any() || size <= 0 || size > nums.Length)
            {
                return 0;
            }

            int maxSum = 0;
            int currentSum = 0;

            // calculate the sum of the first 'size' elements to initialize the window
            for (int i = 0; i < size; i++) 
            {
                currentSum += nums[i];
            }

            maxSum = currentSum;

            // Slide the window through the array
            for (int i = size;i < nums.Length; i++) 
            {
                int lastValue = nums[i - size];
                int currentValue = nums[i];
                currentSum = currentSum - lastValue + currentValue;

                if (currentSum > maxSum)
                    maxSum = currentSum;
            }

            return maxSum;
        }

        // Given a string, find the length of the longest substring without repeating characters.
        public static int LengthOfLongestSubstring(string s)
        {
            if (s == null || s.Length == 0)
            {
                return 0;
            }

            int maxLength = 0;
            int left = 0;
            int right = 0;
            HashSet<char> uniqueChars = new HashSet<char>();

            while (right < s.Length)
            {
                if (!uniqueChars.Contains(s[right]))
                {
                    // Expand the window by moving the right pointer
                    uniqueChars.Add(s[right]);
                    right++;
                    maxLength = Math.Max(maxLength, right - left);
                }
                else
                {
                    // Shrink the window by moving the left pointer
                    uniqueChars.Remove(s[left]);
                    left++;
                }
            }

            return maxLength;
        }

        /* Problem Statement: Find All Anagrams in a String
           Given two strings, s and p, find all the start indices of p's anagrams in s.
           An anagram is a word or phrase formed by rearranging the letters of another.In this case, we are interested in finding substrings of s that are anagrams of p.
           Example:
           Input
           s: "cbaebabacd"
           p: "abc"
           Output:
           [0, 6] 
        */
        public static IList<int> FindAnagrams(string s, string p)
        {
            IList<int> result = new List<int>();

            if (s == null || s.Length == 0 || p == null || p.Length == 0 || p.Length > s.Length)
            {
                return result;
            }

            int[] charCountP = new int[26]; // To store character frequencies in p
            int[] charCountS = new int[26]; // To store character frequencies in the sliding window

            // Initialize the character count arrays for p and the initial window
            for (int i = 0; i < p.Length; i++)
            {
                charCountP[p[i] - 'a']++;
                charCountS[s[i] - 'a']++;
            }

            for (int i = 0; i < s.Length - p.Length; i++)
            {
                // Check if the character frequencies in the window match those in p
                if (ArraysEqual(charCountP, charCountS))
                {
                    result.Add(i);
                }

                // Move the sliding window by incrementing the right and left pointers
                charCountS[s[i + p.Length] - 'a']++; // Add the new character
                charCountS[s[i] - 'a']--; // Remove the character that is no longer in the window
            }

            // Check the last window
            if (ArraysEqual(charCountP, charCountS))
            {
                result.Add(s.Length - p.Length);
            }

            // internal function
            static bool ArraysEqual(int[] arr1, int[] arr2)
            {
                for (int i = 0; i < 26; i++)
                {
                    if (arr1[i] != arr2[i])
                    {
                        return false;
                    }
                }
                return true;
            }

            return result;
        }

        /*
         Given an array of integers and a positive integer k, find the maximum sum of any contiguous subarray of size k.
         Example:
         Input: [2, 1, 5, 1, 3, 2], k = 3
         Output: 9
         */
        public static int MaxSumSubArray(int[] array, int size)
        {
            int currentSum = 0;

            for (int i = 0; i < size; i++)
            {
                currentSum += array[i];
            }

            int maxSum = currentSum;

            for (int i = size; i < array.Length; i++)
            {
                currentSum += array[i] - array[i - size]; // add the current position and remove the latest one

                if (currentSum > maxSum)
                    maxSum = currentSum;
            }

            return maxSum;
        }

        /*
         Given a string, find the length of the longest substring containing at most two distinct characters.
         Example:
         Input: "eceba"
         Output: 3
         */
        public static int LongestSubstringWithTwoDifferentStrings(string s)
        {
            int right = 0;
            int left = 0;
            Dictionary<char, int> letters = new Dictionary<char, int>();

            while (right < s.Length)
            {
                if (!letters.ContainsKey(s[right]))
                {
                    letters.Add(s[right], 1);
                }
                else
                {
                    letters[s[right]]++;
                }

                if (letters.Count > 2)
                {
                    letters.Remove(s[left]);
                    left++;
                }

                right++;
            }

            return right - left;
        }

        /*
         Given two strings s and t, find the minimum window in s that contains all characters of t.
         Input: s = "ADOBECODEBANC", t = "ABC"
         Output: "BANC"
         */
        public static string MinimumWindowSubstring(string s, string t)
        {
            int right = 0;
            int left = 0;
            int minCoincidence = int.MaxValue;
            string finalChain = new string('*', s.Length);
            HashSet<char> chars = new HashSet<char>();

            while ((s.Length - left) >= t.Length)
            {
                if (!chars.Contains(s[right]))
                {
                    chars.Add(s[right]);
                }

                bool containAllCharecters = ContainsTLetters(chars, t.ToCharArray());
                if (chars.Count >= t.Length && containAllCharecters)
                {
                    minCoincidence = Math.Min(minCoincidence, chars.Count);
                    finalChain = minCoincidence < finalChain.Length
                        ? GenerateFinalChain(chars)
                        : finalChain;
                    chars = new HashSet<char>();
                    left++;
                    right = left - 1;
                }

                if (right == (s.Length - 1))
                {
                    finalChain = containAllCharecters
                        ? GenerateFinalChain(chars)
                        : finalChain;
                    left++;
                }

                right++;
            }

            // Local function
            bool ContainsTLetters(HashSet<char> chain, char[] chainDesired)
            {
                bool hasAllLetters = true;
                foreach (char l in chainDesired)
                {
                    if (!chain.Contains(l))
                    {
                        hasAllLetters = false;
                        break;
                    }
                }

                return hasAllLetters;
            }

            // Local function
            string GenerateFinalChain(HashSet<char> tempChain)
            {
                StringBuilder stringBuilder = new StringBuilder();
                foreach (var item in tempChain)
                {
                    stringBuilder.Append(item.ToString());
                }

                return stringBuilder.ToString();
            }

            return finalChain;
        }

        /*
         Given a string, find the length of the longest substring without repeating characters.  
         Example:
         Input: "abcabcbb"
         Output: 3
         */
        public static int LongestSubstringWithoutRepeatingCharacters(string s)
        {
            int left = 0;
            int right = 0;
            int maxCharacterChain = 0;
            HashSet<char> tempChain = new HashSet<char>();

            while (right < s.Length)
            {
                if (!tempChain.Contains(s[right]))
                {
                    tempChain.Add(s[right]);
                    right++;
                    maxCharacterChain = Math.Max(maxCharacterChain, right - left);
                }
                else
                {
                    tempChain.Remove(s[left]);
                    left++;
                }

            }

            return maxCharacterChain;
        }

        /*
         Given an array of integers and an integer k, find the sum of the elements of every contiguous subarray of size k.
         Input: nums = [1, 2, 3, 4, 5], k = 3
         Output: [6, 9, 12]
         Explanation: The subarrays of size 3 are [1, 2, 3], [2, 3, 4], and [3, 4, 5]. Their sums are 6, 9, and 12.
         */
        public static int[] SumSubArrays(int[] array, int k)
        {
            List<int> results = new List<int>();
            int result = 0;

            // calculate first sum
            for (int i = 0; i < k; i++)
            {
                result += array[i];
            }
            results.Add(result);

            for (int i = k; i < array.Length; i++)
            {
                result = result - array[i - k] + array[i];
                results.Add(result);
            }

            return results.ToArray();
        }

        /*
         Given an array of positive integers and a target sum, find the minimum length of a contiguous subarray whose sum 
         is greater than or equal to the target. If there is no such subarray, return 0.
         Input: nums = [2, 3, 1, 2, 4, 3], target = 7
         Output: 2
         Explanation: The subarray [4, 3] has a sum of 7, and its length is 2.
         */
        static int MinSubarraySum(int[] nums, int target)
        {
            int n = nums.Length;

            // Initialize pointers
            int left = 0, right = 0;

            // Initialize variables to track current sum and minimum length
            int currentSum = 0;
            int minLength = int.MaxValue;

            while (right < n)
            {
                // Expand the window to the right
                currentSum += nums[right];

                // Check if the current sum is greater than or equal to the target
                while (currentSum >= target)
                {
                    // Update the minimum length
                    minLength = Math.Min(minLength, right - left + 1);

                    // Contract the window from the left
                    currentSum -= nums[left];
                    left++;
                }

                // Expand the window to the right
                right++;
            }

            // Check if a valid subarray was found
            return minLength != int.MaxValue ? minLength : 0;
        }

        /*
         Given a string, find the length of the longest substring without repeating characters.
         Input: "abcabcbb"
         Output: 3
         Explanation: The longest substring without repeating characters is "abc", which has a length of 3.
         */
        static int LongestSubarrayNonRepeatingCharacters(string s)
        {
            int stringLength = s.Length;
            int left = 0;
            int right = 0;
            int maxLength = 0;
            HashSet<string> result = new HashSet<string>();

            while (right < stringLength)
            {
                if (result.Contains(s[right].ToString()))
                {
                    result.Remove(s[left].ToString());

                    maxLength = Math.Max(maxLength, right - left);
                    left++;
                }

                result.Add(s[right].ToString());
                right++;
            }

            return maxLength;
        }
    }

    internal static class TwoPointers
    {

        /*
         Given a sorted array of integers, find two numbers such that they add up to a specific target.
         numbers = { 2, 7, 11, 15 }
         target = 9
         */
        public static int[] TwoSum(int[] numbers, int target)
        {
            int left = 0;
            int right = numbers.Length - 1;

            while (left < right)
            {
                int sum = numbers[left] + numbers[right];

                if (sum == target)
                {
                    return new int[] { numbers[left], numbers[right] }; // 1-based index
                }
                else if (sum < target)
                {
                    left++;
                }
                else
                {
                    right--;
                }
            }

            return new int[] { -1, -1 }; // No solution found
        }

        /*
         Given an array of integers, move all zeroes to the end of the array while maintaining the 
         relative order of the non-zero elements.
         nums = { 0, 1, 0, 3, 12 }
         */
        public static void MoveZeroes(int[] nums)
        {
            int left = 0;
            int right = 0;

            while (right < nums.Length)
            {
                if (nums[right] != 0)
                {
                    // Swap non-zero element with the left pointer
                    int temp = nums[left];
                    nums[left] = nums[right];
                    nums[right] = temp;

                    left++;
                }

                right++;
            }
        }

        /*
         Given an array of integers, find all unique triplets that sum up to a specific target.
         nums = { -1, 0, 1, 2, -1, -4 }
         */
        public static IList<IList<int>> ThreeSum(int[] nums)
        {
            IList<IList<int>> result = new List<IList<int>>();

            Array.Sort(nums);

            for (int i = 0; i < nums.Length - 2; i++)
            {
                if (i > 0 && nums[i] == nums[i - 1])
                {
                    continue; // Skip duplicates
                }

                int left = i + 1;
                int right = nums.Length - 1;
                int target = -nums[i];

                while (left < right)
                {
                    int sum = nums[left] + nums[right];

                    if (sum == target)
                    {
                        result.Add(new List<int> { nums[i], nums[left], nums[right] });

                        // Skip duplicates
                        while (left < right && nums[left] == nums[left + 1]) left++;
                        while (left < right && nums[right] == nums[right - 1]) right--;

                        left++;
                        right--;
                    }
                    else if (sum < target)
                    {
                        left++;
                    }
                    else
                    {
                        right--;
                    }
                }
            }

            return result;
        }

        /*
         Given an array of integers, find all unique triplets that sum up to a specific target.
         nums = { -1, 0, 1, 2, -1, -4 }
         */
        public static List<List<int>> SumTripletsJorgesApproach(int[] nums)
        {
            List<List<int>> result = new List<List<int>>();

            for (int i = 0; i < nums.Length; i++)
            {
                int counter = 0;
                int tempCounter = 0;
                int totalSum = nums[i];
                List<int> numList = new List<int> { nums[i] };

                while (counter < nums.Length)
                {
                    if (i == counter)
                    {
                        counter++;
                        continue;
                    }

                    numList.Add(nums[counter]);
                    totalSum += nums[counter];
                    tempCounter++;
                    if (tempCounter != 2)
                    {
                        counter++;
                        continue;
                    }

                    numList.Sort();
                    if (totalSum == 0 && !result.Exists(x => x.SequenceEqual(numList)))
                    {
                        result.Add(numList);
                    }

                    numList = new List<int> { nums[i] };
                    totalSum = nums[i];
                    tempCounter = 0;

                }
            }

            return result;
        }

        /*
         Given the following array nums = { -4, -2, -1, 0, 3, 5 } square the sorted array and return the result
         */
        public static int[] SquareSortedArray(int[] numbers)
        {
            int left = 0;
            int right = numbers.Length - 1;
            int index = numbers.Length;
            int[] result = new int[index];

            while (left < right) 
            {
                int squareLeft = numbers[left] * numbers[left];
                int squareRight = numbers[right] * numbers[right];

                if (squareLeft > squareRight)
                {
                    result[index - 1] = squareLeft;
                    left++;
                }
                else
                {
                    result[index - 1] = squareRight;
                    right--;
                }

                index--;
            }

            return result;
        }

        public static bool StringCompare(string st1, string st2)
        {
            char[] chars1 = st1.ToCharArray();
            char[] chars2 = st2.ToCharArray();
            bool changeNext = false;

            for (int i = (chars1.Length - 1); i >= 0; i--)
            {
                if (changeNext && chars1[i] != '#')
                {
                    chars1[i] = '#';
                    changeNext = false;
                }

                if (st1[i] == '#')
                {
                    changeNext = true;
                }
            }

            for (int i = (chars2.Length - 1); i >= 0; i--)
            {
                if (changeNext)
                {
                    chars2[i] = '#';
                    changeNext = false;
                }

                if (st1[i] == '#')
                {
                    changeNext = true;
                }
            }

            string newString1 = new string(chars1).Replace("#", string.Empty);
            string newString2 = new string(chars2).Replace("#", string.Empty);

            return newString1 == newString2;

            // 1 + 1 + 1 + N + N + 1 + 1 + 1 = 2N + 6
        }

        public static bool BackspaceCompare(string S, string T)
        {
            int i = S.Length - 1, j = T.Length - 1;
            int skipS = 0, skipT = 0;

            while (i >= 0 || j >= 0)
            {
                // Skip backspaces in string S
                while (i >= 0 && (S[i] == '#' || skipS > 0))
                {
                    if (S[i] == '#')
                        skipS++;
                    else
                        skipS--;
                    i--;
                }

                // Skip backspaces in string T
                while (j >= 0 && (T[j] == '#' || skipT > 0))
                {
                    if (T[j] == '#')
                        skipT++;
                    else
                        skipT--;
                    j--;
                }

                // Check if the current characters are equal
                if (i >= 0 && j >= 0 && S[i] == T[j])
                {
                    i--;
                    j--;
                }
                else
                {
                    // If characters are not equal, or one of the strings is exhausted
                    return i < 0 && j < 0;
                }
            }

            return true; // Both strings exhausted without any mismatch
        }

        /*
         Given a sorted array of integers and a target sum, find a pair of distinct elements that add up to the target sum. 
         If such a pair exists, return their indices; otherwise, return [-1, -1].
         Input: [1, 2, 3, 4, 6], Target Sum: 8
         Output:  [1, 4]  // Indices of elements 2 and 6 that add up to 8
         */
        public static int[] PairTargetSum(int[] nums, int target)
        {
            int left = 0;
            int right = nums.Length - 1;
            int[] ints = new int[] { -1, -1 };

            while (left < right)
            {
                int result = nums[left] + nums[right];
                if (result == target)
                {
                    ints = new int[] { left, right };
                    right--;
                }
                else if (result < target)
                {
                    left++;
                }
                else
                {
                    right--;
                }
            }

            return ints;
        }

        /*
         Given an array of integers, move all the zeros to the end while maintaining the relative order of the non-zero elements. 
         Modify the array in-place.
         Input: [0, 2, 0, 3, 4, 5, 0, 6]
         Output:  [2, 3, 4, 5, 6, 0, 0, 0]
         */
        public static int[] MoveZerosToEnd(int[] nums)
        {
            int left = 0;
            int right = nums.Length - 1;
            int tempNumber = 0;

            while (left < right)
            {
                if (nums[left] == 0 && nums[right] != 0)
                {
                    tempNumber = nums[right];
                    nums[right] = nums[left];
                    nums[left] = tempNumber;

                    left++;
                    right--;
                }

                if (nums[left] != 0 && nums[right] == 0)
                {
                    left++;
                    right--;
                }

                if (nums[left] == 0 && nums[right] == 0)
                {
                    right--;
                }

                if (nums[left] != 0 && nums[right] != 0)
                {
                    left++;
                }
            }

            return nums;
        }

        /*
         Given n non-negative integers representing vertical lines on a 2D plane, where the width of each line is 1, 
         compute the maximum amount of water that can be trapped between the lines.
         Input: [1, 8, 6, 2, 5, 4, 8, 3, 7]
         Output: 49
         */
        public static int MaxArea(int[] height)
        {
            int maxArea = 0;
            int left = 0;
            int right = height.Length - 1;

            while (left < right)
            {
                int h = Math.Min(height[left], height[right]);
                int w = right - left;
                int area = h * w;

                maxArea = Math.Max(maxArea, area);

                if (height[left] < height[right])
                    left++;
                else
                    right--;
            }

            return maxArea;
        }
    }

    /* 
     Also known as Hare and tortoise algorithm
     int[] array = { 1,4,3,5,6,1,2 } 
     */
    internal static class FastAndSlowPointers
    {
        public static bool ContainsDuplicates(int[] nums)
        {
            int tortoise = nums[0];
            int hare = nums[0];

            do
            {
                tortoise = nums[tortoise];
                Console.WriteLine($"tortoise => {tortoise}");
                hare = nums[nums[hare]];
                Console.WriteLine($"hare => {hare}");

                if (tortoise == hare)
                {
                    return true; // Cycle detected, indicating duplicates
                }

            } while (hare != tortoise && hare < nums.Length && tortoise < nums.Length);

            return false; // No duplicates found
        }
    }
}