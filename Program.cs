// See https://aka.ms/new-console-template for more information
Console.WriteLine("---------------");
Console.WriteLine("calculator program");
Console.WriteLine("---------------");
bool calculator = true;

while (calculator)

{

    Console.WriteLine("Babe what's up, you won calculate ?....oya drop ur first number :");
    double num1 = Convert.ToDouble(Console.ReadLine());

    Console.WriteLine("Enter an operator");
    Console.WriteLine("1.  addition __ +");
    Console.WriteLine("2. subtraction __ -");
    Console.WriteLine("3. multplication __*");
    Console.WriteLine("4. division __ /");
    Console.WriteLine("5. remainder __ %");

    Console.Write("Enter your option :");
    string option =  Console.ReadLine();    

    Console.WriteLine("What's your second number babe? :");
    double num2 = Convert.ToDouble(Console.ReadLine());

    switch (option)
    {
        case "+":
            Console.WriteLine($" Babe see your result : {num1} + {num2} = {num1 + num2}");
            break;
        case "-":

            Console.WriteLine($" Babe see your result : {num1} - {num2} = {num1 - num2}");
            break;
        case "*":

            Console.WriteLine($" Babe see your result : {num1} * {num2} = {num1 * num2}");
            break;
        case "/":

            Console.WriteLine($" Babe see your result : {num1} / {num2} = {num1 / num2}");
            break;

        case "%":

            Console.WriteLine($" Babe see your result : {num1} % {num2} = {num1 % num2}");
            break;


        

        default:
            Console.WriteLine("Babe you no sabi math?!");
            break;

    }


    Console.WriteLine("Do you want to perform another calculation ? :");
    Console.WriteLine("1 for Yes, 2 for No");
    string choice = Console.ReadLine();


    if (choice == "1")
    {
        calculator = true;
    }
    else if (choice == "2") break;
    else Console.WriteLine("Invalivd! ");

}

