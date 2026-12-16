// LECT 4 HW (write ALL code above the classes at the bottom of this file)
// 1. void PrintPyramid(int n)            -> row i prints 1..i
//1
//1 2
//1 2 3
//1 2 3 4
//1 2 3 4 5
// 2. bool HasDuplicate(int[] arr)        -> all-pairs loop (j = i + 1). Big-O?
// 3. int[] TwoSum(int[] nums, int target) -> TwoSum({3, 2, 4}, 6) = [1, 2]
// 4. Matrix m = { {1,2,3}, {4,5,6}, {7,8,9} }: row sums, column sums,
//    both diagonal sums (anti-diagonal: m[i, n - 1 - i]), and the transpose
// 5. Write the Big-O of loops (a)-(d) from ../Notes.md as comments
// Bonus: print m in spiral order -> 1 2 3 6 9 8 7 4 5

Console.WriteLine("Lecture 4 HW");

void PrintPyramid(int n)
{
    for (int i = 1; i <= n; i++)
    {
        for (int j = 1; j <= i; j++)
        {
            Console.Write(j + " ");
        }
        Console.WriteLine();
    }
}

PrintPyramid(5);

bool HasDuplicate(int[] arr)
{
    for (int i = 0; i < arr.Length; i++)
    {
        for (int j = i+1; j < arr.Length; j++)
        {
            if (arr[i] == arr[j]) return true;
        }
    }
    return false;
}
Console.WriteLine(HasDuplicate([ 2,3,4,6,7,2]));

int[] TwoSum(int[] nums,int target)
{

    for (int i = 0; i < nums.Length; i++)
    {
        int j = i + 1;
        if (nums[i] + nums[j] == target) return new int[] { i,j};
    }
    return [];
}
Console.WriteLine(TwoSum([2,3,7,8], 10));
