#region Chapter 2

#region Indices (^) and Ranges (..x)
/*
//var vowels = new[] { 'a', 'e', 'i', 'o', 'u' };
//var lastVowel = vowels[^1];
//var firstTwo = vowels[..2];
//var lastFour = vowels[1..];
//var twoToFour = vowels[2..4];


//Console.WriteLine($"Last Vowel {lastVowel}");
//foreach (var vowel in firstTwo)
//{
//    Console.WriteLine($"First Two {vowel}");
//}

//foreach (var vowel in lastFour)
//{
//    Console.WriteLine($"last one {vowel}");
//}
//foreach (var vowel in twoToFour)
//{
//    Console.WriteLine($"Two to four {vowel}");
//}
 */
#endregion

#region Tuple
/*
//var cardNumber = 12;
//var suite = "spades";

//var cardName = (cardNumber, suite) switch
//{
//    (12, "spades") => "Queen of Spades",
//    (12, "clubs") => "Queen of Clubs"
//};

//Console.WriteLine(cardName);
 */
#endregion

#region Asynchronus Streams yield return
/*
//Normal List will jump straight into GetEvenNumbersWithArray and return everything at once
// Yield return will first go into foreach and then when number is needed will go to the GetEvenNumbersWithYield method for a number that pass the restrictions.
//When to use yield return? When you have a lot of data to process and you need to do something else with the numbers after you receive them. With yield it will increase the calculation speed

//Asynchronus stream is a connection between the awaited GetEvenNumbersWithYield method and awaited foreach to display the numbers.
using System.Security.Cryptography;

var maxNumber = 10000;
var delay = 1000;
var yieldNumbers = GetEvenNumbersWithYield(maxNumber, delay);

await foreach(var number in yieldNumbers)
{
    Console.WriteLine(number);
}

var numbers = GetEvenNumbersWithArray(maxNumber);
foreach (var number in numbers)
{
    Console.WriteLine(number);
}

return;
async IAsyncEnumerable<int> GetEvenNumbersWithYield(int maxNumber, int delay)
{
    for (var i = 0; i < maxNumber; i++)
    {
        if (i % 2 == 0)
        {
            await Task.Delay(delay);
            yield return i;
        }
    }
}

static IEnumerable<int> GetEvenNumbersWithArray(int maxNumber)
{
    var numbers = new List<int>();
    for (var i = 0; i < maxNumber; i++)
    {
        if (i % 2 == 0)
        {
            numbers.Add(i);

        }
    }
    return numbers;
}
 */
#endregion

#region Panda code
/*
Panda p1 = new Panda("Pan Dee");
Panda p2 = new Panda("Pan Dha");
Panda p3 = new Panda("Pan Dh2a");

Console.WriteLine(p1);
Console.WriteLine(p2);
Console.WriteLine(Panda.Population);

public class Panda
{
    public string Name;
    public static int Population;

    public Panda(string n)
    {
        Name = n;
        Population += 1;
    }
}
*/
#endregion

#region Numeric Literals
/*
int x = 127;
long y = 0x7F; // x==y, 0x is hexadecimal

int milion = 1_000_000; // same as 1000000

var b = 0b1010_1011_1100_1101_1110_1111; // 0b is binary

double d = 1.5;
double oneMilion = 1E06; // Real literals can use decimal and/or exponential notation
*/

#endregion

#region Overflow integral types
/*
int a = int.MinValue;
Console.WriteLine(a);
a--;
Console.WriteLine(a);
Console.WriteLine(a == int.MaxValue);


int a = 1_000_000;
int b = 1_000_000;

int c = checked(a * b); //throws out exception when overflow occurs

checked
{
   c = a * b; // checked can be used with braces, checks everything inside
}

// There is C# compiler option to enable always checking integral types of overflow. There need to be added in build setting of the project -> <CheckForOverflowUnderflow>true</CheckForOverflowUnderflow>
*/
#endregion

#region Strings
/*
string a = "\\\\server\\fileshare\\helloworld.cs";
string b = @"\\server\fileshare\helloworld.cs"; //verbatim @

Console.WriteLine(a);
Console.WriteLine(b);


int x = 4;
Console.WriteLine($"A square has {x} sides"); // $ -> interpolated string

string s = $"255 in hex is {byte.MaxValue:X}"; // We can change the formatting by appending the expression with a colon (:) and a format string
Console.WriteLine(s);

bool c = true;
Console.WriteLine($"Binary b is {(c ? 1 : 0)}"); // if colon is needed for another purpose we need to use parenthesis

int line2 = 2;
string s2 = $@"This interpolation spans {
    line2} lines"; //interpolated strings must complete on a single line unless we also specify the verbatim
*/
#endregion

#region Arrays

#region Basics
/*
char[] vowels = new char[5]; // Declare an array of 5 characters

vowels[0] = 'a';
vowels[1] = 'e';
vowels[2] = 'i';
vowels[3] = 'o';
vowels[4] = 'u'; 

Console.WriteLine(vowels[1]); // square brackets index the array accessing a particular element by position

for (int i = 0; i < vowels.Length; i++)
{
    Console.WriteLine(vowels[i]);
}

foreach (var vowel in vowels)
{
    Console.WriteLine(vowel);
}

char[] initializationVowels = ['a', 'e', 'i', 'o', 'u'];

string[] test = new string[1000];
Console.WriteLine(test[500] == null);


Point[] point = new Point[1000];
int x = point[500].X; // 0

Point2[] point2 = new Point2[1000];
//int x2 = point2[500].X; // NullReferenceException, Runtime error

for (int i = 0; i < point2.Length; i++)
{
    point2[i] = new Point2(); // explicitly instantiate 1000 points after instantiating the array
}

int x3 = point2[500].X;
Console.WriteLine(x3);

// Indices

char lastElement = initializationVowels[^1]; //u
char secondToLastElement = initializationVowels[^2]; //o
Console.WriteLine(lastElement);
Console.WriteLine(secondToLastElement);

Index first = 0; // Index type let you do the following
Index last = ^1;

Console.WriteLine(initializationVowels[first]); //a
Console.WriteLine(initializationVowels[last]); //u

//Ranges

char[] firstTwo = vowels[..2];
char[] lastTwo = vowels[3..];
char[] middleOne = vowels[2..3];

foreach (var c in firstTwo)
{
    Console.WriteLine($"First Two: {c}");
}

foreach (var c in lastTwo)
{
    Console.WriteLine($"Last Two: {c}");
}

foreach (var c in middleOne)
{
    Console.WriteLine($"Middle: {c}");
}

char[] lastTwoWithIndex = vowels[^2..];
foreach (var c in lastTwoWithIndex)
{
    Console.WriteLine($"lastTwoWithIndex: {c}");
}

Range twoToThreeRange = 1..3;
Console.WriteLine(vowels[twoToThreeRange]);

public struct Point { public int X, Y; } 

public class Point2 { public int X, Y; }
*/
#endregion

#region Multidimensional
/*
//Rectangular
int[,] matrix = new int[3, 3]; //Rectangular arrays are declared using commas to separate each dimension. This is two-dimensional 3x3 matrix.

for (int i = 0; i < matrix.GetLength(0); i++)
{
    for (int j = 0; j < matrix.GetLength(1); j++)
    {
        matrix[i, j] = i * 3 + j;
        Console.WriteLine(matrix[i,j] + "\t");
    }

    Console.WriteLine();
}

//foreach (var i in matrix.GetLength(0))  We cannot foreach multidimensional arrays because they are not enumerable
//{
     
//}

int[,] matrixExplicit = 
{
    { 0, 1, 2 },
    { 3, 4, 5 },
    { 6, 7, 8 }
};

for (int i = 0; i < matrixExplicit.GetLength(0); i++)
{
    for (int j = 0; j < matrixExplicit.GetLength(1); j++)
    {
        Console.WriteLine(matrixExplicit[i,j]);
    }

    Console.WriteLine();
}

//Jagged

int[][] matrixJagged= new int[3][]; // Jagged arrays are declared using successive square brackets to represent each dimension. This is two-dimensional array for which the outermost dimension is 3

for (int i = 0; i < matrixJagged.Length; i++)
{
    matrixJagged[i] = new int[3]; //create inner array
    for (int j = 0; j < matrixJagged[i].Length; j++)
    {
        matrixJagged[i][j] = i * 6 + 2 * j;
        Console.WriteLine(matrixJagged[i][j]);
    }

    Console.WriteLine();
}

var matrixJaggedExplicit = new[]
{
    new int[] {0, 2, 4},
    new int[] {6, 8, 10},
    new int[] { 12, 14, 16 }
};
*/
#endregion
#endregion

#region Stack (Stos)
/*
//This method is recursive, meaning that it calls itself. Each time the method is entered, a new int is allocated on the stack,
// and each time the method exits, the int is deallocated
static int Factorial(int x)
{
    if (x == 0) return 1;
    return x * Factorial(x - 1);
}
*/
#endregion

#region Heap (Sterta)
/*
using System.Text;

StringBuilder ref1 = new StringBuilder("object1");
Console.WriteLine(ref1);
//The StringBuilder referenced by ref1 is no eligible for Garbage Collector (GC)

StringBuilder ref2 = new StringBuilder("object2");
StringBuilder ref3 = ref2;
//The StringBuilder referenced by ref2 IS NOT yet eligible for GB
Console.WriteLine(ref3);

//Value-type instances (and object references) live wherever the variable was declared.
// If the instance was declared as a field within a class type, or as an array element, that instance lives on heap.
*/
#endregion

#region ref modifier
/*
int x = 8;
Foo(ref x);
Console.WriteLine(x); // x equals 9
void Foo(ref int foo)
{
    foo = foo + 1;
    Console.WriteLine(foo);
}

// ref directly changes x parameter when Foo method changes the value. Without ref x would equal 8.


string a = "Penn";
string b = "Teller";
Console.WriteLine($"{a} {b}");
Swap(ref a, ref b);
Console.WriteLine($"{a} {b}");

void Swap(ref string a, ref string b)
{
    string temp = a;
    a = b; 
    b = temp; //swap via deconstruction would look like (a, b) = (b, a);
}
*/
#endregion

#region out modifier
/*
string a, b;
Split("Clay Van Doren",out a,out b); // we can inline variable declaration with "out" parameter -> Split("Clay Van Doren", out string a, out string b);
Console.WriteLine($"{a}, {b}");
Split("Lavinia Von Valancius", out a, out _);
Console.WriteLine($"{a}, {b}"); // b is still Van Doren, beacuse we discarded b value by "out _" (underscore) symbol.

void Split(string fullName, out string firstName, out string lastName)
{
    int i = fullName.IndexOf(' ');
    firstName = fullName.Substring(0, i);
    lastName = fullName.Substring(i + 1);
}
*/
#endregion

#region  in modifier
/*
int readonlyArgument = 44;
InArgExample(readonlyArgument);
Console.WriteLine(readonlyArgument);     // value is still 44

void InArgExample(in int number)
{
    // Uncomment the following line to see error CS8331
    //number = 19;
}
*/
#endregion

#region params modifier
/*
int total = Sum(1, 2, 3, 4);

Console.WriteLine(total);

int Sum(params int[] ints)
{
    int sum = 0;
    for (int i = 0; i < ints.Length; i++)
    {
        sum += ints[i];
    }
    return sum;
}
*/
#endregion

#region Optional parameters
/*
Foo();
void Foo(int x = 23)
{
    Console.WriteLine(x);
}
*/
#endregion

#region Named arguments
/*
Foo(x: 1, y: 2);
Foo(y:1, x:2);

int a = 0;
Foo(y: ++a, x: --a); //a++ is evaluated first, don't do this!
Foo(1, y:100);
//Foo(y:100,1); // if you mix positional + named, then they must come in the correct position.
void Foo(int x, int y)
{
    Console.WriteLine(x + ", " + y);
}
*/
#endregion

#region Ref Locals and Returns
/*
int[] numbers = new[] { 0, 1, 2, 3, 4 };
ref int refInt = ref numbers[2];

refInt *= 10;

Console.WriteLine(refInt);
Console.WriteLine(numbers[2]);

Example.Main();

public class Example
{ 
    static string x = "Old Value";
    static ref string GetX() => ref x; // this method returns a ref

     public static void Main()
     { 
        string xRef =  GetX();
        xRef = "New Value";
        Console.WriteLine(x);
        ref string xRef2 = ref GetX();
        xRef2 = "New Value";
        Console.WriteLine(x);
     }

     public static ref string Prop => ref x; //No "set" but implicitly writable
     public static ref readonly string Prop2 => ref x; //Prevents modification by while still enabling performance gain of returning by reference.

}
*/
#endregion

#region Null operators

/*
string iAmNull = null;
string iAmNotNull = "ble";
string isItNull = iAmNull ?? "nothing";
Console.WriteLine(isItNull);

iAmNull ??= iAmNotNull;
Console.WriteLine(iAmNull);
iAmNull ??= "ddd";
Console.WriteLine(iAmNull);

System.Text.StringBuilder sb = null;
string s = sb?.ToString();
Console.WriteLine(s);
*/

#endregion

#region Expression Statements
/*
using System.Text;

//531,532,533 are declaration statements
int x,y;
string s;
StringBuilder sb;

x = 1 + 2; // assignment expression
x++; //increment expression
x--; //decrement expression
x = Math.Max(x, 5); //assignment expression
Console.WriteLine(x); //Method call expression
sb = new StringBuilder(); //assignment expression
new StringBuilder(); //object instantiation expression
*/

#endregion

#region Switch statements
/*
using System.Linq.Expressions;

int x = 1;
int cardNumber = 12;
string suite = "heart";
IdentifyType(x);
void IdentifyType(object unknownType)
{
    switch (unknownType)
    {
        case int:
            Console.WriteLine("I am a number");
            break;
        case string:
            Console.WriteLine("I am a string");
            break;
        case bool:
            Console.WriteLine("I am either 0 or 1");
            break;
        //case double:
        //    goto case int; Spodziewałbym się, że zadziała
    }
}

string cardName = cardNumber switch
{
    12 => "Queen",
    13 => "King",
    14 => "Ace",
    _ => "Pip card" // equivalent to default
};

Console.WriteLine(cardName);

string specificCardName = (cardNumber, suite) switch
{
    (12, "spades") => "Queen of spades",
    (12, "heart") => "Queen of hearts",
    _ => "No card"
};
Console.WriteLine(specificCardName);
*/
#endregion

#region Iteration Statements
/*
for(int i = 0,  prevFib = 1, curFib = 1; i<10; i++)
{
    Console.WriteLine(prevFib);
    int newFib = prevFib + curFib;
    prevFib = curFib; curFib = newFib;
}
*/
#endregion

#region Jump Statements
/*
//break
int x = 0;
while (true)
{
    if (x++ > 5)
    {
        Console.WriteLine("x osiagnal wiecej niz 5");
        break;
    }
    Console.WriteLine(x);
}

//continue
for (int i = 0; i < 10; i++)
{
    if (i % 2 == 0)
    {
        continue;
    }
    Console.WriteLine($"Parzysta {i}");
}

//goto
int z = 1;
startLoop:
if (z <= 5)
{
    Console.WriteLine(z + " ");
    z++;
    goto startLoop;
}

//return
Console.WriteLine(AsPercentage(32));
decimal AsPercentage(decimal d)
{
    decimal percentage = d * 100m;
    return percentage;
}

//throw
int? w = null;
if (w == null)
{
    throw new ArgumentNullException();
}
*/
#endregion

#endregion

#region Chapter 3

#region MyRegion



#endregion

#endregion

#region Prepare for interviews

#region Async/Await, Task vs Thread
/*
new Thread(Go).Start();
Go();
void Go()
{
    for (int cycles = 0; cycles < 5; cycles++)
    {
        Console.WriteLine(cycles);
    }
}

bool done = false;
new Thread(GoShareData).Start();
GoShareData();
void GoShareData()
{
    if (!done)
    {
        done = true;
        Console.WriteLine(done); //displayed only once even though called method is called in both threads. Threads share data.
    }
}

//This ilustrates the lack of safety for threads sharing data. If not careful, we can work and change the data with one thread, while the other one works on the unchanged value.
//There is an option to lock() {...} for a thread safety, but this is unadvised
//Best to AVOID SHARE STATE

//Passing data to a Thread
Thread t = new Thread(() => Print("Hello from t!"));
t.Start();

//Accepts many number of arguments
Thread t2 = new Thread(() =>
{
    Print("Hi from t2, im first");
    Print("Hi from t2, im second");
});
t2.Start();
void Print(string message)
{ Console.WriteLine(message); }
//Threads start method also accepts the value. It works, because Threads constructor is overloaded to accept either of two delegates: ThreadStart or ParameterizedThreadStart
Thread t3 = new Thread(PrintObject);
t3.Start("I am added from Start!");


void PrintObject(object messageObj)
{
    string message = messageObj.ToString();
    Console.WriteLine(message);
}

//You need an exception handler (try/catch/finally) on all thread entry methods!
//new Thread(GoWithExceptionHandler).Start();

//void GoWithExceptionHandler()
//{
//    try
//    {
//        for (int cycles = 0; cycles < 5; cycles++)
//        {
//            Console.WriteLine(cycles);
//        }

//        throw null;
//    }
//    catch (Exception e)
//    {
//        Console.WriteLine("I caught the exception: " + e);
//        throw;
//    }

//}
*/
#endregion

#endregion

#region LeetCode

#region Two Sum
/*
//Given an array of integers 'nums' and an integer 'target', return indices of the two numbers such that they add up to 'target'.
//Assume each input would have exactly one solution, and you may not use the same element twice

int[] nums = [2, 7, 11, 15];
int target = 9;
bool found = false;
TwoSum(nums, target);

int[] TwoSum(int[] nums, int target)
{
    var dictionary = new Dictionary<int, int>();

    for (int i = 0; i < nums.Length; i++)
    {
        var complement = target - nums[i];
        if (dictionary.ContainsKey(complement))
        {
            Console.WriteLine("The solution is: [" + dictionary[complement] + "]" + "[" + i + "]");
        }
        dictionary[nums[i]] = i;
    }

    return dictionary.Values.ToArray();
}

//two loops mean this is O(n^2) complexity, lets try to optimize

var dictionary = new Dictionary<int, int>();

for (int i = 0; i < nums.Length; i++)
{
    var complement = target - nums[i];
    if (dictionary.ContainsKey(complement))
    {
        Console.WriteLine("The solution is: [" + dictionary[complement] + "]" + "[" + i + "]");
    }
    dictionary[nums[i]] = i;
}

//this is optimized approach, very nice, didnt think about it
*/
#endregion

#region Palindrome Number
/*
//Given an integer x, return true if x is a palindrome, and false otherwise.

using System.Runtime.InteropServices.JavaScript;

int testcase1 = 12344321;
IsPalindrome(testcase1);
bool IsPalindrome(int x)
{
    var xString = x.ToString();
    var array = new String[xString.Length];

    for (int i = 0, j = xString.Length - 1; i < xString.Length; i++, j--) //two variables in for loop make it easy, additionally we use string being an array
    {
        if (xString[i] != xString[j])
        {
            return false;
        }
    }

    Console.WriteLine("It is a palindrome!");
    return true;
}
*/
#endregion

#region Roman to Integer
//convert Roman to Integer
/*
var roman = "MCMXCIV";
RomanToInt(roman);
int RomanToInt(string roman)
{
    var intResult = 0;
    var dictionary = new Dictionary<char, int>
    {
        { 'I', 1 },
        { 'V', 5 },
        { 'X', 10 },
        { 'L', 50 },
        { 'C', 100 },
        { 'D', 500 },
        { 'M', 1000 }
    };

    //var allowedSets = new Dictionary<string, int>
    //{
    //    { "IV", 4 },
    //    { "IX", 9 },
    //    { "XL", 40 },
    //    { "XC", 90 },
    //    { "CD", 400 },
    //    { "CM", 900 }
    //};

    var hashSet = new HashSet<(char, char)>
    {
        ('I','V'),
        ('I','X'),
        ('X','L'),
        ('X','C'),
        ('C','D'),
        ('C','M')
    };


    for (int i = 0; i < roman.Length; i++)
    {
        //if (i != roman.Length - 1 && allowedSets.TryGetValue(string.Concat(roman[i], roman[i + 1]), out int value))
        //{
        //    intResult += value;
        //    i++;
        //}
        if (i != roman.Length -1 && hashSet.Contains((roman[i], roman[i+1])))
        {
            intResult += dictionary[roman[i + 1]] - dictionary[roman[i]];
            i++;
        }
        else
        {
            intResult += dictionary[roman[i]];
        }
        
    }

    Console.WriteLine("Converted value equals: " + intResult);
    return intResult;
}
*/
#endregion

#region Longest Common Prefix

//Write a function to find the longest common prefix string amongst an array of strings.
//If there is no common prefix, return an empty string "".

string[] strs = ["reflower", "flow", "flight"];
LongestCommonPrefix(strs);

string LongestCommonPrefix(string[] strs)
{

    string commonPrefix = "";
    if (strs.Length == 1)
    {
        return strs[0];
    }
    for (int i = 0; i < strs.Length - 1; i++)
    {
        for (int j = 0; j < strs[0].Length; j++)
        {
            if (i != 0 && commonPrefix != "")
            {
                while (strs[i + 1].StartsWith(commonPrefix) != true)
                {
                    commonPrefix = commonPrefix.Remove(commonPrefix.Length - 1);
                }

                break;

            }

            if(j < strs[i].Length && j < strs[i + 1].Length && strs[i][j] == strs[i + 1][j])
            {
                commonPrefix += strs[i][j];
            }
            else
            {
                break;
            }


        }
    }

    Console.WriteLine(commonPrefix);
    return commonPrefix;
}

#endregion

#endregion