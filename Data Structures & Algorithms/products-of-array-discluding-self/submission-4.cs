public class Solution {
    // [1,2,4,6]
    // [1, 2, 8, 48]
    // [48, 48, 24, 6]
    //Result =  48 24 12 8
    // Can't use division here, so that means we need to some how calculate it on the fly or calculate partial state that we can use to quickly get the answer.
    // If we calculate the product from the left and from the right and save the results into two helper arrays, we find the index of i by multiplying left(i-1) * right(i+1).abstract
    // Runtime complexity O(n), space complexity is O(n) from the result and the helper arrays. If we want we, could use the result array and then multiply the product
    public int[] ProductExceptSelf(int[] nums) {
        var result = new int[nums.Length];
        
        int leftProd = 1;
        for (int i = 0; i < nums.Length; ++i)
        {
            leftProd *= nums[i];
            result[i] = leftProd;
        }

        int rightProd = 1;

        for (int i = 0; i < nums.Length - 1; ++i)
        {
            result[^(i+1)] = rightProd * result[^(i+2)]; // all right side excluding current * all left side
            rightProd *= nums[^(i+1)];
        }

        result[0] = rightProd;

        return result;
    }
}
