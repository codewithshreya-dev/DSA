// HW - In Program.cs, write a program that:

// Stores your name, age and favourite number in variables.
// Prints: Hi, I am ___ and I am ___ years old.
// Prints your age next year (hint: age + 1).
// Prints whether your favourite number is even: favNumber % 2 gives 0 for even numbers.

Console.WriteLine("Hello, World!");
string name = "shreya";
int age = 28;
int favNumber = 5;
Console.WriteLine($"Hi, I am {name} and I am {age} years old.");
Console.WriteLine($"Next year I will be {age + 1}.");
Console.WriteLine($"My favourite number is {favNumber}.");
if(favNumber % 2 == 0){
    Console.WriteLine("fav number is even");
}else{
    Console.WriteLine("fav number is odd");
}
