using System.Text;

// LECT 3 HW
// Write each of these as a METHOD, then call it and print the result:
// 1. int CountVowels(string s)        -> CountVowels("interview") = 4
// 2. string Reverse(string s)         -> use a loop, not .Reverse()
// 3. bool IsPalindrome(string s)      -> ignore case: "Level" = True (hint: char.ToLower)
// 4. int SecondLargest(int[] arr)     -> {4, 17, 9, 23, 8, 15} = 17, in ONE pass
// 5. OOP: abstract class Employee with abstract decimal CalculatePay();
//    FullTimeEmployee (monthly salary) and Contractor (hours * rate).
//    Put both in one Employee[] and print each person's pay in a loop.
//    NOTE: classes must go at the very BOTTOM of this file, after all other code.
//    Bonus: IsPalindrome that ignores spaces/punctuation -> "A man, a plan, a canal: Panama" = True

// ---- Your practice code from the lecture ----

int CountVowels(string s)
{
    int count = 0;
    for (int i = 0; i < s.Length; i++)
    {
        char c = s[i];
        if (c == 'a' || c == 'e' || c == 'i' || c == 'e' || c == 'u') count++;
    }
    return count;
}
Console.WriteLine(CountVowels("interview"));

string Reverse(string s)
{
    var sb = new StringBuilder();
    for (int i = s.Length-1; i >= 0; i--)
    {
        sb.Append(s[i]);

    }
    return sb.ToString();
}
Console.WriteLine(Reverse("Shreya"));
//using two pointer
string Reverse1(string s)
{
    char[] chars = s.ToCharArray();
    int left = 0; int right = chars.Length - 1;
    while (left < right)
    {
        char temp = chars[left];
        chars[left] = chars[right];
        chars[right] = temp;
        left++; right--;

    }
    return new string(chars);
}
Console.WriteLine(Reverse1("arya"));
bool IsPalindrome(string s)
{
    int left = 0;
    int right = s.Length - 1;
    while (left < right) {
        if (s[left] != s[right])
            left++;
        right--;

        }
   return true;
}
Console.WriteLine(IsPalindrome("text"));

int SecondLargest(int[] arr)
{
    int first = int.MinValue;
    int second = int.MinValue;
    for (int i = 0; i < arr.Length; i++)
    {
        if (arr[i] > first) first = arr[i]; second = first;
        if (arr[i] > second && x != first) second = arr[i];
    }
    return second;
}
Console.WriteLine(SecondLargest([2,3,4,5,6]));

