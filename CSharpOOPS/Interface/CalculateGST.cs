using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ssSoftTechPractice.OOPS.Interface
{
    interface Isales
    {
        void Input(double rate, int qty);
        void CalculateTotal();
        void CalculateWithGST();
        void Display();
    }

    class Product : Isales
    {
        double r, q, total, gst, tGST;
        public void Input(double r, int q)
        {
            this.r = r;
            this.q = q;
        }

        public void CalculateTotal()
        {
            total = r * q;
        }

        public void CalculateWithGST()
        {
            gst = (total * 5) / 100;
            tGST = gst + total;

        }
        public void Display()
        {
            Console.WriteLine("Rate of Product:" + r + "\nQuantity:" + q);
            Console.WriteLine("Total:" + total);
            Console.WriteLine("5% GST:" + gst + "\nTotal With GST:" + tGST);
            Console.WriteLine("===========================================");
        }
    }

    class Gold : Isales
    {
        double r, q, total, gst, tGST;
        public void Input(double r, int q)
        {
            this.r = r;
            this.q = q;
        }

        public void CalculateTotal()
        {
            total = r * q;
        }

        public void CalculateWithGST()
        {
            gst = (total * 3) / 100;
            tGST = gst + total;

        }
        public void Display()
        {
            Console.WriteLine("Rate of Gold:" + r + "\nQuantity:" + q);
            Console.WriteLine("Total:" + total);
            Console.WriteLine("3% GST:" + gst + "\nTotal With GST:" + tGST);
            Console.WriteLine("===========================================");
        }
    }
    class CalculateGST
    {
        static void Main(string[] args)
        {
            Product p = new Product();
            p.Input(1000, 1);
            p.CalculateTotal();
            p.CalculateWithGST();
            p.Display();

            Gold g = new Gold();
            g.Input(150000, 1);
            g.CalculateTotal();
            g.CalculateWithGST();
            g.Display();
        }
    }
}
