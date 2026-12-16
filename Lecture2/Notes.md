# Lecture 2: Loops, Arrays and Your First Algorithms

## 1. Loops: repeating work

**`for` loop:** use it when you know how many times to repeat.
```csharp
for (int i = 1; i <= 5; i++)
{
    Console.WriteLine($"Step {i}");
}
// start: i = 1 | keep going while: i <= 5 | after each round: i++ (add 1)
```

**`while` loop:** use it when you repeat until something changes.
```csharp
int n = 10;
while (n > 0)
{
    Console.WriteLine(n);
    n = n - 3;   // 10, 7, 4, 1
}
```
⚠️ If the condition never becomes false, the loop runs forever. Stop it with Ctrl+C.

## 2. Arrays: many values under one name
```csharp
int[] marks = { 72, 95, 48, 88, 61 };

Console.WriteLine(marks[0]);      // 72  (indexes start at 0!)
Console.WriteLine(marks[4]);      // 61  (last index = Length - 1)
Console.WriteLine(marks.Length);  // 5
marks[2] = 50;                    // change a value
```
Asking for `marks[5]` crashes with `IndexOutOfRangeException`.

⚠️ C# syntax is `int[] arr = new int[5];`, **not** `int arr[];` (that's Java/C).

```csharp
for (int i = 0; i < marks.Length; i++)
{
    Console.WriteLine($"Index {i}: {marks[i]}");
}
```

## 3. Your first algorithms

**Sum and average:**
```csharp
int sum = 0;
for (int i = 0; i < marks.Length; i++) sum += marks[i];
Console.WriteLine($"Sum = {sum}, Average = {(double)sum / marks.Length}");
```
`(double)` matters. Without it, `int / int` throws away the decimals.

**Maximum:**
```csharp
int max = marks[0];
for (int i = 1; i < marks.Length; i++)
{
    if (marks[i] > max) max = marks[i];
}
```

**Linear search:**
```csharp
int target = 88;
int foundAt = -1;               // -1 means "not found"
for (int i = 0; i < marks.Length; i++)
{
    if (marks[i] == target) { foundAt = i; break; }
}
Console.WriteLine(foundAt == -1 ? "Not found" : $"Found at index {foundAt}");
```

**Printing in reverse, array style:**
```csharp
Console.Write("[");
for (int i = marks.Length - 1; i >= 0; i--)   // >= 0, not > 0 (off-by-one!)
{
    Console.Write(marks[i]);
    if (i > 0) Console.Write(", ");
}
Console.WriteLine("]");
// Shortcut: Console.WriteLine("[" + string.Join(", ", marks.Reverse()) + "]");
```

**Reversing in place with two pointers** ⭐:
```csharp
int left = 0, right = marks.Length - 1;
while (left < right)
{
    int temp = marks[left];
    marks[left] = marks[right];
    marks[right] = temp;
    left++; right--;
}
```

## 4. Big-O
Each algorithm above looks at every element at most once. If the array doubles in size, the work doubles. That's **O(n)**, or linear time.

## Homework 2 ✅ (in `HW/Program.cs`)
1. Print 1 to 10 with a `for` loop. ← *still missing*
2. Print the even numbers from 1 to 20.
3. For `{ 4, 17, 9, 23, 8, 15 }`: sum, average, minimum, count of odd numbers.
4. Linear search for `target`; test with `23` **and** `100`. ← *100 not tested yet*
5. Bonus: print the array in reverse.
