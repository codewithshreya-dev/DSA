# Lecture 3: Methods, Strings, OOP and "What is an LLM?"

| Part | Topic |
|---|---|
| A. DSA | Methods, strings, palindrome (two pointers), `char` tricks |
| B. Interview | OOP: classes, 4 pillars, polymorphism, abstract class vs interface |
| 🤖 AI corner | What is an LLM? |
| C. Story | "Tell me about yourself" |

---

# Part A: DSA – methods and strings

## A1. Why methods?

So far, `Program.cs` has been one long script. That breaks down fast:
- If you need "find max" in 3 places, you copy-paste it 3 times. A bug fixed in one copy stays in the other two.
- A long script is hard to read, because you can't see the *intent*.
- DSA interviews and LeetCode always ask you to **write a method**: "Given an array `nums`, return…"

A **method** is a named block of code that takes **inputs** (parameters) and optionally gives back an **output** (return value).

### Anatomy of a method
```csharp
//  return type   name       parameters
      int        FindMax   (int[] arr)
{
    int max = arr[0];
    for (int i = 1; i < arr.Length; i++)
    {
        if (arr[i] > max) max = arr[i];
    }
    return max;      // sends the value back to the caller AND exits immediately
}
```

| Part | Meaning |
|---|---|
| `int` | The type of value it gives back. `void` = gives nothing back. |
| `FindMax` | The name. Use PascalCase and a verb: `FindMax`, `IsEven`, `CountVowels`. |
| `(int[] arr)` | Parameters: inputs, each with a type and a name. Can be zero or many. |
| `return max;` | Hand the result back. Code after a `return` doesn't run. |

### Calling a method
```csharp
int[] nums = { 4, 17, 9, 23, 8, 15 };
int biggest = FindMax(nums);                 // store the result
Console.WriteLine(biggest);                  // 23
Console.WriteLine(FindMax(new[] { 3, 1 }));  // or use it directly → 3
```

### `void` methods do something; returning methods compute something
```csharp
void PrintArray(int[] arr)                   // does something (prints), returns nothing
{
    Console.WriteLine("[" + string.Join(", ", arr) + "]");
}

bool IsEven(int x)                           // computes something
{
    return x % 2 == 0;                       // the comparison itself is already a bool
}

// Expression-bodied shorthand for one-line methods:
bool IsOdd(int x) => x % 2 != 0;
```

### Early return: a very common DSA pattern
```csharp
int LinearSearch(int[] arr, int target)
{
    for (int i = 0; i < arr.Length; i++)
    {
        if (arr[i] == target) return i;      // found → leave immediately
    }
    return -1;                               // only reached if never found
}
```
Compare this with Lecture 2: there's no `foundAt` variable and no `break`. `return` does both jobs.

### Multiple parameters, and the same name with different parameters (overloading)
```csharp
int Add(int a, int b) => a + b;
double Add(double a, double b) => a + b;     // same name, different parameter types

Console.WriteLine(Add(2, 3));       // 5   → calls the int version
Console.WriteLine(Add(2.5, 1.5));   // 4.0 → calls the double version
```
⚠️ In top-level `Program.cs`, these are *local functions*, and local functions **can't be overloaded**. The two `Add` lines above only work inside a class, which is exactly the Part B setting. In your top-level code, give them different names, such as `AddInts` and `AddDoubles`.

### Arrays are passed by reference, so a method CAN change them
```csharp
void DoubleAll(int[] arr)
{
    for (int i = 0; i < arr.Length; i++) arr[i] *= 2;
}

void TryChange(int x)
{
    x = 100;          // changes only the method's own copy
}

int[] data = { 1, 2, 3 };
DoubleAll(data);
Console.WriteLine(string.Join(", ", data));  // 2, 4, 6  ← original array changed!

int y = 5;
TryChange(y);
Console.WriteLine(y);                         // 5  ← int was copied, unchanged
```
Why this happens is **value types vs reference types**, the Lecture 5 interview topic. For now, just remember that methods can modify the arrays you pass in.

### Common mistakes
| Mistake | Fix |
|---|---|
| Forgetting `return` in a non-void method | Compiler error "not all code paths return a value". Every path needs a `return`. |
| `int r = PrintArray(nums);` | A `void` method returns nothing, so you can't store its result. |
| Declaring a method *after* a `class` in `Program.cs` | Top-level code (including local methods) must come before any class. |

---

## A2. Strings

### A string is a sequence of `char`s, indexed like an array
```csharp
string word = "level";
Console.WriteLine(word.Length);   // 5
Console.WriteLine(word[0]);       // l     (type: char, written with single quotes 'l')
Console.WriteLine(word[word.Length - 1]);  // l (last character)

for (int i = 0; i < word.Length; i++)
{
    Console.Write(word[i] + " ");  // l e v e l
}
```

| | `string` | `char` |
|---|---|---|
| Quotes | Double: `"a"` | Single: `'a'` |
| Holds | 0 or more characters | Exactly 1 character |

### ⚠️ Strings are IMMUTABLE
```csharp
string s = "hello";
s[0] = 'H';          // ❌ compile error: you can't change a character in place
s = "H" + s.Substring(1);   // ✅ creates a NEW string "Hello"
```

**Why it matters for performance:**
```csharp
string result = "";
for (int i = 0; i < n; i++)
{
    result += i;     // each += copies the WHOLE string into a new one
}
```
Round 1 copies 1 character, round 2 copies 2, and so on up to n. That's 1 + 2 + … + n ≈ **n²/2 copies, so O(n²)**.

**Use `StringBuilder` instead.** It's a resizable buffer, and appending costs O(1) on average.
```csharp
using System.Text;               // at the VERY TOP of Program.cs

var sb = new StringBuilder();
for (int i = 0; i < 5; i++)
{
    sb.Append(i);
}
Console.WriteLine(sb.ToString());   // 01234   → O(n) total
```
> Interview line: *"Strings in .NET are immutable, so concatenating in a loop is O(n²). I use StringBuilder, which is O(n)."*

### Useful string methods
```csharp
string t = "  Hello World  ";
t.Trim();                 // "Hello World"
t.ToLower();              // "  hello world  "
t.Contains("World");      // True
t.IndexOf('o');           // 6  (first position, -1 if missing)
t.Substring(2, 5);        // "Hello" (start index, length)
t.Split(' ');             // array of words (with empty entries from extra spaces)
t.Replace("World", "C#"); // "  Hello C#  "
string.IsNullOrWhiteSpace(t);  // False
```
Each of these returns a **new** string. `t` itself never changes.

### Turning a string into a char array (and back)
```csharp
char[] chars = "hello".ToCharArray();   // now you CAN modify it
chars[0] = 'H';
string back = new string(chars);        // "Hello"
```
This is the standard trick when a problem says "reverse/modify a string in place".

---

## A3. Classic problem: palindrome check

**Problem:** return `true` if a string reads the same forwards and backwards (`"level"`, `"racecar"`).

### Idea: two pointers
Put `left` at the start and `right` at the end. Compare them and move both inward. One mismatch is enough to return false.

```csharp
bool IsPalindrome(string s)
{
    int left = 0, right = s.Length - 1;
    while (left < right)
    {
        if (s[left] != s[right]) return false;   // mismatch → stop early
        left++;
        right--;
    }
    return true;                                 // pointers met, all matched
}
```

### Trace: `"racecar"` (length 7)
| Step | left | right | s[left] | s[right] | Match? |
|---|---|---|---|---|---|
| 1 | 0 | 6 | r | r | ✅ |
| 2 | 1 | 5 | a | a | ✅ |
| 3 | 2 | 4 | c | c | ✅ |
| 4 | 3 | 3 | — | — | `left < right` is false → stop → **true** |

### Trace: `"hello"`
| Step | left | right | s[left] | s[right] | Match? |
|---|---|---|---|---|---|
| 1 | 0 | 4 | h | o | ❌ → **return false** |

### Complexity
- **Time: O(n).** At most n/2 comparisons.
- **Space: O(1).** Only two integer variables, no copy of the string.

### Why not just reverse and compare?
```csharp
bool IsPalindromeEasy(string s) => s == new string(s.Reverse().ToArray());
```
It works, but it builds a **whole reversed copy**, so space is O(n), and it can't stop early. Interviewers want the two-pointer version.

### Edge cases to always think about
- `""` (empty) → true
- `"a"` (one character) → true
- `"ab"` → false
- `"Level"` → false with this code because `'L' != 'l'`. Homework: fix this.

---

## A4. `char` tricks used all over DSA

```csharp
char c = 'g';
char.IsLetter(c);        // True
char.IsDigit('7');       // True
char.IsLetterOrDigit(c); // True
char.IsUpper(c);         // False
char.ToUpper(c);         // 'G'
char.ToLower('G');       // 'g'
```

### chars are numbers underneath
Each `char` has a numeric code: `'a'` = 97, `'b'` = 98, …, `'z'` = 122.
```csharp
int pos = c - 'a';        // 'g' - 'a' = 6  → 'g' is letter #6 (0-based)
char next = (char)(c + 1);// 'h'
int digit = '7' - '0';    // 7  → convert a digit character to its number
```

### Preview: counting letters with an array of 26
```csharp
int[] count = new int[26];
foreach (char ch in "banana")
{
    count[ch - 'a']++;    // 'b'→1, 'a'→0, 'n'→13
}
Console.WriteLine(count[0]);   // 3  (three 'a's)
```
This is the basis of problems like *Valid Anagram*, which comes up again in Lecture 7 (hashing).

### `foreach`: a simpler loop when you don't need the index
```csharp
foreach (char ch in "hello") Console.Write(ch);   // works for strings
foreach (int x in nums) Console.Write(x);         // and arrays
```
Use `for` when you need `i` (two pointers, comparing neighbours). Use `foreach` when you just visit every element.

---

# Part B: Interview – OOP

## B1. Class vs object

- **Class**: a blueprint or type definition. *"Every employee has a name and a salary and can print their pay."*
- **Object (instance)**: one real thing made from the blueprint with `new`. *"Shreya, ₹50,000."*

> ⚠️ **Rule for your `Program.cs`:** all `class` / `interface` declarations must go at the **bottom of the file**, after all top-level code.

```csharp
var e1 = new Employee("Shreya", 50000);
var e2 = new Employee("Rahul", 42000);
e1.PrintPay();     // Shreya: 50000
e2.PrintPay();     // Rahul: 42000
e1.GiveRaise(10);
e1.PrintPay();     // Shreya: 55000.0

class Employee
{
    // Property: public read, set only inside the class
    public string Name { get; }

    // Field: private, the outside world can't touch it directly
    private decimal salary;

    // Constructor: runs once when you call `new`, sets up the object
    public Employee(string name, decimal salary)
    {
        Name = name;
        this.salary = salary;     // `this.salary` = the field; `salary` = the parameter
    }

    // Methods: behaviour
    public void PrintPay() => Console.WriteLine($"{Name}: {salary}");

    public void GiveRaise(decimal percent)
    {
        if (percent <= 0) return;             // the class protects its own rules
        salary += salary * percent / 100;
    }
}
```

### Access modifiers
| Modifier | Who can access |
|---|---|
| `public` | Everyone |
| `private` | Only inside this class (**default** for class members) |
| `protected` | This class + its child classes |
| `internal` | Anything in the same project/assembly (**default** for classes) |
| `protected internal` / `private protected` | Combinations; rarely asked, just know they exist |

### Field vs property
- **Field** (`private decimal salary;`): raw storage. Keep these private.
- **Property** (`public string Name { get; set; }`): looks like a field from outside but is really a pair of get/set methods, so you can add validation later without breaking callers. **Public data should always be a property, never a public field.**

---

## B2. The 4 pillars of OOP

### 1. Encapsulation: bundle data with behaviour, and hide the internals
In `Employee` above, `salary` is private. The only way to change it is `GiveRaise`, which refuses negative raises. The object **protects its own invariants**.
> *"Encapsulation means keeping an object's state private and exposing only controlled operations. In my ERP, an order's status can only change through methods like `Approve()`, never by setting `Status` directly, so invalid transitions are impossible."*

### 2. Abstraction: show *what* it does, hide *how*
Callers use `IEmailSender.SendAsync(to, body)` without knowing whether it's SMTP, SendGrid or a fake in tests.
> *"Abstraction is exposing a simple contract and hiding implementation details, using interfaces and abstract classes."*

### 3. Inheritance: a child class reuses and extends a parent
```csharp
class Manager : Employee
{
    public Manager(string name, decimal salary) : base(name, salary) { }  // call parent constructor
    public void ApproveLeave() => Console.WriteLine($"{Name} approved leave");
}
```
`Manager` gets `Name`, `PrintPay` and `GiveRaise` for free.
- C# allows **one** base class (single inheritance) but **many** interfaces.
- Use inheritance only for true **"is-a"** relationships. *"Prefer composition over inheritance"* is a good line to know: deep inheritance trees become fragile.

### 4. Polymorphism: one call, many behaviours
The same method call does different things depending on the **actual object** at runtime. See B3.

| Pillar | One-liner | C# tool |
|---|---|---|
| Encapsulation | Hide data, expose safe operations | `private` fields, properties, methods |
| Abstraction | Expose *what*, hide *how* | `interface`, `abstract class` |
| Inheritance | Reuse and extend a parent | `class Child : Parent`, `base(...)` |
| Polymorphism | Same call, different behaviour | `virtual`/`abstract` + `override`, interfaces |

---

## B3. Polymorphism in code

```csharp
Shape[] shapes = { new Circle(2), new Square(3), new Circle(1) };

foreach (Shape s in shapes)
{
    s.Describe();          // each prints its OWN area
}

double total = 0;
foreach (Shape s in shapes) total += s.Area();
Console.WriteLine($"Total area: {total:F2}");

abstract class Shape
{
    public abstract double Area();       // no body, every child MUST implement it

    public void Describe()               // shared code that calls the child's Area()
    {
        Console.WriteLine($"{GetType().Name} with area {Area():F2}");
    }
}

class Circle : Shape
{
    private double r;
    public Circle(double r) { this.r = r; }
    public override double Area() => Math.PI * r * r;
}

class Square : Shape
{
    private double side;
    public Square(double side) { this.side = side; }
    public override double Area() => side * side;
}
```
Output:
```
Circle with area 12.57
Square with area 9.00
Circle with area 3.14
Total area: 24.71
```

**Why this is powerful:** the loop doesn't know or care which shapes exist. Add a `Triangle` class tomorrow, and the loop works without a single change. That's the **Open/Closed Principle** (Lecture 4, SOLID).

### The keywords
| Keyword | Where | Meaning |
|---|---|---|
| `virtual` | Parent | "Here's a default; children *may* override it." |
| `abstract` | Parent (in an abstract class) | "No body; children *must* override it." |
| `override` | Child | "Replace the parent's virtual/abstract method." Polymorphic. |
| `new` | Child | "Hide the parent's method with an unrelated one." **Not** polymorphic. |
| `sealed` | Class or override | "No one can inherit / override any further." |

### ⭐ The `new` vs `override` trick question
```csharp
Animal a1 = new Dog();
Animal a2 = new Cat();
a1.Speak();   // "Woof"          ← override: the ACTUAL object (Dog) decides
a2.Speak();   // "Some sound"    ← new: the VARIABLE type (Animal) decides

class Animal
{
    public virtual void Speak() => Console.WriteLine("Some sound");
}
class Dog : Animal
{
    public override void Speak() => Console.WriteLine("Woof");
}
class Cat : Animal
{
    public new void Speak() => Console.WriteLine("Meow");   // hides, doesn't override
}
```
> *"With `override`, the call is resolved at runtime by the actual object type. With `new`, the method is just hidden, so calling it through a base-class reference runs the base version. `new` breaks polymorphism, so I avoid it."*

### Two kinds of polymorphism
| | Compile-time (static) | Runtime (dynamic) |
|---|---|---|
| How | **Overloading**: same name, different parameters | **Overriding**: `virtual`/`abstract` + `override` |
| Decided | By the compiler, from argument types | While running, from the actual object |
| Example | `Add(int,int)` vs `Add(double,double)` | `shape.Area()` |

---

## B4. ⭐ Abstract class vs interface

```csharp
// Interface: a pure contract, "can-do"
interface IPayable
{
    decimal CalculatePay();
}

interface IExportable
{
    string ToCsv();
}

// Abstract class: shared state + shared code + some abstract parts, "is-a"
abstract class Employee : IPayable
{
    public string Name { get; }
    protected Employee(string name) { Name = name; }       // constructor, allowed

    public abstract decimal CalculatePay();                // children decide

    public void PrintPayslip()                             // shared, written once
        => Console.WriteLine($"{Name}: {CalculatePay():C}");
}

class FullTime : Employee, IExportable                     // ONE base class, MANY interfaces
{
    private decimal monthly;
    public FullTime(string name, decimal monthly) : base(name) { this.monthly = monthly; }
    public override decimal CalculatePay() => monthly;
    public string ToCsv() => $"{Name},{monthly}";
}
```

| | Abstract class | Interface |
|---|---|---|
| A class can inherit | **Only one** | **Many** |
| Fields / state | ✅ Yes | ❌ No instance fields |
| Constructors | ✅ Yes | ❌ No |
| Method bodies | ✅ Any | Only *default interface methods* (C# 8+), rarely used |
| Access modifiers | Any (`protected` too) | Members public by default |
| Can be instantiated with `new` | ❌ No | ❌ No |
| Relationship | **"is-a"**: FullTime *is an* Employee | **"can-do"**: *can be* paid, exported, disposed |
| Typical .NET use | Base classes sharing code: `BaseRepository<T>`, `ControllerBase` | Contracts for DI and testing: `IOrderService`, `IDisposable`, `IEnumerable<T>` |

### Model answer (practise saying this)
> "I use an **abstract class** when closely related types share **state and common code**. In our ERP, a `BaseRepository<T>` held the `DbContext` and implemented common CRUD once, and specific repositories only added their own queries.
>
> I use an **interface** for a **contract** that unrelated classes can fulfil, and above all for **dependency injection**. I register `IOrderService` to `OrderService` in ASP.NET Core, controllers depend only on the interface, and in unit tests I swap in a mock.
>
> Also, C# only allows one base class, so when a type needs several capabilities, like being payable *and* exportable, interfaces are the only option. In practice I default to interfaces and use an abstract class only when there's real shared code."

Replace the examples with **real class names from your ERP**. Specific beats generic.

### Likely follow-up questions
| Question | Answer |
|---|---|
| Can an abstract class have a constructor? | Yes. You can't `new` it directly, but child constructors call it with `: base(...)`. |
| Can an abstract class have non-abstract methods? | Yes, that's its main advantage over interfaces. |
| Can you create an object of an interface? | No, only of a class that implements it. A variable can be *typed* as the interface: `IPayable p = new FullTime(...)`. |
| What if two interfaces have the same method name? | Use **explicit interface implementation**: `string IExportable.ToCsv() { ... }` |
| Overloading vs overriding? | Overloading is compile time, same class, different parameters. Overriding is runtime, child class, same signature, `virtual`/`override`. |
| What does `sealed` do? | It prevents inheritance (`sealed class`) or further overriding (`sealed override`). `string` is sealed. |
| Why is multiple inheritance of classes not allowed? | The **diamond problem**: if two parents implement the same method, which one wins? Interfaces avoid this because they (mostly) carry no implementation. |

---

# 🤖 AI corner: What is an LLM?

## The one-sentence answer
> An LLM (Large Language Model) is a neural network trained on huge amounts of text to **predict the next token**. Repeating that prediction in a loop produces whole answers.

## How text generation works
```
Input:  "The capital of France is"
Model scores every possible next token:
    " Paris"    92%
    " a"         3%
    " located"   2%
    ...
Pick " Paris" → append → "The capital of France is Paris"
Predict again → "." → append → ... until an end token
```
It's a loop, just like the ones you write:
```csharp
// Pseudocode: this is literally how generation works
string text = prompt;
while (true)
{
    string next = model.PredictNextToken(text);   // ONE token at a time
    if (next == "<end>") break;
    text += next;
}
```
A **token** is a chunk of text, roughly ¾ of an English word (`"interview"` might be `"inter"` + `"view"`). Tokens are covered properly in Lecture 4.

## 4 facts that explain almost every LLM interview question

### 1. It predicts *likely* text, not *true* text
There's no fact database inside, only patterns learned from text. When it doesn't know something, the most likely-sounding continuation can still be wrong, and it says it just as confidently. This is the root cause of **hallucinations** (Lecture 9).

### 2. Its knowledge is frozen at training time
It knows nothing after its training cutoff and has never seen **your private data**: your ERP's orders, customers or sales. To answer about live or private data, you have to **give it the data** in the prompt, either by:
- **Tool calling**: the model asks your code to fetch data (Lecture 7). Your chatbot does this.
- **RAG**: you search your documents and paste the relevant parts into the prompt (Lecture 13).

### 3. It's stateless
Each API call is independent, and the model doesn't remember the previous one. "Chat memory" is just your app **resending the earlier conversation** each time. That's limited by the **context window**, the maximum number of tokens per call (Lecture 4), and it's why long chats get expensive and slow.

### 4. It's trained in stages
| Stage | What it learns |
|---|---|
| **Pre-training** | Predict the next token on huge amounts of internet text, giving it language and general knowledge |
| **Instruction tuning (SFT)** | Follow instructions, from examples of prompt → good answer |
| **RLHF / preference tuning** | Be helpful, honest and safe, from human ratings of answers |

## Tie it to your chatbot (memorise this)
> "Because an LLM only predicts text and has never seen our ERP data, I never let it answer business questions from its own knowledge. It chooses a **tool**, my C# code fetches the real data **with permission and territory filters applied**, and the LLM only **phrases** the answer.
> **The LLM decides *what* to ask for. My code decides *what it's allowed to see*.**"

## Quick quiz (answers below)
1. Does an LLM "look up" facts?
2. Why does a chatbot "remember" what you said 3 messages ago?
3. Why can't ChatGPT tell you your company's sales?

<details><summary>Answers</summary>

1. No. It predicts likely next tokens from patterns learned in training.
2. The app resends the earlier messages with every request; the model itself is stateless.
3. That data was never in its training set and it has no access to your systems, unless you give it tools or RAG.
</details>

---

# Part C: Story of the day – "Tell me about yourself"

This is the first question in almost every interview. It sets the tone, and it decides what the interviewer asks next. **You steer the interview with it.**

## Structure: Present → Past → Future (60–90 s)

| Part | Time | Content |
|---|---|---|
| **Present** | ~20 s | Current role, years of experience, core stack, what you're focused on now |
| **Past** | ~40 s | 2–3 highlights **with numbers**: what you built and the impact |
| **Future** | ~15 s | What you want next, matching the job you're applying for |

## Template (fill in with your real details)
> "I'm a .NET backend developer with **[2+] years** of experience building **ERP systems** with **ASP.NET Core, SQL Server and EF Core**.
>
> At **[current company]**, I built **[module]**, including a role-based permission system covering **16 areas** and **sales territory rights**, so users only see their own territory's data. I also optimised slow reports with SQL Server indexing, bringing **[report X]** from **[A] seconds to [B] seconds**.
>
> Most recently I've been working on **agentic AI**: I built an AI chatbot on our ERP where the LLM calls **read-only C# tools** that enforce the same permissions, so it answers business questions without ever seeing data the user isn't allowed to see. I'm also building **PharmaOps**, using **[LangGraph / RAG]**.
>
> Earlier, at **C-DAC**, I built real-time status updates with **Socket.io**, and at **Babynama** I worked on **payment integration**.
>
> I'm now looking for a role where I can combine **strong .NET backend engineering** with **building AI agents**, which is why this position stood out to me."

## Do's and don'ts
| ✅ Do | ❌ Don't |
|---|---|
| Lead with your strongest, most relevant work | Start from school or college |
| Use **numbers** (16 areas, X seconds → Y seconds, N users) | Recite your resume line by line |
| Mention things you *want* them to ask about (the chatbot!) | Mention anything you can't explain in depth |
| End by connecting to *this* role | Talk about personal life or hobbies (unless asked) |
| Practise until it sounds natural, not memorised | Go over 2 minutes |

**Pro tip:** every highlight you mention is an invitation. Only mention things you're ready to be grilled on.

---

# 🏠 Homework 3

## Coding (also listed at the top of `HW/Program.cs`)
Write each as a **method**, call it, and print the result:

1. `int CountVowels(string s)` → `CountVowels("interview")` = **4**
   *Hint: loop over chars; check whether `"aeiou".Contains(char.ToLower(c))`.*
2. `string Reverse(string s)` → `"hello"` → `"olleh"`
   *Do it with a loop (or `ToCharArray` + two pointers), not `.Reverse()`.*
3. `bool IsPalindrome(string s)` that **ignores case** → `"Level"` = **True**
   *Hint: compare `char.ToLower(s[left])` and `char.ToLower(s[right])`.*
4. `int SecondLargest(int[] arr)` → `{4, 17, 9, 23, 8, 15}` = **17**, in **one pass**
   *Hint: track `largest` and `second`. A new largest pushes the old largest into `second`. Don't forget numbers that land between the two.*
5. **OOP / polymorphism:**
   - `abstract class Employee` with a `Name` property and `abstract decimal CalculatePay();`
   - `FullTimeEmployee` (monthly salary) and `Contractor` (hours × hourly rate)
   - Put both in one `Employee[]` and print each person's pay in a `foreach` loop
   - Classes go at the **bottom** of `Program.cs`!

**Bonus:** make `IsPalindrome` also ignore spaces and punctuation, so `"A man, a plan, a canal: Panama"` → True. *Hint: skip characters where `!char.IsLetterOrDigit(c)` by moving the pointer.* (This is LeetCode #125.)

## Interview: answer out loud (or write it down)
1. Abstract class vs interface: when would you choose each? Give an example from your ERP.
2. What happens if a child class uses `new` instead of `override`, and you call the method through a base-class variable?
3. Explain the 4 pillars of OOP, with one line and one example each.

## 🤖 AI question (under 60 seconds)
> "An LLM is just next-token prediction. So why can't your ERP chatbot answer *'What were my territory's sales last month?'* without tools, and how does your design solve that?"

## Story
Write your "Tell me about yourself" using the template, **time it** (60–90 s), and paste it in the chat for review.
