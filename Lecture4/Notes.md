# Lecture 4: Nested Loops, 2D Arrays and SOLID

| Part | Topic |
|---|---|
| 0. Review | Homework 3: your code, model answers, solutions |
| A. DSA | Nested loops, O(n²), 2D arrays, Big-O rules |
| B. Interview | SOLID, with ERP examples |
| C. Story | ERP overview: the modules and your role |

---

# Part 0: Homework 3 review

## What you wrote
You haven't written the 5 homework methods yet. Instead you experimented with `string` vs `StringBuilder` and with the `Employee` class. Experimenting like that is a good habit. Here's what to fix:

### ❌ 1. The program doesn't compile (error CS1729)
```csharp
var acc = new Employee("Shreya", 50000);   // passes 2 arguments...

class Employee
{
    // public Employee(string name, decimal salary)  ← ...but the constructor is commented out
```
When a class has **no constructor written**, C# gives it an empty one: `new Employee()`. Your call passes 2 arguments, so there's no matching constructor. **Fix:** uncomment the constructor.

### ⚠️ 2. The `StringBuilder` loop prints the wrong variable
```csharp
sb.Append(i);
Console.WriteLine(s);    // ← prints the old string `s`, not `sb`
```
It should be `Console.WriteLine(sb);`. Watch for copy-paste bugs like this one. In interviews, re-read each line you copied.

### ⚠️ 3. Warning CS8618: `Name` might be null
Your project has `<Nullable>enable</Nullable>`, so C# warns when a non-nullable `string` property can be left unset. It goes away once the constructor sets `Name`. (Nullable reference types are part of Lecture 6.)

### ✅ What's good
- You added `using System.Text;` at the very top. Correct.
- Your `string +=` loop prints every step, so you can actually *see* a new string being built each round.

### 📌 File rule (this caused confusion)
Each lecture now has its own `HW` project (`LectureN/HW/Program.cs`). Inside each file, **all normal code goes above the classes**, and classes go at the very bottom.

---

## Model answers: interview questions
Try answering out loud **first**, then compare.

<details><summary>Q1. Abstract class vs interface: when would you choose each?</summary>

> "An abstract class is for closely related types that share **state and code**. For example, a `BaseRepository<T>` holding the `DbContext` with common CRUD written once. An interface is a **contract**: I use it for dependency injection, like `IOrderService` → `OrderService`, so controllers depend on the abstraction and I can mock it in tests. A class can have only one base class but many interfaces, so for multiple capabilities, interfaces are the only option. By default I start with an interface and add an abstract class only when there's real shared code."
</details>

<details><summary>Q2. `new` vs `override` through a base-class variable</summary>

> "With `override`, the method is chosen at **runtime** by the actual object, so `Animal a = new Dog(); a.Speak()` prints 'Woof'. With `new`, the child method just **hides** the parent's, and the variable's declared type decides, so the same call prints the **base** version. `new` breaks polymorphism, so I avoid it unless I'm deliberately hiding a member."
</details>

<details><summary>Q3. The 4 pillars</summary>

> - **Encapsulation:** private state, changed only through methods. An order's status changes only via `Approve()`.
> - **Abstraction:** expose *what*, hide *how*. `IEmailSender.SendAsync()` hides whether it's SMTP or SendGrid.
> - **Inheritance:** reuse a parent. `Manager : Employee` gets `Name` and `GiveRaise()` for free.
> - **Polymorphism:** one call, different behaviour. Looping over `Shape[]` and calling `Area()` runs each shape's own formula.
</details>

---

## Solutions: coding tasks
⚠️ **Write your own version first.** Open these only to check your work or if you're stuck for more than 20 minutes.

<details><summary>1. CountVowels</summary>

```csharp
int CountVowels(string s)
{
    int count = 0;
    foreach (char c in s)
    {
        if ("aeiou".Contains(char.ToLower(c))) count++;
    }
    return count;
}
Console.WriteLine(CountVowels("interview"));   // 4
```
O(n) time, O(1) space.
</details>

<details><summary>2. Reverse</summary>

```csharp
string Reverse(string s)
{
    var sb = new StringBuilder();
    for (int i = s.Length - 1; i >= 0; i--)
    {
        sb.Append(s[i]);
    }
    return sb.ToString();
}
Console.WriteLine(Reverse("hello"));   // olleh
```
Alternative (two pointers on a `char[]`):
```csharp
string Reverse2(string s)
{
    char[] c = s.ToCharArray();
    int left = 0, right = c.Length - 1;
    while (left < right)
    {
        (c[left], c[right]) = (c[right], c[left]);   // tuple swap, no temp needed
        left++; right--;
    }
    return new string(c);
}
```
</details>

<details><summary>3. IsPalindrome (ignoring case) + bonus</summary>

```csharp
bool IsPalindrome(string s)
{
    int left = 0, right = s.Length - 1;
    while (left < right)
    {
        if (char.ToLower(s[left]) != char.ToLower(s[right])) return false;
        left++; right--;
    }
    return true;
}
Console.WriteLine(IsPalindrome("Level"));   // True
```
**Bonus**, skipping non-letters (LeetCode #125):
```csharp
bool IsPalindromeClean(string s)
{
    int left = 0, right = s.Length - 1;
    while (left < right)
    {
        if (!char.IsLetterOrDigit(s[left])) { left++; continue; }
        if (!char.IsLetterOrDigit(s[right])) { right--; continue; }
        if (char.ToLower(s[left]) != char.ToLower(s[right])) return false;
        left++; right--;
    }
    return true;
}
Console.WriteLine(IsPalindromeClean("A man, a plan, a canal: Panama"));  // True
```
</details>

<details><summary>4. SecondLargest (one pass)</summary>

```csharp
int SecondLargest(int[] arr)
{
    int largest = int.MinValue, second = int.MinValue;
    foreach (int x in arr)
    {
        if (x > largest)
        {
            second = largest;   // old champion drops to second place
            largest = x;
        }
        else if (x > second && x != largest)
        {
            second = x;         // between the two → new second
        }
    }
    return second;
}
Console.WriteLine(SecondLargest(new[] { 4, 17, 9, 23, 8, 15 }));   // 17
```
**Trace:** 4 → L=4 · 17 → S=4, L=17 · 9 → S=9 · 23 → S=17, L=23 · 8 → no change · 15 → no change → **17**.
Edge cases: `{5, 5}` has no second largest (returns `int.MinValue`); `x != largest` stops duplicates of the max from counting.
</details>

<details><summary>5. Employee polymorphism</summary>

```csharp
Employee[] staff =
{
    new FullTimeEmployee("Shreya", 60000),
    new Contractor("Rahul", 120, 400)
};
foreach (Employee e in staff)
{
    Console.WriteLine($"{e.Name}: {e.CalculatePay()}");
}

// ---- classes at the BOTTOM ----
abstract class Employee
{
    public string Name { get; }
    protected Employee(string name) { Name = name; }
    public abstract decimal CalculatePay();
}

class FullTimeEmployee : Employee
{
    private decimal monthlySalary;
    public FullTimeEmployee(string name, decimal monthlySalary) : base(name)
    {
        this.monthlySalary = monthlySalary;
    }
    public override decimal CalculatePay() => monthlySalary;
}

class Contractor : Employee
{
    private int hours;
    private decimal rate;
    public Contractor(string name, int hours, decimal rate) : base(name)
    {
        this.hours = hours;
        this.rate = rate;
    }
    public override decimal CalculatePay() => hours * rate;
}
```
Output: `Shreya: 60000` and `Rahul: 48000`.
⚠️ Your file already has a class called `Employee`. Rename or delete the old one, or the two will clash.
</details>

---

# Part A: DSA – nested loops and 2D arrays

## A1. Nested loops: a loop inside a loop

For **every single round** of the outer loop, the inner loop runs **completely**.

```csharp
for (int i = 1; i <= 3; i++)          // outer: rows
{
    for (int j = 1; j <= 4; j++)      // inner: columns
    {
        Console.Write($"({i},{j}) ");
    }
    Console.WriteLine();              // new line after each row
}
```
Output:
```
(1,1) (1,2) (1,3) (1,4)
(2,1) (2,2) (2,3) (2,4)
(3,1) (3,2) (3,3) (3,4)
```
The outer loop runs **3** times and the inner loop runs **4** times *per outer round*, so the inner body runs **3 × 4 = 12** times in total.

**Analogy:** a clock. The minute hand (inner loop) goes all the way round for each single step of the hour hand (outer loop).

### Patterns: the classic way to practise
```csharp
int n = 4;
for (int i = 1; i <= n; i++)
{
    for (int j = 1; j <= i; j++)      // inner loop depends on i!
    {
        Console.Write("* ");
    }
    Console.WriteLine();
}
```
```
*
* *
* * *
* * * *
```
Row `i` prints `i` stars because the inner loop's limit **depends on the outer variable**. That's the key idea for most pattern questions.

## A2. Why nested loops are O(n²)

If both loops run `n` times, the inner body runs **n × n = n²** times.

| n | Single loop, O(n) | Nested loop, O(n²) |
|---|---|---|
| 10 | 10 | 100 |
| 1,000 | 1,000 | 1,000,000 |
| 100,000 | 100,000 | 10,000,000,000 ← too slow |

**Rule of thumb:** a computer does roughly **10⁸ simple operations per second**. An O(n²) solution is fine for n up to about 10⁴, and too slow for n = 10⁵. Interview problems often say "n ≤ 10⁵", which is a hint that **O(n²) won't pass**.

### The "all pairs" loop: a very common pattern
To compare every element with every *other* element exactly once, **start `j` at `i + 1`**:
```csharp
int[] nums = { 3, 8, 1, 8, 5 };
for (int i = 0; i < nums.Length; i++)
{
    for (int j = i + 1; j < nums.Length; j++)   // only pairs to the RIGHT of i
    {
        if (nums[i] == nums[j])
            Console.WriteLine($"Duplicate {nums[i]} at {i} and {j}");
    }
}
// Duplicate 8 at 1 and 3
```
Why `j = i + 1`?
- `j = 0` would compare each pair **twice**, `(1,3)` and `(3,1)`, and also compare each element **with itself**.
- Starting at `i + 1` checks each pair once: n(n−1)/2 comparisons. That's still **O(n²)**, because Big-O drops constants like ½.

### Brute-force Two Sum: the #1 interview problem
> Given `nums` and `target`, return the indices of two numbers that add up to `target`.

```csharp
int[] TwoSumBrute(int[] nums, int target)
{
    for (int i = 0; i < nums.Length; i++)
        for (int j = i + 1; j < nums.Length; j++)
            if (nums[i] + nums[j] == target)
                return new[] { i, j };
    return new int[0];                 // no pair found
}
var r = TwoSumBrute(new[] { 2, 7, 11, 15 }, 9);
Console.WriteLine($"[{r[0]}, {r[1]}]");   // [0, 1]
```
**In interviews:** state the brute force first ("O(n²) by checking all pairs"), *then* optimise. In **Lecture 7** you'll solve this in **O(n)** with a `Dictionary`. Showing that improvement is exactly what interviewers look for.

## A3. 2D arrays: grids and matrices

C# has **two** kinds:

### Rectangular array `int[,]`: one block, every row the same length
```csharp
int[,] grid =
{
    { 1, 2, 3 },
    { 4, 5, 6 }
};
Console.WriteLine(grid[1, 2]);          // 6 → row 1, column 2
int rows = grid.GetLength(0);           // 2
int cols = grid.GetLength(1);           // 3

for (int r = 0; r < rows; r++)
{
    for (int c = 0; c < cols; c++)
    {
        Console.Write(grid[r, c] + " ");
    }
    Console.WriteLine();
}
```

### Jagged array `int[][]`: an array of arrays, rows can differ in length
```csharp
int[][] jagged =
{
    new[] { 1, 2, 3 },
    new[] { 4, 5 },
    new[] { 6 }
};
Console.WriteLine(jagged[1][0]);        // 4
for (int r = 0; r < jagged.Length; r++)
{
    for (int c = 0; c < jagged[r].Length; c++)   // each row has its OWN length
        Console.Write(jagged[r][c] + " ");
    Console.WriteLine();
}
```

| | `int[,]` | `int[][]` |
|---|---|---|
| Access | `grid[r, c]` | `jagged[r][c]` |
| Size | `GetLength(0)`, `GetLength(1)` | `.Length`, `[r].Length` |
| Row lengths | All equal | Can differ |
| LeetCode uses | Rarely | **Almost always** (`int[][] matrix`) |

### Common matrix operations

**Row sums:**
```csharp
for (int r = 0; r < rows; r++)
{
    int sum = 0;
    for (int c = 0; c < cols; c++) sum += grid[r, c];
    Console.WriteLine($"Row {r} sum = {sum}");
}
```

**Main diagonal** (square matrix, where row == column):
```csharp
int[,] sq = { { 1, 2, 3 }, { 4, 5, 6 }, { 7, 8, 9 } };
int diag = 0;
for (int i = 0; i < 3; i++) diag += sq[i, i];     // 1 + 5 + 9 = 15  → O(n), one loop!
```

**Transpose** (rows become columns):
```csharp
int[,] t = new int[cols, rows];
for (int r = 0; r < rows; r++)
    for (int c = 0; c < cols; c++)
        t[c, r] = grid[r, c];
// grid 2×3 {{1,2,3},{4,5,6}} → t 3×2 {{1,4},{2,5},{3,6}}
```

**Visiting a cell's 4 neighbours**, used constantly in grid problems like "number of islands" (Lecture 25):
```csharp
int[] dr = { -1, 1, 0, 0 };   // up, down, same, same
int[] dc = { 0, 0, -1, 1 };   // same, same, left, right
int row = 1, col = 1;
for (int k = 0; k < 4; k++)
{
    int nr = row + dr[k], nc = col + dc[k];
    if (nr >= 0 && nr < 3 && nc >= 0 && nc < 3)   // stay inside the grid!
        Console.WriteLine($"Neighbour ({nr},{nc}) = {sq[nr, nc]}");
}
```
Always do the **bounds check** first, or you'll get `IndexOutOfRangeException`.

## A4. Big-O rules you must know

| Rule | Example | Result |
|---|---|---|
| **Drop constants** | 3n + 5 | O(n) |
| **Drop smaller terms** | n² + n | O(n²) |
| **Loops one after another: add** | loop n, then loop n | O(n + n) = O(n) |
| **Loops inside each other: multiply** | loop n inside loop n | O(n²) |
| **Different inputs get different letters** | rows × cols grid | O(r × c), not O(n²) |
| **Loop halves each time** | `i = i / 2` | O(log n) (Lecture 5) |

```csharp
for (int i = 0; i < n; i++) { }            // O(n)
for (int j = 0; j < n; j++) { }            // O(n)    → total O(n), NOT O(n²)

for (int i = 0; i < n; i++)
    for (int j = 0; j < m; j++) { }        // O(n × m)

for (int i = 0; i < n; i++)
    for (int j = 0; j < 3; j++) { }        // inner is constant → O(3n) = O(n)
```
⚠️ **A nested loop is not automatically O(n²).** Count how many times the *inner body* actually runs.

---

# Part B: Interview – SOLID

SOLID is five design principles that keep code **easy to change**. Interviewers want **real examples from your work**, not definitions read from a book. For each principle: learn the one-liner, understand the bad → good code, and prepare **your own ERP example**.

## S: Single Responsibility Principle
> **A class should have only one reason to change.**

❌ **Bad:** one class does everything.
```csharp
class InvoiceService
{
    public decimal CalculateTotal(Invoice inv) { /* tax, discounts */ }
    public void SaveToDatabase(Invoice inv)   { /* SQL */ }
    public byte[] ExportToExcel(Invoice inv)  { /* ClosedXML */ }
    public void EmailToCustomer(Invoice inv)  { /* SMTP */ }
}
```
Four reasons to change: tax rules, database schema, Excel format, email provider. A change to one risks breaking the others.

✅ **Good:** one job per class.
```csharp
class InvoiceCalculator { public decimal CalculateTotal(Invoice inv) { ... } }
class InvoiceRepository { public void Save(Invoice inv) { ... } }
class InvoiceExcelExporter { public byte[] Export(Invoice inv) { ... } }
class InvoiceEmailer { public void Send(Invoice inv) { ... } }
```
**ERP angle:** *"Our Excel export with ClosedXML is its own service, separate from the report query logic. When the format changed, only the exporter changed."*

## O: Open/Closed Principle
> **Open for extension, closed for modification.** Add new behaviour by adding new code, not by editing working code.

❌ **Bad:** every new payment type means editing this method.
```csharp
decimal CalculateFee(string method, decimal amount)
{
    if (method == "Card") return amount * 0.02m;
    else if (method == "UPI") return 0;
    else if (method == "NetBanking") return 10;
    // add "Wallet" → edit + retest this method
    return 0;
}
```
✅ **Good:** polymorphism (Lecture 3!). A new type is a new class.
```csharp
interface IPaymentMethod { decimal CalculateFee(decimal amount); }
class CardPayment : IPaymentMethod { public decimal CalculateFee(decimal a) => a * 0.02m; }
class UpiPayment  : IPaymentMethod { public decimal CalculateFee(decimal a) => 0; }
class WalletPayment : IPaymentMethod { public decimal CalculateFee(decimal a) => 5; }  // NEW, nothing else edited
```
**ERP angle:** different **approval workflows** or **document types** (Purchase Order, Sales Order, GRN), each implementing a common interface. Also good for **Babynama payments**: a new gateway is a new class.

## L: Liskov Substitution Principle
> **A child class must work anywhere its parent is expected, without surprises.**

❌ **Classic violation:**
```csharp
class Bird { public virtual void Fly() { ... } }
class Penguin : Bird
{
    public override void Fly() => throw new NotSupportedException();  // 💥 surprise!
}
```
Any code doing `foreach (Bird b in birds) b.Fly();` crashes on a penguin.

✅ **Fix:** model the abilities correctly.
```csharp
class Bird { }
interface IFlyable { void Fly(); }
class Sparrow : Bird, IFlyable { public void Fly() { ... } }
class Penguin : Bird { }      // doesn't claim to fly
```
**Warning signs of an LSP violation:** a child override that throws `NotImplementedException`/`NotSupportedException`, does nothing, or needs `if (x is Penguin)` checks in callers.
**ERP angle:** *"A `ReadOnlyRepository` that inherited `Save()` and threw an exception would break LSP. We split read and write into separate interfaces instead, and that's also why my chatbot's tools only receive the read-only interface."*

## I: Interface Segregation Principle
> **Many small, focused interfaces beat one fat interface.** Don't force classes to implement methods they don't need.

❌ **Bad:**
```csharp
interface IRepository<T>
{
    T GetById(int id);
    List<T> GetAll();
    void Add(T item);
    void Update(T item);
    void Delete(int id);
    byte[] ExportExcel();
    void BulkImport(Stream file);
}
```
A report class that only reads still has to implement `Delete`, `BulkImport` and the rest.

✅ **Good:**
```csharp
interface IReadRepository<T>  { T GetById(int id); List<T> GetAll(); }
interface IWriteRepository<T> { void Add(T item); void Update(T item); void Delete(int id); }
interface IExportable         { byte[] ExportExcel(); }
```
**ERP and AI angle:** *"My AI chatbot's tools only depend on `IReadRepository`-style interfaces, so it's **impossible at compile time** for a tool to write data. ISP gave us a security boundary for free."* ⭐ This is a strong answer, because it links SOLID to your differentiator.

## D: Dependency Inversion Principle
> **High-level code should depend on abstractions (interfaces), not on concrete classes.**

❌ **Bad:**
```csharp
class OrderService
{
    private SqlOrderRepository repo = new SqlOrderRepository();   // hard-wired
    private SmtpEmailSender email = new SmtpEmailSender();         // can't swap, can't test
}
```
✅ **Good:** depend on interfaces and receive them through the constructor.
```csharp
class OrderService
{
    private readonly IOrderRepository repo;
    private readonly IEmailSender email;

    public OrderService(IOrderRepository repo, IEmailSender email)   // injected
    {
        this.repo = repo;
        this.email = email;
    }
}

// Program.cs in ASP.NET Core: the DI container wires it up
builder.Services.AddScoped<IOrderRepository, SqlOrderRepository>();
builder.Services.AddScoped<IEmailSender, SmtpEmailSender>();
builder.Services.AddScoped<OrderService>();
```
Now in a unit test you pass a **fake** `IOrderRepository`, with no database needed.

### ⭐ Classic follow-up: DIP vs DI vs IoC
| Term | What it is |
|---|---|
| **DIP** (Dependency Inversion *Principle*) | The **design rule**: depend on abstractions, not concretions |
| **DI** (Dependency *Injection*) | The **technique**: pass dependencies in, usually through the constructor, instead of creating them with `new` |
| **IoC** (Inversion of Control) | The **broader idea**: a framework controls object creation and flow, not your code. The ASP.NET Core DI container is an IoC container. |

> *"DIP is the principle, DI is how we apply it, and the ASP.NET Core container is the IoC tool that does the wiring."*

## SOLID cheat sheet
| Letter | One-liner | Smell when violated | Your example |
|---|---|---|---|
| **S** | One reason to change | "God class", 2000-line services | Excel exporter separate from report logic |
| **O** | Extend, don't modify | Growing `if/else`/`switch` on type | Payment methods / document types |
| **L** | Child must be substitutable | Override throws or does nothing | Read-only vs writable repository |
| **I** | Small focused interfaces | Classes with empty/throwing methods | Chatbot tools only get read interfaces |
| **D** | Depend on abstractions | `new` concrete classes inside services | Constructor injection + `AddScoped` |

### Likely follow-ups
- *Which principle is most important?* Many say **SRP**, because it makes everything else easier. A strong answer: "In practice DIP, because it makes code testable and is built into ASP.NET Core."
- *Can you over-apply SOLID?* **Yes.** Ten interfaces for a 50-line feature adds complexity without benefit. Apply it where change is likely. Interviewers like hearing this balance.
- *How does SOLID relate to unit testing?* DIP and ISP let you mock dependencies, and SRP keeps each test small.

---

# Part C: Story of the day – ERP overview

Interviewers will ask *"Tell me about your current project"* or *"Walk me through the ERP."* You need a clear, **2-minute** answer that leaves them wanting to ask about the interesting parts.

## Structure
1. **What and who (15 s):** what the ERP does, which industry, who uses it, and roughly how many users and branches.
2. **Architecture (20 s):** tech stack and layers. *"ASP.NET Core MVC/Web API, EF Core, SQL Server, N-tier: controllers → services → repositories."*
3. **Modules (20 s):** the main ones: Purchase, Sales, Inventory, Accounts, Reports, Users and Permissions.
4. **Your role (45 s):** what **you** owned. Say "I", not "we". Pick 2–3 items with numbers:
   - Role-based permissions across **16 areas**
   - **Sales Territory Rights**, data filtered by territory
   - Report optimisation with **indexes** (X s → Y s)
   - **Excel export** with ClosedXML
   - The **AI chatbot** on top of the ERP
5. **Hook (10 s):** end on the thing you most want them to ask about. *"The part I'm most proud of is the AI chatbot, because it enforces the same permissions as the rest of the ERP."*

## Fill this in (write it down!)
> "Our ERP is used by **[industry / company type]** with about **[N] users** across **[N] branches**. It's built on **[stack]**, using **[architecture]**. The main modules are **[list]**.
> I owned **[module/feature]**, where I **[what you built]**, which **[result with a number]**. I also built **[second item]**…
> Most recently, I built **[the AI chatbot]**, which **[one line]**."

⚠️ Every module you name, they can ask about. Only mention ones you can explain at the database-table level.

---

# 🏠 Homework 4

## Coding
Write your code in `Lecture4/HW/Program.cs`, **above any classes**. First, fix the Lecture 3 compile error in `Lecture3/HW/Program.cs` and do the Lecture 3 methods if you haven't yet.

1. **Pattern:** write `void PrintPyramid(int n)` that prints a triangle where row `i` has `i` numbers:
   ```
   1
   1 2
   1 2 3
   1 2 3 4
   ```
2. **Duplicates (brute force):** `bool HasDuplicate(int[] arr)` returns true if any value appears twice. Use the all-pairs loop. What's the Big-O?
3. **Two Sum (brute force):** `int[] TwoSum(int[] nums, int target)` → `TwoSum({3, 2, 4}, 6)` = `[1, 2]`.
4. **Matrix:** for `int[,] m = { {1,2,3}, {4,5,6}, {7,8,9} };` print:
   - each **row sum** and each **column sum**
   - the sum of **both diagonals**. Hint: the anti-diagonal is `m[i, n - 1 - i]`.
   - the **transpose**
5. **Big-O:** write the complexity of each of these as a comment in your code:
   ```csharp
   // (a)
   for (int i = 0; i < n; i++) for (int j = 0; j < n; j++) { }
   // (b)
   for (int i = 0; i < n; i++) { }  for (int j = 0; j < n; j++) { }
   // (c)
   for (int i = 0; i < n; i++) for (int j = i; j < n; j++) { }
   // (d)
   for (int i = 0; i < n; i++) for (int j = 0; j < 10; j++) { }
   ```

**Bonus:** print a 3×3 matrix in **spiral order**: `1 2 3 6 9 8 7 4 5` (LeetCode #54). Hint: keep `top`, `bottom`, `left`, `right` boundaries and shrink them after each side.

## Interview: answer out loud
1. Explain SOLID, with one real example from your ERP for each letter.
2. What's the difference between DIP, DI and IoC?
3. Give an example of a Liskov violation and how you'd fix it.

## Story
Write your **ERP overview** using the template and time it (about 2 minutes). Paste it here along with your "Tell me about yourself" from Lecture 3.
