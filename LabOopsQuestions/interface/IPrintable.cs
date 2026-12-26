using System;
using System.Collections.Generic;
using System.Text;

namespace LabOopsQuestions.@interface
{
    internal interface IPrintable
    {
        void Print();
    }

    class Students1 : IPrintable
    {
        string name;
        int marks;

        public Students1(string name, int marks)
        {
            this.name = name;
            this.marks = marks;
        }
        public void Print()
        {
            Console.WriteLine("Student: " + name + ", Marks: " + marks);
        }
    }
    class Invoice : IPrintable
    {
        public int InvoiceNumber;
        public double Amount;

        public Invoice(int invoiceNumber, double amount)
        {
            this.InvoiceNumber = invoiceNumber;
            this.Amount = amount;
        }
        public void Print()
        {
            Console.WriteLine("Invoice No: " + InvoiceNumber + ", Amount: " + Amount);
        }
    }

    class TestPrintable
    {
        static void Main(string[] args)
        {
            Console.Write("Enter student name and marks: ");
            string name = Console.ReadLine();
            int marks = int.Parse(Console.ReadLine());

            Console.Write("Enter invoice number and amount: ");
            int invoiceNumber = int.Parse(Console.ReadLine());
            double amount = double.Parse(Console.ReadLine());
            Students1 s = new Students1(name, marks);
            Invoice i = new Invoice(invoiceNumber, amount);

            IPrintable[] items = { s, i };

            foreach (IPrintable item in items)
            {
                item.Print();
            }

        }
    }
}