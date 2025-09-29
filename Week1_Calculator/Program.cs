//Asks the user to input the first number
Console.WriteLine("Type in the first number followed by the Enter Key");
int firstNumber = Convert.ToInt32(Console.ReadLine());

//Asks the user to input the second number
Console.WriteLine("Type in the second number followed by the Enter Key");
int secondNumber = Convert.ToInt32(Console.ReadLine());

//Results stuff
int result = firstNumber + secondNumber;

//Output result to console
Console.WriteLine("Adding {0} and {1} gives the answer {2}", firstNumber, secondNumber, result);
