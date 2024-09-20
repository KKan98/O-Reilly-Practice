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



#endregion