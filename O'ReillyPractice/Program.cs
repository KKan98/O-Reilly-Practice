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
/*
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
*/
#endregion

#region Valid Parentheses
/*
//Given a string s containing just the characters '(', ')', '{', '}', '[' and ']', determine if the input string is valid.
//An input string is valid if:
//1. Open brackets must be closed by the same type of brackets.
//2. Open brackets must be closed in the correct order.
//3. Every close bracket has a corresponding open bracket of the same type.
string s = "{{{[[[()[][][]]]]}}}";
IsValid(s);

bool IsValid(string s)
{
    if (s.Length % 2 != 0)
    {
        return false;
    }

    var parenthesesChar = new HashSet<(char, char)>
    {
        ('(',')'),
        ('{','}'),
        ('[',']')
    };

    var openingBrackets = new HashSet<char>
    {
        ('('),
        ('{'),
        ('[')
    };

    var stack = new Stack<char>();

    for (int i = 0; i < s.Length; i ++)
    {
        if (openingBrackets.Contains(s[i]))
        {
            stack.Push(s[i]);
        }
        else
        {
            if (stack.Count == 0) return false;
            var x = stack.Pop();
            if (!parenthesesChar.Contains((x, s[i])))
            {
                Console.WriteLine("False!");
                return false;
            }
        }
    }

    if (stack.Count != 0)
    {
        Console.WriteLine("False!");
        return false;
    }
    Console.WriteLine("True!");
    return true;
}
*/
#endregion

#region Merge Two Sorted Lists
/*
//You are given the heads of two sorted linked lists list1 and list2.
//Merge the two lists into one sorted list. The list should be made by splicing together the nodes of the first two lists.
//Return the head of the merged linked list.

var node1 = new ListNode(4);
var node2 = new ListNode(2, node1);
var node3 = new ListNode(1, node2);

var node4 = new ListNode(4);
var node5 = new ListNode(3, node4);
var node6 = new ListNode(1, node5);

MergeTwoLists(node6, node3);

ListNode MergeTwoLists(ListNode list1, ListNode list2)
{
    ListNode head = new ListNode();
    var current = head;
    //praca z referencją do obiektu, head to nasz start na dummy data, ponieważ nie wiemy, który node to początek. Current się zmienia, zmieniając również swoją referencję, head jednak wciąż zostaje w położeniu startowym.
    //działa to, ponieważ head i current od początku mają wspólną referencję.

    while (list1 != null && list2 != null)
    {
        if (list1.val < list2.val)
        {
            current.next = list1;
            list1 = list1.next;
        }
        else
        {
            current.next = list2;
            list2 = list2.next;                 
        }
        current = current.next;
    }

    current.next = list1 ?? list2;
    return head.next;
}


public class ListNode
{
    public int val;
    public ListNode next;
    public ListNode(int val = 0, ListNode next = null)
    {
        this.val = val;
        this.next = next;
    }
}

*/
#endregion

#region Remove Duplicates from Sorted Array
/*
//Given an integer array nums sorted in non-decreasing order, remove the duplicates in-place such that each unique element appears only once. The relative order of the elements should be kept the same. Then return the number of unique elements in nums.
//Consider the number of unique elements of nums to be k, to get accepted, you need to do the following things:
//Change the array nums such that the first k elements of nums contain the unique elements in the order they were present in nums initially. The remaining elements of nums are not important as well as the size of nums.
//Return k.

int[] nums = [0, 0, 1, 1, 1, 2, 2, 3, 3, 4];
RemoveDuplicates(nums);


int RemoveDuplicates(int[] nums)
{
    int j = 0;
    for (int i = 1; i < nums.Length; i++)
    {
        if (nums[i] != nums[j])
        {
            j++;
            nums[j] = nums[i];
        }
    }

    return j + 1;
}
*/
#endregion

#region Remove Element
/*
//Given an integer array nums and an integer val, remove all occurrences of val in nums in-place. The order of the elements may be changed. Then return the number of elements in nums which are not equal to val.
//Consider the number of elements in nums which are not equal to val be k, to get accepted, you need to do the following things:

//- Change the array nums such that the first k elements of nums contain the elements which are not equal to val. The remaining elements of nums are not important as well as the size of nums.
//- Return k.

int[] nums = [0, 1, 2, 2, 3, 0, 4, 2];
int val = 2;
RemoveElement(nums, val);

int RemoveElement(int[] nums, int val)
{
    int j = 0;
    for (int i = nums.Length - 1; j <= i;)
    {
        if (nums[i] == val)
        {
            i--;
            continue;
        }

        if (nums[j] == val)
        {
            nums[j] = nums[i];
            i--;
        }
        j++;
    }

    return j;
}
*/
#endregion

#region Find the Index of the First Occurrence in a String
/*
string haystack = "abxabcabcaby", needle = "abcaby";
StrStr(haystack, needle);
int StrStr(string haystack, string needle)
{
    #region Solution 1 with build-in method

    //try
    // //{
    // //    return haystack.IndexOf(needle); //Just use IndexOf
    // //}
    // //catch (Exception e)
    // //{
    // //    return -1;
    // //}

    #endregion

    #region Solution 2, my implementation of brute force

    //if (needle.Length > haystack.Length)
    //{
    //    return -1;
    //}
    //for (int i = 0; i < haystack.Length; i++)
    //{
    //    if (haystack[i] == needle[0])
    //    {
    //        if (needle.Length == 1)
    //        {
    //            return i;
    //        }
    //        for (int j = 1; j < needle.Length; j++)
    //        {
    //            if (haystack.Length > i+j && needle[j] == haystack[i+j])
    //            {
    //                if (j == needle.Length - 1)
    //                {
    //                    return i;
    //                }
    //            }
    //            else
    //            {
    //                break;
    //            }
    //        }
    //    }
    //}
    //return -1;

    #endregion

    #region Soluton 3, Largest Prefix Suffix (LSP) + Knuth-Morrisa-Pratta (KPM) algorithm

    var lsp = Lsp(needle);
    for (int i = 0, j = 0; i < haystack.Length;)
    {
        if (haystack[i] == needle[j])
        {
            i++;
            j++;
        }
        else if (j > 0)
        {
            j = lsp[j - 1];
        }
        else
        {
            i++;
        }

        if (j == needle.Length)
        {
            return i - j;
        }
    }

    #endregion

    return -1;
}

int[] Lsp(string needle)
{
    int[] lsp = new int[needle.Length];

    for (int len = 0, i = 1; i < needle.Length;)
    {
        if (needle[i] == needle[len])
        {
            len++;
            lsp[i] = len;
            i++;
        }
        else if(len > 0)
        {
            len = lsp[len - 1];
        }
        else
        {
            i++;
        }
    }

    return lsp;
}
*/
#endregion

#region Search Insert Postition
/*
//Given a sorted array of distinct integers and a target value, return the index if the target is found. If not, return the index where it would be if it were inserted in order.

//You must write an algorithm with O(log n) runtime complexity.

int[] nums = [1,3,5,6];
int target = 4;
SearchInsert(nums, target);
int SearchInsert(int[] nums, int target)
{
    //easy brute force
    if (nums.Contains(target))
    {
        return Array.IndexOf(nums,target);
    }


    int i = 0;
    while (i < nums.Length && nums[i] < target)
    {
        i++;
    }

    return i;
    //Binary Search
    int left = 0;
    int right = nums.Length - 1;
    while (left <= right)
    {
        int mid = (left + right) / 2;
        if (target > nums[mid])
        {
            left = mid + 1;
        }
        else if (target < nums[mid])
        {
            right = mid - 1;
        }
        else
        {
            return mid;
        }
    }

    return left;
}
*/
#endregion

#region Length of Last Word
/*
//Given a string s consisting of words and spaces, return the length of the last word in the string.

//A word is a maximal substring consisting of non-space characters only.

string s = "a";
LengthOfLastWord(s);
int LengthOfLastWord(string s)
{
    string lastWord = String.Empty;
    for (int i = s.Length - 1; i >= 0; i--)
    {
        while (i >= 0 && !string.IsNullOrWhiteSpace(s[i].ToString()))
        {
            lastWord += s[i];
            i--;
        }

        if (lastWord != string.Empty)
        {
            return lastWord.Length;
        }
    }

    return 0;
}
*/
#endregion

#region Plus One
/*
//You are given a large integer represented as an integer array digits, where each digits[i] is the ith digit of the integer. The digits are ordered from most significant to least significant in left-to-right order. The large integer does not contain any leading 0's.
//Increment the large integer by one and return the resulting array of digits.You are given a large integer represented as an integer array digits, where each digits[i] is the ith digit of the integer. The digits are ordered from most significant to least significant in left-to-right order. The large integer does not contain any leading 0's.

//Increment the large integer by one and return the resulting array of digits.

int[] digits = [2,9,9,9];
PlusOne(digits);

int[] PlusOne(int[] digits)
{
    int i = digits.Length - 1;
    if (digits[i] != 9)
    {
        digits[i] += 1;
        return digits;
    }

    int z = digits.Length -1;
    while (z > -1 && digits[z] == 9)
    {
        digits[z] = 0;
        if (z == 0)
        {
            digits[z] = 1;
            int[] biggerDigits = new int[digits.Length + 1];
            //Array.Copy(digits, 0, biggerDigits, 1, digits.Length); look at this puppy, array copy jak ci się nie chce robić petli
            for (int k = 0; k < digits.Length; k++)
            {
                biggerDigits[k] = digits[k];
            }
            return biggerDigits;
        }
        z--;
    }

    digits[z] += 1;

    return digits;
}
*/
#endregion

#region Add Binary
/*
//Given two binary strings a and b, return their sum as a binary string
using System.Numerics;
using System.Text;

string a = "1010";
string b = "1011";
AddBinary(a, b);

string AddBinary(string a, string b)
{
    //Brute Force
    BigInteger aValue = 0;
    BigInteger bValue = 0;
    BigInteger aBinaryValue = 1;
    BigInteger bBinaryValue = 1;
    int i = a.Length -1;
    while (i >= 0)
    {
        if (a[i] == '1')
        {
            aValue += aBinaryValue;
        }
        aBinaryValue *= 2;
        i--;
    }

    int j = b.Length - 1;
    while (j >= 0)
    {
        if (b[j] == '1')
        {
            bValue += bBinaryValue;
        }
        bBinaryValue *= 2;
        j--;
    }
    var sum = aValue + bValue;
    if (sum == 0)
    {
        return "0";
    }

    string result = String.Empty;

    while (sum > 0)
    {
        result = (sum % 2) + result;
        sum /= 2;
    }

    return result;

    //Binary addition
    StringBuilder result = new StringBuilder();
    int i = a.Length - 1;
    int j = b.Length - 1;
    int carry = 0;
    int sum;

    while (i >= 0 || j >= 0 || carry > 0)
    {
        sum = carry;
        if (i >= 0 && a[i] == '1')
        {
            sum++;
        }

        if (j >= 0 && b[j] == '1')
        {
            sum++;
        }

        result.Insert(0, (sum % 2).ToString());
        carry /= 2;
        if (sum > 1)
        {
            carry++;
        }
        i--;
        j--;
    }
    return result.ToString();
}
    */
#endregion

#region Sqrt(x)
/*
int x = 8;
MySqrt(x);

//Given a non-negative integer x, return the square root of x rounded down to the nearest integer. The returned integer should be non-negative as well.
//You must not use any built-in exponent function or operator.

int MySqrt(int x)
{
//Brute Force
//long i = 1;
//while (i*i <= x)
//{
//    i++;
//}

//return (int)(i - 1);

//Binary Search
if (x < 2)
{
    return x;
}
int l = 0;
int r = x;
while (l <= r)
{
    var mid = (l + r) / 2;

    if (mid < x / mid)
    {
        l = mid + 1;
    }
    else if (mid > x / mid)
    {
        r = mid - 1;
    }
    else
    {
        return mid;
    }
}

return r;

}
*/
#endregion

#region Climbing Stairs
/*
//You are climbing a staircase. It takes n steps to reach the top.

//Each time you can either climb 1 or 2 steps. In how many distinct ways can you climb to the top?

int n = 6;
int prev = 2;
int prev2 = 1;
int total = 0;
ClimbStairs(n);
NaiveRecursive(n);

int ClimbStairs(int n)
{
    //Fibonacci sequence
    if (n == 1) return prev2;
    if (n == 2) return prev;
    int i = 3;
    while (i <= n)
    {
        total = prev + prev2;
        prev2 = prev;
        prev = total;
        i++;
    }

    return total;
}

int NaiveRecursive(int n)
{
    if (n == 1) return prev2;
    if (n == 2) return prev;
    return NaiveRecursive(n - 1) + NaiveRecursive(n - 2);
}
*/
#endregion

#region Simplify Path
/*
//You are given an absolute path for a Unix-style file system, which always begins with a slash '/'. Your task is to transform this absolute path into its simplified canonical path.

using System.Collections;
using System.Text;

string path = "/a/./b/../../c/";
SimplifyPath(path);

string SimplifyPath(string path)
{
    string[] simplifyPath = path.Split('/').Select(x => x).Where(x => x != "." && x != "").ToArray();
    Stack stack = new Stack();
    StringBuilder result = new StringBuilder();

    for (int i = 0; i < simplifyPath.Length; i++)
    {
        if (simplifyPath[i] == "..")
        {
            if (stack.Count == 0)
            {
                continue;
            }

            stack.Pop();
            continue;
        }
        stack.Push(simplifyPath[i]);
    }

    while (stack.Count > 0)
    {
        result.Insert(0, "/" + stack.Pop());
    }
    
    return result.ToString() == "" ? "/" : result.ToString();
}
*/
#endregion

#region Remove Duplicates from Sorted List
/*
//Given the head of a sorted linked list, delete all duplicates such that each element appears only once. Return the linked list sorted as well.

ListNode a = new ListNode(2);
ListNode b = new ListNode(2,a);
ListNode c = new ListNode(2,b);
ListNode d = new ListNode(2,c);
ListNode e = new ListNode(2,d);
ListNode f = new ListNode(1,e);

DeleteDuplicates(f);

ListNode DeleteDuplicates(ListNode head)
{
    ListNode tail = head;
    var current = head;

    while (current != null)
    {
        if (current.val == tail.val)
        {
            if (current.next == null)
            {
                tail.next = null;
            }
            current = current.next;
            continue;
        }


        tail.next = current;
        tail = current;
        current = current.next;
    }

    return head;
}



public class ListNode
{
    public int val;
    public ListNode next;
    public ListNode(int val = 0, ListNode next = null)
    {
        this.val = val;
        this.next = next;
    }
}
*/
#endregion

#region Merge Sorted Array
/*
//You are given two integer arrays nums1 and nums2, sorted in non-decreasing order, and two integers m and n, representing the number of elements in nums1 and nums2 respectively.
// Merge nums1 and nums2 into a single array sorted in non-decreasing order.

int[] nums1 = [0, 0, 3, 0, 0, 0, 0, 0, 0];
int[] nums2 = [-1, 1, 1, 1, 2, 3];
int m = 3;
int n = 6;
Merge(nums1, m, nums2, n);
void Merge(int[] nums1, int m, int[] nums2, int n)
{
    int i = m - 1;   
    int j = n - 1;         
    int k = m + n - 1;     

    while (j >= 0)
    {
        if (i >= 0 && nums1[i] > nums2[j])
        {
            nums1[k--] = nums1[i--];
        }
        else
        {
            nums1[k--] = nums2[j--];
        }
    }
}
*/
#endregion

#region Binary Tree Inorder Traversal
/*
//Given the root of a binary tree, return the inorder traversal of its nodes' values.
using System.Collections;
using System.Reflection.Metadata;

var a = new TreeNode(9);
var b = new TreeNode(8, a);
var c = new TreeNode(3, null, b);
var d = new TreeNode(7);
var e = new TreeNode(6);
var f = new TreeNode(5, e, d);
var g = new TreeNode(4);
var h = new TreeNode(2, g, f);
var i = new TreeNode(1, h, c);
IList<int> inorderTraversalList = new List<int>();
InorderTraversal(i);

IList<int> InorderTraversal(TreeNode root)
{
    if (root == null) return inorderTraversalList;
    InorderTraversal(root.left);
    inorderTraversalList.Add(root.val);
    InorderTraversal(root.right);
    return inorderTraversalList;
}

//Definition for a binary tree node.
public class TreeNode
{
    public int val;
    public TreeNode left;
    public TreeNode right;
    public TreeNode(int val = 0, TreeNode left = null, TreeNode right = null)
    {
        this.val = val;
        this.left = left;
        this.right = right;
    }
}
*/
#endregion

#region Same Tree
/*
//Given the roots of two binary trees p and q, write a function to check if they are the same or not.
// Two binary trees are considered the same if they are structurally identical, and the nodes have the same value.

var a = new TreeNode(2);
var c = new TreeNode(2);
var b = new TreeNode(1, c);

var d = new TreeNode(3);
var e = new TreeNode(2);
var f = new TreeNode(1, null, e);
IsSameTree(b, f);
return;

bool IsSameTree(TreeNode p, TreeNode q)
{
    if (p == null && q == null) return true;
    if (p == null || q == null || p.val != q.val) return false;
    return IsSameTree(p.left, q.left) && IsSameTree(p.right, q.right);
}

//Definition for a binary tree node.
public class TreeNode
{
    public int val;
    public TreeNode left;
    public TreeNode right;
    public TreeNode(int val = 0, TreeNode left = null, TreeNode right = null)
    {
        this.val = val;
        this.left = left;
        this.right = right;
    }
}
*/
#endregion

#region Symetric Tree
/*
//Given the root of a binary tree, check whether it is a mirror of itself (i.e., symmetric around its center).
using System.ComponentModel.Design.Serialization;

var a = new TreeNode(3);
var c = new TreeNode(4);
var b = new TreeNode(2,c,a);
var d = new TreeNode(2, a,c);
var e = new TreeNode(1, d, b);
IsSymetric(e);
return;

bool IsSymetric(TreeNode root)
{
    return IsMirror(root.left, root.right);

    bool IsMirror(TreeNode left, TreeNode right)
    {
        if ((left == null && right != null) || (left != null && right == null)) return false;
        if (left == null && right == null) return true;
        if (left.val != right.val) return false;
        return IsMirror(left.left, right.right) && IsMirror(left.right, right.left);
    }
}

//Definition for a binary tree node.
public class TreeNode
{
    public int val;
    public TreeNode left;
    public TreeNode right;
    public TreeNode(int val = 0, TreeNode left = null, TreeNode right = null)
    {
        this.val = val;
        this.left = left;
        this.right = right;
    }
}
*/
#endregion

#region Maximum depth of binary tree
/*
var a = new TreeNode(3);
var c = new TreeNode(4);
var b = new TreeNode(2, c, a);
var d = new TreeNode(2, a, c);
var e = new TreeNode(1, d, b);
MaxDepth(e);
return;
//DFS, Depth-First Search, LEARN!!!!
int MaxDepth(TreeNode root)
{
    if (root == null) return 0;
    return 1 + Math.Max(MaxDepth(root.left), MaxDepth(root.right));
}

//Definition for a binary tree node.
public class TreeNode
{
    public int val;
    public TreeNode left;
    public TreeNode right;
    public TreeNode(int val = 0, TreeNode left = null, TreeNode right = null)
    {
        this.val = val;
        this.left = left;
        this.right = right;
    }
}
*/
#endregion

#region Convert Sorted Array to Binary Search Tree
/*
int[] nums = [-10, -3, 0, 5, 9];
var result = SortedArrayToBST(nums);
return;

TreeNode SortedArrayToBST(int[] nums)
{
    return CreateTree(nums, 0, nums.Length - 1);
    TreeNode CreateTree(int[] nums, int start, int end)
    {
        if (start > end) return null;
        int middle = (start + end) / 2;
        TreeNode node = new TreeNode(nums[middle]);
        node.left = CreateTree(nums, start, middle - 1);
        node.right = CreateTree(nums, middle + 1, end);
        return node;
    }
}
public class TreeNode
{
    public int val;
    public TreeNode left;
    public TreeNode right;
    public TreeNode(int val = 0, TreeNode left = null, TreeNode right = null)
    {
        this.val = val;
        this.left = left;
        this.right = right;
    }
}
*/
#endregion

#region Balanced Binary Tree
/*
var a = new TreeNode(4);
var c = new TreeNode(3,a);
var b = new TreeNode(2,c);
var d = new TreeNode(4);
var e = new TreeNode(3, null, d);
var f = new TreeNode(2, null, e);
var g = new TreeNode(1, b, f);
var isBalanced = true;
var result = IsBalanced(g);
return;
        
bool IsBalanced(TreeNode root)
{
    if (root == null) return isBalanced;
    Depth(root);
    return isBalanced;

    int Depth(TreeNode root)
    {
        if (root == null) return 0;
        int left = Depth(root.left);
        int right = Depth(root.right);
        if (Math.Abs(left - right) > 1) isBalanced = false;
        return 1 + Math.Max(left, right);
    }
}

public class TreeNode
{
    public int val;
    public TreeNode left;
    public TreeNode right;
    public TreeNode(int val = 0, TreeNode left = null, TreeNode right = null)
    {
        this.val = val;
        this.left = left;
        this.right = right;
    }
}
*/
#endregion

#region Minimal Depth of Binary Tree
/*
var a = new TreeNode(7);
var c = new TreeNode(15, null, a);
var b = new TreeNode(20, null, c);
var d = new TreeNode(9, null, b);
var g = new TreeNode(3, null, d);
Queue<TreeNode> queue = new Queue<TreeNode>();
int depth = 1;
var x = MindDepthRecursive(g);
return x;
int MindDepthRecursive(TreeNode root)
{
    //Recursive DFS
    if (root == null) return 0;
    if (root.left == null) return 1 + MindDepthRecursive(root.right);
    if (root.right == null) return 1 + MindDepthRecursive(root.left);
    return 1 + Math.Min(MindDepthRecursive(root.left), MindDepthRecursive(root.right));
}
int MinDepth(TreeNode root)
{
    //BFS, Breadth-First-Search
    if (root == null) return 0;
    queue.Enqueue(root);
    while (queue.Count != 0)
    {
        int length = queue.Count;
        for (int i = 0; i < length; i++) 
        {
            TreeNode node = queue.Dequeue();
            if (node.left == null && node.right == null)
            {
                return depth;
            }
            if (node.left != null)
            {
                queue.Enqueue(node.left);
            }

            if (node.right != null)
            {
                queue.Enqueue(node.right);
            }
        }
        depth++;
    }
    return depth;
}
public class TreeNode
{
    public int val;
    public TreeNode left;
    public TreeNode right;
    public TreeNode(int val = 0, TreeNode left = null, TreeNode right = null)
    {
        this.val = val;
        this.left = left;
        this.right = right;
    }
}
*/
#endregion

#region Path Sum
/*
var a = new TreeNode(3);
var c = new TreeNode(2);
var b = new TreeNode(1, a, c);
var d = new TreeNode(4);
var g = new TreeNode(5, b, d);
int targetSum = 9;
var x = HasPathSum(g, targetSum);
return;

bool HasPathSum(TreeNode root, int targetSum)
{
    if (root == null) return false;
    targetSum -= root.val;
    if (targetSum == 0 && root.left == null && root.right == null) return true;
    return HasPathSum(root.left, targetSum) || HasPathSum(root.right, targetSum);
}
public class TreeNode
{
    public int val;
    public TreeNode left;
    public TreeNode right;
    public TreeNode(int val = 0, TreeNode left = null, TreeNode right = null)
    {
        this.val = val;
        this.left = left;
        this.right = right;
    }
}
*/
#endregion

#region Path Sum II
/*
var a = new TreeNode(3);
var c = new TreeNode(2);
var b = new TreeNode(1, a, c);
var d = new TreeNode(4);
var g = new TreeNode(5, b, d);
int targetSum = 9;
IList<int> valid = new List<int>();
IList<IList<int>> result = new List<IList<int>>();
var x = PathSum(g, targetSum);
return;

IList<IList<int>> PathSum(TreeNode root, int targetSum)
{
    if (root == null) return result;
    targetSum -= root.val;
    valid.Add(root.val);
    if (targetSum == 0 && root.left == null && root.right == null) result.Add(new List<int>(valid));
    PathSum(root.left, targetSum);
    PathSum(root.right, targetSum);
    valid.RemoveAt(valid.Count - 1);
    return result;
}
public class TreeNode
{
    public int val;
    public TreeNode left;
    public TreeNode right;
    public TreeNode(int val = 0, TreeNode left = null, TreeNode right = null)
    {
        this.val = val;
        this.left = left;
        this.right = right;
    }
}
*/
#endregion

#region Pascals Triangle
/*
int numRows = 5;
IList<IList<int>> result = new List<IList<int>>();
Generate(numRows);
IList<IList<int>> Generate(int numRows)
{
    for (int i = 0; i < numRows; i++)
    {
        IList<int> row = new List<int>();
        for (int j = 0; j <= i; j++)
        {

            if (j == 0 || j == i)
            {
                row.Add(1);
            }
            else
            {
                row.Add(result[i - 1][j - 1] + result[i - 1][j]);
            }
        }
        result.Add(row);
    }
    return result;
}
*/
#endregion

#region Best Time to Buy and Sell Stock
/*
//time-complexity: O(n), we always go the full array, space-complexity O(1), we return only profit
int[] prices = [1, 2];
MaxProfit(prices);

int MaxProfit(int[] prices)
{
    int sell = 0;
    int profit = 0;

    for (int i = prices.Length - 1; i >= 1; i--)
    {
        if (prices[i] > sell)
        {
            sell = prices[i];
        }

        if (sell - prices[i - 1] > profit)
        {
            profit = sell - prices[i - 1];
        }

    }
    return profit;
}
*/
#endregion

#region MyRegion
/*
string s = ",,,,,,,,,,,,acva";
bool x = IsPalindrome(s);
return;

bool IsPalindrome(string s)
{
    s = s.ToLower();
    for (int i = 0, j = s.Length - 1; i < s.Length - 1;)
    {
        if (!char.IsAsciiLetterOrDigit(s[i]))
        {
            i++;
            continue;
        }

        if (!char.IsAsciiLetterOrDigit(s[j]))
        {
            j--;
            continue;
        }
        if (s[i] != s[j]) return false;
        i++;
        j--;
    }
    return true;
}
*/
#endregion

#region Single Number
/*
int[] nums = [1, 1, 2, 3, 4, 5, 4, 5, 3, -1, 2];
SingleNumber(nums);

int SingleNumber(int[] nums)
{
    List<int> numsList = new List<int>(nums);
    for (int i = 0; i < nums.Length; i++)
    {
        if (numsList.Count(x => x == nums[i]) > 1)
        {
            numsList.RemoveAll(x => x == nums[i]);
        }
        else
        {
            return numsList[0];
        }
    }

    return 0;
}
*/
#endregion

#region Linked List Cycle
/*
//TC: O(n) SC: O(1)
var node1 = new ListNode(4);
var node2 = new ListNode(0, node1);
var node3 = new ListNode(2, node2);
var node8 = new ListNode(3, node3);

var node4 = new ListNode(-4);
var node5 = new ListNode(0, node4);
var node6 = new ListNode(2, node5);
var node7 = new ListNode(3, node6);
node4.next = node6;
HasCycle(node7);

bool HasCycle(ListNode head)
{
    ListNode hare = head;
    ListNode tortoise = head;
    if (head == null) return false;
    while (hare != null && hare.next != null)
    {
        tortoise = tortoise.next;
        hare = hare.next;
        hare = hare.next;

        if (hare == tortoise)
        {
            return true;
        }
    }

    return false;    
}

public class ListNode
{
    public int val;
    public ListNode next;
    public ListNode(int val = 0, ListNode next = null)
    {
        this.val = val;
        this.next = next;
    }
}
*/
#endregion

#region Binary Tree Preorder Traversal
/*
var d = new TreeNode(6);
var e = new TreeNode(5);
var f = new TreeNode(4, e, d);
var a = new TreeNode(3);
var b = new TreeNode(2, a, f);
var c = new TreeNode(1,b);
Stack<TreeNode> stack = new Stack<TreeNode>();
List<int> result = new List<int>();
var x = PreorderTraversal(c);
return; 

IList<int> PreorderTraversal(TreeNode root)
{
    if (root != null) result.Add(root.val);
    else return result;
    if (root.right != null) stack.Push(root.right);
    if (root.left != null) stack.Push(root.left);
    if (stack.Count > 0) PreorderTraversal(stack.Pop());
    return result;
}

public class TreeNode
{
    public int val;
    public TreeNode left;
    public TreeNode right;
    public TreeNode(int val = 0, TreeNode left = null, TreeNode right = null)
    {
        this.val = val;
        this.left = left;
        this.right = right;
    }
}
*/
#endregion

#region Binary Tree Postorder Traversal
/*
var d = new TreeNode(6);
var e = new TreeNode(5);
var f = new TreeNode(4, e, d);
var a = new TreeNode(3);
var b = new TreeNode(2, a, f);
var c = new TreeNode(1, b);
Stack<TreeNode> stack = new Stack<TreeNode>();
List<int> result = new List<int>();
TreeNode lastVisited = null;
var x = PostorderTraversal(c);
return;

IList<int> PostorderTraversal(TreeNode root)
{
    TreeNode current = root;
    while (stack.Count > 0 || current != null)
    {
        if (current != null)
        {
            stack.Push(current);
            current = current.left;
        }
        else
        {
            TreeNode peekNode = stack.Peek();
            if (peekNode.right != null && lastVisited != peekNode.right)
            {
                current = peekNode.right;
            }
            else
            {
                result.Add(peekNode.val);
                lastVisited = stack.Pop();
            }
        }

    }

    return result;
}

public class TreeNode
{
    public int val;
    public TreeNode left;
    public TreeNode right;
    public TreeNode(int val = 0, TreeNode left = null, TreeNode right = null)
    {
        this.val = val;
        this.left = left;
        this.right = right;
    }
}
*/
#endregion

#region Intersection of Two Linked Lists
/*
var c3 = new ListNode(5);
var c2 = new ListNode(4, c3);
var c1 = new ListNode(8, c2);
var b3 = new ListNode(1, c1);
var b2 = new ListNode(6, b3);
var b1 = new ListNode(5, b2);
var a2 = new ListNode(1, c1);
var a1 = new ListNode(4, a2);
GetIntersectionNode(a1, b1);

ListNode GetIntersectionNode(ListNode headA, ListNode headB)
{
    while (headA != null)
    {
        var currentHeadB = headB;
        while (currentHeadB != null)
        {
            if (currentHeadB == headA)
            {
                return currentHeadB;
            }
            currentHeadB = currentHeadB.next;
        }
        headA = headA.next;
    }

    return null;
}

public class ListNode
{
    public int val;
    public ListNode next;
    public ListNode(int val = 0, ListNode next = null)
    {
        this.val = val;
        this.next = next;
    }
}
*/
#endregion

#region Excel Sheet Column Title
/*
using System.Numerics;

Dictionary<int, string> set = new Dictionary<int, string>
{
    { 1, "A" },
    { 2, "B" },
    { 3, "C" },
    { 4, "D" },
    { 5, "E" },
    { 6, "F" },
    { 7, "G" },
    { 8, "H" },
    { 9, "I" },
    { 10, "J" },
    { 11, "K" },
    { 12, "L" },
    { 13, "M" },
    { 14, "N" },
    { 15, "O" },
    { 16, "P" },
    { 17, "Q" },
    { 18, "R" },
    { 19, "S" },
    { 20, "T" },
    { 21, "U" },
    { 22, "V" },
    { 23, "W" },
    { 24, "X" },
    { 25, "Y" },
    { 26, "Z" }
};

string x = ConvertToTitle(2147483647);
return;
string ConvertToTitle(int columnNumber)
{
    string result = "";
    while (columnNumber != 0)
    {
        columnNumber -= 1;
        int remainder = columnNumber % 26;
        result = set[remainder + 1] + result;
        columnNumber /= 26;
    }
    
    return result;
}
*/
#endregion

#region Majority Element
/*
int[] nums = [2, 2, 1, 1, 1, 2, 2];
Dictionary<int, int> countSet = new Dictionary<int, int>();
MajorityElement(nums);

int MajorityElement(int[] nums)
{
    foreach (int num in nums)
    {
        if (countSet.ContainsKey(num))
        {
            countSet[num]++;
            continue;
        }
        countSet.Add(num,0);
    }
    int maxKey = countSet.Aggregate((x,y) => x.Value > y.Value ? x : y).Key;
    return maxKey;
}
*/
#endregion

#region Excel Sheet Column Number
/*
Dictionary<char, int> excelDictionary = new Dictionary<char, int>
{
    {'A', 1},
    {'B', 2},
    {'C', 3},
    {'D', 4},
    {'E', 5},
    {'F', 6},
    {'G', 7},
    {'H', 8},
    {'I', 9},
    {'J', 10},
    {'K', 11 },
    {'L', 12},
    {'M', 13},
    {'N', 14},
    {'O', 15},
    {'P', 16},
    {'Q', 17},
    {'R', 18},
    {'S', 19},
    {'T', 20},
    {'U', 21},
    {'V', 22},
    {'W', 23},
    {'X', 24},
    {'Y', 25},
    {'Z', 26}
};

string columnTitle = "XYZ";
TitleToNumber(columnTitle);

int TitleToNumber(string columnTitle)
{
    string columnTitleInverted = new string(columnTitle.Reverse().ToArray());
    int result = 0;
    int position = 0;

    foreach (char c in columnTitleInverted)
    {
        int positionValue = excelDictionary[c] * (int)Math.Pow(26, position);
        position++;
        result += positionValue;
    }

    return result;
}
*/
#endregion

#region Factorial Trailing Zeroes
/*
int n = 1000;
TrailingZeroes(n);

int TrailingZeroes(int n)
{
    int powerOfFive = 1;
    int result = 0;

    while (Math.Pow(5, powerOfFive) <= n)
    {
        int fiveToPowerOfN = (int)Math.Pow(5, powerOfFive);
        result += n / fiveToPowerOfN;
        powerOfFive++;
    }

    return result;
}
*/
#endregion

#region Binary Search Tree Iterator

using System.Net;
using static BSTIterator;

TreeNode d = new TreeNode(20);
TreeNode e = new TreeNode(9);
TreeNode f = new TreeNode(15, e, d);
TreeNode a = new TreeNode(3);
TreeNode b = new TreeNode(2, a, f);
TreeNode c = new TreeNode(7, a, f);

BSTIterator iterator = new BSTIterator(c);

while (iterator.HasNext())
{
    Console.WriteLine(iterator.Next());
}



public class TreeNode
{
    public int val;
    public TreeNode left;
    public TreeNode right;
    public TreeNode(int val = 0, TreeNode left = null, TreeNode right = null)
    {
        this.val = val;
        this.left = left;
        this.right = right;
    }
}

public class BSTIterator
{
    private Stack<TreeNode> stack = new Stack<TreeNode>();
    public BSTIterator(TreeNode root)
    {
        Inorder(root);
    }

    void Inorder(TreeNode root)
    {
        while (root != null)
        {
            stack.Push(root);
            root = root.left;
        }
    }

    public int Next()
    {
        var node = stack.Pop();
        Inorder(node.right);
        return node.val;
    }

    public bool HasNext()
    {
        return stack.Count > 0;
    }
}

#endregion
#endregion