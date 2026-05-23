using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Solid_Principles_Single_Responsibilty
{
    class Reports
    {
        public void GetReports()
        {
            Console.WriteLine("Reports Content");
        }
        public void PrintReports()
        {
            Console.WriteLine("Prints Printed");
        }
        public void BillReports()
        {
            Console.WriteLine("Bill Generated");
        }
    }
    class GetReports
    {
        public void GetReportss()
        {
            Console.WriteLine("Report Content");
        }

    }
    class PrintReports
    {
        public void BillReports()
        {
            Console.WriteLine("Prints Reports");
        }
        public void MsWord()
        {
            Console.WriteLine("Ms Word Documents");
        }
        public void PdfPrint()
        {
            Console.WriteLine("Pdf Print");
        }
    }
    class BillReports
    {
        public void BillReport()
        {
            Console.WriteLine("Bill Generated");
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            Reports r = new Reports();
            r.GetReports();
            r.PrintReports();
            r.BillReports();
            Console.ReadLine();

        }
    }
}
