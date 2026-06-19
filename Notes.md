# C# Fundamentals
After the installation of VS Community and C#, start the IDE and run the first code

## How C# programs are read by the computers
The computer cannot run the plain C# text as we write. Before, executing it, compilation of program is done. **Compilation** is the process of transforming the source code into a format that computer can understand

## First C# Code
- `Console.WriteLine("Hello!")`: Prints a text to the screen on terminal
- `Console.ReadKey()`: Pauses the program until user presses any key

## Important Skill of a programmar
- It is the ability to find a solution to the problem or issues.
- Using AI for the solution, but understanding it also.

## Variables
- Variables store some data inside it.
- It is like a box that can store something.
- In C# if a vlaue is declared, it's type cannot be changed again.
- Syntax:

        <data_type> var_name = "Value"

- Variables can also be first declared and then initialized later
- C# supports implicitly declaring a variable using `var` keyword. In this case, the type of the variable need not be defined.


### Rules to write a clean Variable name
- Do not use reserved keywords
- Namesa can contain letters, digits, **_** characters but digit cannot be first character
- C# is case-sensitive
- Avoid abbrevation
- You can always rename variables better

## Taking user inputs
- In C#, to take input from the user, use syntax

        <variable_name> = Console.ReadLine();

## Comments
- Comments are the lines of code ignored by the compiler
- It is meant for giving meaning to the code.
- A good software always has proper comments containing information about the code

- Comments can be given in two ways:
    - Single line: Single line comments are the on the go comments to quickly give meaning to the code. Syntax: `// Comments`
    - Multi-Line Comments: Rarely use, these are used to give detailed information about a code or function. Syntax: `/* Some comment */`

## Operators
There are some basic logical operators in C#:

### Mathematical Operators
- Addition `+`
- Subtraction `-`
- Multiplication `*`
- Division `/`
- Modulus `%`

### Logical operators
- and `&&`
- or `||`
- not `!`

## Scope of local variables
If we declare a variable inside a code block (eg, an if block) then it is not accessible outside of that block (not even in **else if** or **else** block, as they are inside another block).

## Functions
Functions are user defined code used for a specific peurpose. It promotes code reusability, easy debugging & code correction. They are also called methods.

There are 2 ways of defining methods:
- Void method: In this method, nothing is returned from the method. It is defined by keyword `void`.
- Non-void method: In this method, the return type is pre-defined so the method returns that specific type of value only. It is defined by putting function type at the start. All paths in a non-void method must return a value.

## Difference between Statically & Dynamically Typed Language
- C# is a type of Statically typed language. The compiler checks if there is no type mismatches
- Example: We cannot do this in C#

        int some_var = 10
        some_var = "Hello"
This will result in an error
- But this isn't an illegal in languages like Python.

- The compiler checks for these types of errors so there is no error at runtime

- **Runtime error** occurs when the application is actually running.
- **Compile time error** occurs during the compilation of the program.

## Parsing
Converting a data type or input's data into another data type is called parsing. Eg, by defult a user input is considered as **string** but not always we use string but numbers, bool, float also. This is where parsing comes.

To parse an integer, we can use the **`int.Parse()`** method.

## String Interpolation
It is the technique of implementing the variables inside `""` in a way that we don't need to use concatenation at all. Example

    Console.WriteLine($"First name is: {a}, second name is: {b} and the third number is: {c}");

We can also give an expression just like concatenation


## Switch Statements
The switch statement allows us to execute different paths of the code based on the value of an expression.

    switch(variable):
        case 1:
            Console.WriteLine("Something");
        case 2:
            Console.WriteLine("Another Something");
        default:
            Console.WriteLine("Nothing at all");

## Switch Expression & Pattern matching
Switch expression were introduced with C# 8 and they are alteratives to plain old switch statements.
Switch expressions allow us to simplify our code, making it more readable, shorter and more expressive compared to the traditional switch statements.

Pattern matching in C# allows us to check a value against a pattern rather than using a solid exact matches (like string or numbers)

Syntax:

    return (switchVarName) switch{
        <condition1> => <result1>,
        <condition2> => <result2>, //Comma is necessary even for ending statement

    }

## Loops in C#
Loops are a set of statements that allows for a program to run multiple times. There are 4 types of statements:
- `while`
- `do...while`
- `for`
- `foreach`
Loops and collections are tightly related

### `while` loops
While are indefinite loops meaning they are mostky used to execute a peice of code indefinite or uncountable number of steps.
SYNTAX:
    
    while (condition){
        statement/action
    }

### `do...while` loops
Similar to the `while` loops these loops are also indefinite but they will run atleast for once and then start checking conditions. Syntax:

    do{
        statements
    }while

Important Note: In `do...while` loop, the execution is like, first the code is executed then it's checked for a condition and so on. But in case of only `while` loop, the code is first checked then it's executed so often times we get different answers with same conditions. the `do...while` loop will execute one more time than `while` loop

Eg, for `while` loop:

    var number = 1;
    while (number < 10)
    {
        number++;
    }
    Console.WriteLine(number);
    
Output:

    10

Eg, for `do...while` loop:

    var number2 = 10;
    do
    {
        number2++;
    } while (number2 < 10);
    Console.WriteLine(number2);

Output:

    11

### `for` loop
The for loop is a definite loop. It executes for a fixed number of steps. SYNTAX:

    for(int i=0; i < 5; i++){
        Console.WriteLine(i);
    }


## Performance of a Program
It is the measure of how fast the program is and how fast it consumes resources.

### Performace of a loop
It is the measure of how fast a loop is executed or how much time & resources it consumes. For eg, 

***[Tip: Move performace heavy code outside the loop or to the outer loop.]***

## Collections 

### Arrays
- The array is the most basic type of collection in C#, storing multiple items of the same type.
- Eg, In case of a variable, we can only store one value of same type but in case of an array, we can store multiple values of the same type.
- Arrays are collections of fixed size, so once created, it's size cannot be changed.
- Default value is 0.

Syntax:

    int[] number = new int[3];

- `^` Symbol is used to get elements of an array from back

### Multi-dimensional Arrays
Multi dimensional arrays are like a matrix (or a table) with rows and columns

|  | | |
| --- | --- | --- |
| 5 | 6 | 2|
| 17 | 6 | 2|
| 8 | 10 | 2|
| -9 | 0 | 2|

Just ike the above table, multidimensional array can be represent. The above matrix is an example of 2D array (3x4). They are allocated and traversed through simply pair of indices

Syntax (initialization)

    char[,] letters = new char[2, 3]


### Multidimensional array vs 2D array

Multidimensional array Syntax:

    int[,] number = new {2, 3};

Thus, operations like number[i][j] isn't possible here. i,j just becomes loop counter in this case

Jagged Array

    int[][] number = new char[2, 3];

- In order to get the dimensions of multidimesnional array (not jagged), we store the dimensions in a seperate varaiable using `GetLength(0)`, where the number inside the brackets is the dimension **0, 1, 2 etc.** index wise

- In case we are using var or initializing the array there itself, we can use the following syntax:

        var matrix = new int[,]
        {
            {1, 2, 3, 4},
            {5, 6, 7, 8},
        };

### `foreach` loop
It is primrily used to repeat code for specific elements inside a collection. Eg:

    var words = new[] { "one", "two", "theree", "four", "five" };
    foreach (var word in words)
    {
        Console.WriteLine(word);
    }

### Lists
A list is a collection of items of given type whose size isn't fixed.
Syntax:

    List<string> words = new List<string>();

The default size is zero for a newly initilized list.

- `.Add("element")`: Adds an element to an existing list.

## Some other important points

### `out` keyword
- Used to pass a variable by reference and return multiple answers from the function

### `TryParse()`
It is a `bool` function that is used to check if a value can be parsed into a specific type or not. It also has a parameter that returns the actual result, eg the parsed int or float value. The default is **0**.
