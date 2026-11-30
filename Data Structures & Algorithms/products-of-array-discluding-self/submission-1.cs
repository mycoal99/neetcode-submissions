public class Solution {
    // [1,2,4,6]
    // [1, 2, 8, 48]
    // [48, 48, 24, 6]
    // Can't use division here, so that means we need to some how calculate it on the fly or calculate partial state that we can use to quickly get the answer.
    // If we calculate the product from the left and from the right and save the results into two helper arrays, we find the index of i by multiplying left(i-1) * right(i+1).abstract
    // Runtime complexity O(n), space complexity is O(n) from the result and the helper arrays
    public int[] ProductExceptSelf(int[] nums) {
        var leftArray = new int[nums.Length];
        var rightArray = new int[nums.Length];
        var leftProd = 1;
        var rightProd = 1;

        for (int i = 0; i < nums.Length; ++i)
        {
            leftProd *= nums[i];
            leftArray[i] = leftProd;

            rightProd *= nums[^(i+1)];
            rightArray[^(i+1)] = rightProd;
        }

        var result = new int[nums.Length];
        for (int i = 0; i < nums.Length; ++i) {
            if (i == 0)
                result[i] = rightArray[i+1];
            else if (i == nums.Length - 1)
                result[i] = leftArray[i-1];
            else
                result[i] = leftArray[i-1] * rightArray[i+1];
        }

        return result;
    }

    // [1,2,4,6]
    // 1 2 
    //      24  6
}
