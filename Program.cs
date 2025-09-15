using System;

class Calculator
{
    private double currentValue;
    private double memoryValue;
    private double storedValue;
    private string lastOperation;
    private bool newInput;

    public Calculator()
    {
        currentValue = 0;
        memoryValue = 0;
        storedValue = 0;
        lastOperation = "";
        newInput = true;
    }

    public void ProcessDigit(int digit)
    {
        if (newInput)
        {
            currentValue = digit;
            newInput = false;
        }
        else
        {
            currentValue = currentValue * 10 + digit;
        }
    }

    public void ProOperation(string operation)
    {
        if (operation == "+" || operation == "-" || operation == "*" || operation == "/" || operation == "%")
        {
            if (lastOperation == "")
            {
                storedValue = currentValue;
            }
            else
            {
                CalculateRes();
            }
            lastOperation = operation;
            newInput = true;
        }
        else if (operation == "=")
        {
            if (!string.IsNullOrEmpty(lastOperation))
            {
                CalculateRes();
            }
            lastOperation = "";
            newInput = true;
        }
        else if (operation == "1/x")
        {
            if (currentValue != 0)
            {
                currentValue = 1 / currentValue;
                newInput = true;
            }
            else
            {
                Console.WriteLine("Делить на 0 низя");
            }
        }
        else if (operation == "x^2")
        {
            currentValue *= currentValue;
            newInput = true;
        }
        else if (operation == "sqrt")
        {
            if (currentValue >= 0)
            {
                currentValue = Math.Sqrt(currentValue);
                newInput = true;
            }
            else
            {
                Console.WriteLine("Нельзя извлечь корень из отрицательного числа");
            }
        }
        else if (operation == "M+")
        {
            memoryValue += currentValue;
            Console.WriteLine($"Добавлено в память: {currentValue}");
            newInput = true;
        }
        else if (operation == "M-")
        {
            memoryValue -= currentValue;
            Console.WriteLine($"Вычтено из памяти: {currentValue}");
            newInput = true;
        }
        else if (operation == "MR")
        {
            currentValue = memoryValue;
            Console.WriteLine($"Восстановлено из памяти: {memoryValue}");
            newInput = true;
        }
        else if (operation == "MC")
        {
            memoryValue = 0;
            Console.WriteLine("Память очищена");
        }
        else if (operation == "C")
        {
            currentValue = 0;
            storedValue = 0;
            lastOperation = "";
            newInput = true;
            Console.WriteLine("Калькулятор сброшен");
        }
        else
        {
            Console.WriteLine("Неизвестная операция");
        }
    }

    private void CalculateRes()
    {
        switch (lastOperation)
        {
            case "+":
                currentValue = storedValue + currentValue;
                break;
            case "-":
                currentValue = storedValue - currentValue;
                break;
            case "*":
                currentValue = storedValue * currentValue;
                break;
            case "/":
                if (currentValue != 0)
                {
                    currentValue = storedValue / currentValue;
                }
                else
                {
                    Console.WriteLine("Делить на 0 низя");
                }
                break;
            case "%":
                currentValue = storedValue * (currentValue / 100);
                break;
        }
        storedValue = currentValue;
    }

    public double GetCurrentValue()
    {
        return currentValue;
    }

    public double GetMemoryValue()
    {
        return memoryValue;
    }
}

class Program
{
    static void Main()
    {
        Calculator calc = new Calculator();
        bool running = true;

        Console.WriteLine("====================== КАЛЬКУЛЯТОР =====================");
        Console.WriteLine("Операции: (+) (-) (*) (/) (%) (=) (C) (1/x) (x^2) (sqrt)");
        Console.WriteLine("Память: M+ M- MR MC");
        Console.WriteLine("Для выхода введите 'exit'");
        Console.WriteLine("========================================================");

        while (running)
        {
            Console.WriteLine($"\nТекущее значение: {calc.GetCurrentValue()}");
            Console.WriteLine($"Память: {calc.GetMemoryValue()}");
            Console.Write("Введите команду: ");

            string input = Console.ReadLine();

            if (input.ToLower() == "exit")
            {
                running = false;
                Console.WriteLine("Выход из калькулятора");
            }
            else if (int.TryParse(input, out int digit) && digit >= 0 && digit <= 9)
            {
                calc.ProcessDigit(digit);
            }
            else
            {
                calc.ProOperation(input);
            }
        }
    }
}