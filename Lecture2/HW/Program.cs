//LECT 2 HW

for (int i = 1; i <=20; i++)
{
    if(i%2 == 0){
       Console.WriteLine(i);   
    }
    
}
int[] nums = {4,17,9,23,8,15};
int sumx = 0;
int min = nums[0];
int oddCount = 0;
for(int i = 0;i<nums.Length;i++){
    sumx += nums[i];
    if(nums[i]<min){
        min = nums[i];
    }
    if(nums[i]%2 !=0){
        oddCount++;
    }

}
Console.WriteLine($"The sum of the numbers is {sumx} and the average of the number is {(double)sumx/nums.Length}");
Console.WriteLine($"The minimum number is {min}");
Console.WriteLine($"The number of odd numbers is {oddCount}");

int target = 23;
int foundAt = -1;
int n = nums.Length;
for(int i = 0; i<n;i++){
    if(nums[i]==target){
        foundAt = i;
        break;
    }
}
Console.WriteLine(foundAt == -1 ? "Not Found": $"Found At index {foundAt}");
Console.Write("[");
for (int i = n - 1; i >= 0; i--)
{
    Console.Write(nums[i]);
    if(i>0){
Console.Write(",");
    }  
}
Console.Write("]");
Console.WriteLine();
