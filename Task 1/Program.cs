
// Assignment 1:
// Write a program that prints the name of the day based on the user's input (a number between 1 and 7).
// If the user enters a number greater than 7 or less than 1, display "Invalid input".



Console.WriteLine("Enter A Number Between 1 And 7 :  ");
var input1 = Convert.ToInt32(Console.ReadLine());

switch (input1)
{
    case 1:
        Console.WriteLine("Sunday");
        break;

    case 2:
        Console.WriteLine("Monday");
        break;

    case 3:
        Console.WriteLine(" Tusday ");
        break;

    case 4:
        Console.WriteLine("Wednesday");
        break;

    case 5:
        Console.WriteLine("Thursday");
        break;

    case 6:
        Console.WriteLine("Friday");
        break;

    case 7:
        Console.WriteLine("Saturday");
        break;

    default:
        Console.WriteLine("Invalid input");
        break;
}


//--------------------------------------------------------------------------------------------------------------

// Assignment 2:
// Write a program that prints how many days are in a month (31, 30, or 28 days)
// based on the user's input (a number between 1 and 12).
// If the user enters a number greater than 12 or less than 1, display "Invalid input".


Console.Write(" Enter a number between 1 and 12 ==>");

var input = Convert.ToInt32(Console.ReadLine());

if (input == 1 || input == 3 || input == 5 || input == 7 || input == 8 || input == 10 || input == 12)
{
    Console.WriteLine("31 Days");
}

else if (input == 4 || input == 6 || input == 9 || input == 11)
{
    Console.WriteLine("30 Days");
}

else if (input == 2)
{
    Console.WriteLine("29Days OR 28Days");
}

else
{
    Console.WriteLine("Invalid input");
}