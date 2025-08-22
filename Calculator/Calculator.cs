using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;

namespace CalculatorCode
{
    public class Calculator
    {
        public string Operator { get; set; }
        public double operand1 { get; set; }
        public double operand2 { get; set; }
        public double result { get; set; }

        public DateTime TimeExecuted;
        public static int HistoryCount { get; set; } = 0;

        List<Calculator> history = new List<Calculator>() { };

        public Calculator() { }
        public Calculator(string op, double op1, double op2)
        {
            Operator = op;
            operand1 = op1;
            operand2 = op2;
            TimeExecuted = DateTime.Now;
        }

        //Method
        public void Calculate()
        {
            bool flag = true;
            while (flag)
            {
                var executed = new Calculator();
                Console.WriteLine("=================================");
                Console.WriteLine("Operand 1: ");
                executed.operand1 = Convert.ToDouble(Console.ReadLine());
                Console.WriteLine("Operator (+, -, *, /): ");
                executed.Operator = Console.ReadLine();
                Console.WriteLine("Operand 2: ");
                executed.operand2 = Convert.ToDouble(Console.ReadLine());


                switch (executed.Operator)
                {
                    case "+":
                        executed.result = executed.operand1 + executed.operand2;
                        break;
                    case "-":
                        executed.result = executed.operand1 - executed.operand2;
                        break;
                    case "*":
                        executed.result = executed.operand1 * executed.operand2;
                        break;
                    case "/":
                        if (executed.operand2 != 0)
                            result = executed.operand1 / executed.operand2;
                        else
                            throw new DivideByZeroException("Cannot divide by zero.");
                        break;
                    default:
                        throw new InvalidOperationException("Invalid operator.");
                }
                executed.TimeExecuted = DateTime.Now;
                Console.WriteLine($"Result: {executed.result}");
                history.Add(executed);
                HistoryCount++;

                Console.WriteLine("Do you want to perform another calculation? (y/n)");
                string response = Console.ReadLine().ToLower();
                if (response != "y")
                {
                    flag = false;
                    Console.WriteLine("Exiting calculation.");
                    break;
                }
            }

        }


        public void CalculatorStart()
        {
            bool flag = true;
            Console.WriteLine("Calculator Start");

            while (flag)
            {
                Console.WriteLine("=================================");
                Console.WriteLine("Choose Operation:");
                Console.WriteLine("1. See History");
                Console.WriteLine("2. Perform a calculation");
                Console.WriteLine("3. Export History");
                Console.WriteLine("Type \"exit\" to exit.");

                switch (Console.ReadLine())
                {
                    case "1":
                        History();
                        break;
                    case "2":
                        Console.WriteLine("Performing a calculation...");
                        Calculate();
                        break;
                    case "3":
                         Console.WriteLine("Exporting history...");
                        ExportHistory();
                        break;
                    case "exit":
                        flag = false;
                        Console.WriteLine("Exiting calculator.");
                        break;
                    default:
                        Console.WriteLine("Invalid input!");
                        break;
                }
            }
        }

        public void History()
        {
            Console.WriteLine("Calculation History:");
            foreach (var calc in history)
            {
                Console.WriteLine($"{calc.TimeExecuted}: {calc.operand1} {calc.Operator} {calc.operand2} = {calc.result}");
            }
        }

        public void ExportHistory()
        {
            if (HistoryCount != 0) {
                string docPath = "C:\\Users\\Lawrence Clarit\\source\\repos\\Calculator\\Calculator\\History\\";
                foreach (var item in history)
                {
                    using (StreamWriter outputFile = new StreamWriter(Path.Combine(docPath, "ExportedHistory.txt")))
                    {
                        foreach (var line in history)
                            outputFile.WriteLine($"{line.TimeExecuted} : {line.operand1} {line.Operator} {line.operand2} = {line.result}");
                    }
                }
                Console.WriteLine("Sucessfully Exported.");
            }
            else
            {
                Console.WriteLine("No history to export. Please perform an operation.");
            }

        }
    }
}
