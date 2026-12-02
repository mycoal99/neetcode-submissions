public class Solution {
    // It's sorted so binary search is on the tabl O(nlogn). We could iterate through every
    // item and then binary search the right operand that gets us to the target. We never need
    // to search any value to the left of our current item.
    public int[] TwoSum(int[] numbers, int target) {
        for (int i = 0; i < numbers.Length; ++i)
        {
            var result = BinarySearch(numbers, i + 1, target - numbers[i]);
            if (result != -1)
                return [i + 1, result + 1];
        }

        return default;
    }

    public int BinarySearch(int[] numbers, int left, int target)
    {
        // 0 1 2
        // left = 0, right = 2
        // mid = 1
        // left = 2, right = 2
        int right = numbers.Length - 1;

        while (left <= right)
        {
            int mid = left + (right - left)/2;

            if (numbers[mid] < target)
            {
                left = mid + 1;
            }
            else if (numbers[mid] > target)
            {
                right = mid - 1;
            }
            else
            {
                return mid;
            }
        }

        return -1;
    }
}
